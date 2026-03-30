namespace KeyStatsTracker;

public sealed class ScheduledExporter : IDisposable
{
    private readonly StatsEngine _statsEngine;
    private readonly StatsExporter _statsExporter;
    private readonly System.Windows.Forms.Timer _timer;
    private bool _directoryFailureNotified;
    private bool _disposed;

    public ScheduledExporter(StatsEngine statsEngine, StatsExporter statsExporter)
    {
        _statsEngine = statsEngine;
        _statsExporter = statsExporter;
        _timer = new System.Windows.Forms.Timer { Interval = 60_000 };
        _timer.Tick += (_, _) => CheckAndExportIfDue();
        _timer.Start();
    }

    public event EventHandler<DateTime>? ExportCompleted;
    public event EventHandler<string>? ExportFailed;

    public void CheckAndExportIfDue()
    {
        var config = _statsEngine.GetConfigSnapshot().Export;
        if (!config.AutoExportEnabled)
        {
            _directoryFailureNotified = false;
            return;
        }

        if (!IsDue(config, DateTime.Now))
        {
            return;
        }

        // Scheduler exportuje do fixního souboru a hlídá interval jen jednou za minutu.
        ExportConfigured(requireEnabled: true, disableAutoExportOnFailure: true, updateLastExport: true);
    }

    public bool ExportNow()
    {
        return ExportConfigured(requireEnabled: false, disableAutoExportOnFailure: false, updateLastExport: true);
    }

    public bool ExportOnShutdown()
    {
        var config = _statsEngine.GetConfigSnapshot().Export;
        if (!config.AutoExportEnabled)
        {
            return false;
        }

        return ExportConfigured(requireEnabled: true, disableAutoExportOnFailure: true, updateLastExport: true);
    }

    private bool ExportConfigured(bool requireEnabled, bool disableAutoExportOnFailure, bool updateLastExport)
    {
        var appConfig = _statsEngine.GetConfigSnapshot();
        if (requireEnabled && !appConfig.Export.AutoExportEnabled)
        {
            return false;
        }

        if (!Utils.TryEnsureWritableDirectory(appConfig.Export.ExportDirectory, out var error))
        {
            if (!_directoryFailureNotified)
            {
                ExportFailed?.Invoke(this, error ?? "Neplatný exportní adresář.");
                _directoryFailureNotified = true;
            }

            if (disableAutoExportOnFailure)
            {
                _statsEngine.UpdateConfig(config => config.Export.AutoExportEnabled = false);
            }

            return false;
        }

        var reportPath = Path.Combine(appConfig.Export.ExportDirectory, "KeyStats_Report.md");

        try
        {
            _statsExporter.ExportToMarkdown(_statsEngine.GetDataSnapshot(), reportPath, appConfig.Export.Range);
            if (updateLastExport)
            {
                var exportedAt = DateTime.Now;
                _statsEngine.UpdateConfig(config => config.Export.LastExportTime = exportedAt);
                ExportCompleted?.Invoke(this, exportedAt);
            }

            _directoryFailureNotified = false;
            return true;
        }
        catch (Exception ex)
        {
            ExportFailed?.Invoke(this, $"Automatický export selhal: {ex.Message}");
            return false;
        }
    }

    private static bool IsDue(ExportConfig config, DateTime now)
    {
        if (config.LastExportTime == default)
        {
            return true;
        }

        return config.Interval switch
        {
            ExportInterval.Hourly => now - config.LastExportTime >= TimeSpan.FromHours(1),
            ExportInterval.Daily => now.Date > config.LastExportTime.Date,
            ExportInterval.Weekly => Utils.StartOfWeek(now) > Utils.StartOfWeek(config.LastExportTime),
            _ => false
        };
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _timer.Stop();
        _timer.Dispose();
    }
}
