using System.Drawing.Drawing2D;
using System.Globalization;
using Microsoft.Win32;

namespace KeyStatsTracker;

public static class Utils
{
    public static readonly Color BackgroundColor = ColorTranslator.FromHtml("#1a1a2e");
    public static readonly Color CardColor = ColorTranslator.FromHtml("#16213e");
    public static readonly Color AccentColor = ColorTranslator.FromHtml("#0f3460");
    public static readonly Color HighlightColor = ColorTranslator.FromHtml("#e94560");
    public static readonly Color TextColor = ColorTranslator.FromHtml("#e0e0e0");
    public static readonly Color MutedTextColor = ColorTranslator.FromHtml("#9ca3af");
    public static readonly Color BorderColor = ColorTranslator.FromHtml("#274060");
    public static readonly Color GridColor = ColorTranslator.FromHtml("#20304a");
    public static readonly CultureInfo CzechCulture = CultureInfo.GetCultureInfo("cs-CZ");

    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RunValueName = "KeyStatsTracker";

    public static string GetAppDataDirectory()
    {
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "KeyStatsTracker");
    }

    public static string ToDayKey(DateTime date)
    {
        return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    public static bool TryParseDayKey(string key, out DateTime date)
    {
        return DateTime.TryParseExact(key, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
    }

    public static string FormatLong(long value)
    {
        return value.ToString("N0", CzechCulture);
    }

    public static string FormatDouble(double value, string format = "N0")
    {
        return value.ToString(format, CzechCulture);
    }

    public static string FormatPercent(double value)
    {
        return value.ToString("0.0", CzechCulture) + "%";
    }

    public static double PixelsToMeters(double pixels)
    {
        return pixels / 96d * 0.0254d;
    }

    public static string FormatDistanceFromPixels(double pixels)
    {
        return FormatDistanceMeters(PixelsToMeters(pixels));
    }

    public static string FormatDistanceMeters(double meters)
    {
        if (meters >= 1000d)
        {
            return meters / 1000d >= 10d
                ? $"{(meters / 1000d).ToString("0.0", CzechCulture)} km"
                : $"{(meters / 1000d).ToString("0.00", CzechCulture)} km";
        }

        return $"{meters.ToString("0", CzechCulture)} m";
    }

    public static string FormatMinutes(double minutes)
    {
        if (minutes <= 0)
        {
            return "0h 00min";
        }

        var totalMinutes = (int)Math.Round(minutes, MidpointRounding.AwayFromZero);
        var hours = totalMinutes / 60;
        var mins = totalMinutes % 60;
        return $"{hours}h {mins:00}min";
    }

    public static string FormatDate(DateTime date)
    {
        return date.ToString("dd.MM.yyyy", CzechCulture);
    }

    public static string FormatDateShort(DateTime date)
    {
        return date.ToString("dd.MM.", CzechCulture);
    }

    public static string FormatDateTime(DateTime dateTime)
    {
        return dateTime.ToString("dd.MM.yyyy HH:mm", CzechCulture);
    }

    public static string FormatHourRange(int hour)
    {
        return $"{hour:00}:00-{(hour + 1) % 24:00}:00";
    }

    public static int GetPeakHour(long[] hourlyValues)
    {
        if (hourlyValues.Length == 0)
        {
            return 0;
        }

        var maxValue = hourlyValues.Max();
        for (var i = 0; i < hourlyValues.Length; i++)
        {
            if (hourlyValues[i] == maxValue)
            {
                return i;
            }
        }

        return 0;
    }

    public static StatsAggregate AggregateDays(IEnumerable<DayStats> days)
    {
        var aggregate = new StatsAggregate();

        foreach (var day in days)
        {
            aggregate.TotalKeyPresses += day.TotalKeyPresses;
            aggregate.TotalLeftClicks += day.TotalLeftClicks;
            aggregate.TotalRightClicks += day.TotalRightClicks;
            aggregate.TotalMiddleClicks += day.TotalMiddleClicks;
            aggregate.BackspaceCount += day.BackspaceCount;
            aggregate.EnterCount += day.EnterCount;
            aggregate.CtrlCCount += day.CtrlCCount;
            aggregate.CtrlVCount += day.CtrlVCount;
            aggregate.CtrlZCount += day.CtrlZCount;
            aggregate.ScrollUpCount += day.ScrollUpCount;
            aggregate.ScrollDownCount += day.ScrollDownCount;
            aggregate.DoubleClickCount += day.DoubleClickCount;
            aggregate.MouseDistancePixels += day.MouseDistancePixels;
            aggregate.ActiveMinutes += day.ActiveMinutes;
            aggregate.LongestTypingStreak = Math.Max(aggregate.LongestTypingStreak, day.LongestTypingStreak);

            if (day.WPMSessionCount > 0)
            {
                aggregate.AverageWPM =
                    ((aggregate.AverageWPM * aggregate.WPMSessionCount) + (day.AverageWPM * day.WPMSessionCount)) /
                    (aggregate.WPMSessionCount + day.WPMSessionCount);
                aggregate.WPMSessionCount += day.WPMSessionCount;
            }

            foreach (var pair in day.KeyCounts)
            {
                aggregate.KeyCounts[pair.Key] = aggregate.KeyCounts.TryGetValue(pair.Key, out var current)
                    ? current + pair.Value
                    : pair.Value;
            }

            for (var hour = 0; hour < 24; hour++)
            {
                aggregate.HourlyKeyPresses[hour] += day.HourlyKeyPresses[hour];
            }
        }

        return aggregate;
    }

    public static ExportDataset BuildExportDataset(StatsData data, ExportRange range, DateTime now)
    {
        var today = now.Date;
        var allDays = data
            .EnumerateDays()
            .OrderBy(pair => pair.Key)
            .ToList();

        DateTime start;
        DateTime end;

        switch (range)
        {
            case ExportRange.Today:
                start = today;
                end = today;
                break;
            case ExportRange.Last7Days:
                start = today.AddDays(-6);
                end = today;
                break;
            case ExportRange.Last30Days:
                start = today.AddDays(-29);
                end = today;
                break;
            default:
                start = allDays.Count == 0 ? today : allDays.First().Key;
                end = today;
                break;
        }

        var filteredDays = allDays
            .Where(pair => pair.Key.Date >= start && pair.Key.Date <= end)
            .Select(pair => new KeyValuePair<DateTime, DayStats>(pair.Key, pair.Value.Clone()))
            .ToList();

        return new ExportDataset
        {
            Range = range,
            Days = filteredDays,
            Aggregate = AggregateDays(filteredDays.Select(pair => pair.Value))
        };
    }

    public static string GetRangeLabel(ExportDataset dataset)
    {
        if (dataset.StartDate == null || dataset.EndDate == null)
        {
            return "bez dat";
        }

        if (dataset.StartDate.Value.Date == dataset.EndDate.Value.Date)
        {
            return FormatDate(dataset.StartDate.Value);
        }

        return $"{dataset.StartDate.Value:dd.MM.} – {dataset.EndDate.Value:dd.MM.yyyy}";
    }

    public static string GetKeyStorageName(Keys key)
    {
        return key switch
        {
            Keys.Return or Keys.Enter => "Enter",
            Keys.Back => "Backspace",
            Keys.Space => "Space",
            Keys.Tab => "Tab",
            Keys.Escape => "Esc",
            Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey => "Shift",
            Keys.ControlKey or Keys.LControlKey or Keys.RControlKey => "Ctrl",
            Keys.Menu or Keys.LMenu or Keys.RMenu => "Alt",
            Keys.Capital => "CapsLock",
            Keys.Delete => "Delete",
            Keys.Insert => "Insert",
            Keys.Home => "Home",
            Keys.End => "End",
            Keys.Prior => "PageUp",
            Keys.Next => "PageDown",
            Keys.Up => "Up",
            Keys.Down => "Down",
            Keys.Left => "Left",
            Keys.Right => "Right",
            Keys.Oemtilde => "`",
            Keys.OemMinus => "-",
            Keys.Oemplus => "=",
            Keys.OemOpenBrackets => "[",
            Keys.Oem6 => "]",
            Keys.Oem5 => "\\",
            Keys.Oem1 => ";",
            Keys.Oem7 => "'",
            Keys.Oemcomma => ",",
            Keys.OemPeriod => ".",
            Keys.OemQuestion => "/",
            Keys.D0 => "0",
            Keys.D1 => "1",
            Keys.D2 => "2",
            Keys.D3 => "3",
            Keys.D4 => "4",
            Keys.D5 => "5",
            Keys.D6 => "6",
            Keys.D7 => "7",
            Keys.D8 => "8",
            Keys.D9 => "9",
            _ => key.ToString()
        };
    }

    public static string GetBackspaceIndicatorText(double ratio)
    {
        if (ratio < 5d)
        {
            return "Nízké";
        }

        if (ratio <= 10d)
        {
            return "Střední";
        }

        return "Vysoké";
    }

    public static Color GetBackspaceIndicatorColor(double ratio)
    {
        if (ratio < 5d)
        {
            return ColorTranslator.FromHtml("#22c55e");
        }

        if (ratio <= 10d)
        {
            return ColorTranslator.FromHtml("#facc15");
        }

        return HighlightColor;
    }

    public static GraphicsPath CreateRoundedRectangle(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        var diameter = radius * 2;
        var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));

        path.AddArc(arc, 180, 90);
        arc.X = bounds.Right - diameter;
        path.AddArc(arc, 270, 90);
        arc.Y = bounds.Bottom - diameter;
        path.AddArc(arc, 0, 90);
        arc.X = bounds.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();

        return path;
    }

    public static void DrawRoundedCard(Graphics graphics, Rectangle bounds, Color fillColor, Color borderColor, int radius = 12)
    {
        var drawBounds = Rectangle.Inflate(bounds, -1, -1);
        using var path = CreateRoundedRectangle(drawBounds, radius);
        using var fillBrush = new SolidBrush(fillColor);
        using var borderPen = new Pen(borderColor, 1.2f);

        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.FillPath(fillBrush, path);
        graphics.DrawPath(borderPen, path);
    }

    public static Color InterpolateColor(Color start, Color end, double ratio)
    {
        ratio = Math.Clamp(ratio, 0d, 1d);
        return Color.FromArgb(
            (int)(start.R + ((end.R - start.R) * ratio)),
            (int)(start.G + ((end.G - start.G) * ratio)),
            (int)(start.B + ((end.B - start.B) * ratio)));
    }

    public static bool IsAutostartEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
        var storedValue = key?.GetValue(RunValueName) as string;
        return !string.IsNullOrWhiteSpace(storedValue);
    }

    public static void SetAutostart(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath);
        if (enabled)
        {
            key.SetValue(RunValueName, QuoteExecutablePath(Application.ExecutablePath));
        }
        else
        {
            key.DeleteValue(RunValueName, throwOnMissingValue: false);
        }
    }

    public static string QuoteExecutablePath(string executablePath)
    {
        return $"\"{executablePath}\"";
    }

    public static DateTime StartOfWeek(DateTime date)
    {
        var normalized = date.Date;
        var diff = ((int)normalized.DayOfWeek + 6) % 7;
        return normalized.AddDays(-diff);
    }

    public static bool TryEnsureWritableDirectory(string directory, out string? error)
    {
        error = null;

        if (string.IsNullOrWhiteSpace(directory))
        {
            error = "Cílový adresář pro export není nastaven.";
            return false;
        }

        if (!Directory.Exists(directory))
        {
            error = "Cílový adresář pro export neexistuje.";
            return false;
        }

        try
        {
            var probeFile = Path.Combine(directory, $"{Path.GetRandomFileName()}.tmp");
            File.WriteAllText(probeFile, "test");
            File.Delete(probeFile);
            return true;
        }
        catch (Exception ex)
        {
            error = $"Do cílového adresáře nelze zapisovat: {ex.Message}";
            return false;
        }
    }

    public static string GetDefaultExportFileName()
    {
        return $"KeyStats_{DateTime.Now:yyyy-MM-dd}.md";
    }
}
