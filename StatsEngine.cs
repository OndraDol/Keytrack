using System.Text.Json;

namespace KeyStatsTracker;

public sealed class StatsEngine : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly object _syncRoot = new();
    private readonly string _dataDirectory;
    private readonly string _statsFilePath;
    private readonly string _backupFilePath;
    private readonly string _configFilePath;
    private readonly System.Windows.Forms.Timer _saveTimer;
    private readonly System.Windows.Forms.Timer _activityTimer;
    private readonly System.Windows.Forms.Timer _mouseDistanceTimer;

    private StatsData _statsData;
    private AppConfig _config;
    private DateTime _currentDay = DateTime.Today;
    private DateTime _lastActivityTime;
    private DateTime _lastActiveAccountingTime;
    private DateTime? _typingSessionStart;
    private DateTime? _typingSessionLastKeyTime;
    private int _typingSessionKeyCount;
    private DateTime? _lastStreakKeyTime;
    private int _currentTypingStreak;
    private Point _lastMousePoint;
    private bool _hasLastMousePoint;
    private DateTime _lastLeftClickTime;
    private Point _lastLeftClickPoint;
    private DateTime _lastRightClickTime;
    private Point _lastRightClickPoint;
    private DateTime _lastMiddleClickTime;
    private Point _lastMiddleClickPoint;
    private DateTime _lastStatsNotificationUtc = DateTime.MinValue;
    private bool _disposed;

    public StatsEngine()
    {
        _dataDirectory = Utils.GetAppDataDirectory();
        Directory.CreateDirectory(_dataDirectory);

        _statsFilePath = Path.Combine(_dataDirectory, "stats.json");
        _backupFilePath = _statsFilePath + ".bak";
        _configFilePath = Path.Combine(_dataDirectory, "config.json");

        _statsData = LoadJsonOrDefault(_statsFilePath, new StatsData
        {
            FirstTrackedDay = DateTime.Today
        });

        _config = LoadJsonOrDefault(_configFilePath, new AppConfig());
        _config.StartWithWindows = Utils.IsAutostartEnabled();

        EnsureDayExistsLocked(DateTime.Today);
        PruneOldDaysLocked(DateTime.Today);

        _lastActiveAccountingTime = DateTime.Now;
        _lastMousePoint = Cursor.Position;
        _hasLastMousePoint = true;

        _saveTimer = new System.Windows.Forms.Timer { Interval = 60_000 };
        _saveTimer.Tick += (_, _) => Save();
        _saveTimer.Start();

        _activityTimer = new System.Windows.Forms.Timer { Interval = 1_000 };
        _activityTimer.Tick += (_, _) => OnActivityTimerTick();
        _activityTimer.Start();

        _mouseDistanceTimer = new System.Windows.Forms.Timer { Interval = 50 };
        _mouseDistanceTimer.Tick += (_, _) => OnMouseDistanceTimerTick();
        _mouseDistanceTimer.Start();
    }

    public event EventHandler? StatsChanged;
    public event EventHandler? ConfigChanged;

    public string DataDirectory => _dataDirectory;
    public string StatsFilePath => _statsFilePath;
    public string ConfigFilePath => _configFilePath;

    public StatsData GetDataSnapshot()
    {
        lock (_syncRoot)
        {
            // Snapshot před vrácením dopočítá "živý" stav, aby UI a export neviděly zastaralá data.
            var now = DateTime.Now;
            AccumulateActiveTimeLocked(now);
            EnsureCurrentDayLocked(now);

            if (_typingSessionLastKeyTime.HasValue && now - _typingSessionLastKeyTime.Value > TimeSpan.FromSeconds(3))
            {
                FinalizeTypingSessionLocked();
            }

            return _statsData.Clone();
        }
    }

    public AppConfig GetConfigSnapshot()
    {
        lock (_syncRoot)
        {
            return _config.Clone();
        }
    }

    public void UpdateConfig(Action<AppConfig> updateAction)
    {
        lock (_syncRoot)
        {
            updateAction(_config);
            SaveConfigLocked();
        }

        OnConfigChanged();
    }

    public void SetAutostart(bool enabled)
    {
        Utils.SetAutostart(enabled);
        UpdateConfig(config => config.StartWithWindows = enabled);
    }

    public void RecordKeyDown(Keys key)
    {
        lock (_syncRoot)
        {
            var now = DateTime.Now;
            AccumulateActiveTimeLocked(now);
            EnsureCurrentDayLocked(now);
            MarkActivityLocked(now);

            var day = GetOrCreateDayLocked(now.Date);
            day.TotalKeyPresses++;
            day.HourlyKeyPresses[now.Hour]++;

            var storageKey = Utils.GetKeyStorageName(key);
            day.KeyCounts[storageKey] = day.KeyCounts.TryGetValue(storageKey, out var currentValue)
                ? currentValue + 1
                : 1;

            if (storageKey == "Backspace")
            {
                day.BackspaceCount++;
            }

            if (storageKey == "Enter")
            {
                day.EnterCount++;
            }

            var ctrlPressed = IsControlPressed();
            if (ctrlPressed)
            {
                switch (key)
                {
                    case Keys.C:
                        day.CtrlCCount++;
                        break;
                    case Keys.V:
                        day.CtrlVCount++;
                        break;
                    case Keys.Z:
                        day.CtrlZCount++;
                        break;
                }
            }

            UpdateTypingSessionLocked(now);
            UpdateTypingStreakLocked(now, day);
        }

        NotifyStatsChanged();
    }

    public void RecordMouseClick(MouseButtonType button, Point position)
    {
        lock (_syncRoot)
        {
            var now = DateTime.Now;
            AccumulateActiveTimeLocked(now);
            EnsureCurrentDayLocked(now);
            MarkActivityLocked(now);

            var day = GetOrCreateDayLocked(now.Date);
            switch (button)
            {
                case MouseButtonType.Left:
                    day.TotalLeftClicks++;
                    if (IsDoubleClickLocked(ref _lastLeftClickTime, ref _lastLeftClickPoint, now, position))
                    {
                        day.DoubleClickCount++;
                    }
                    break;
                case MouseButtonType.Right:
                    day.TotalRightClicks++;
                    if (IsDoubleClickLocked(ref _lastRightClickTime, ref _lastRightClickPoint, now, position))
                    {
                        day.DoubleClickCount++;
                    }
                    break;
                case MouseButtonType.Middle:
                    day.TotalMiddleClicks++;
                    if (IsDoubleClickLocked(ref _lastMiddleClickTime, ref _lastMiddleClickPoint, now, position))
                    {
                        day.DoubleClickCount++;
                    }
                    break;
            }
        }

        NotifyStatsChanged();
    }

    public void RecordMouseMove(Point position)
    {
        lock (_syncRoot)
        {
            var now = DateTime.Now;
            AccumulateActiveTimeLocked(now);
            EnsureCurrentDayLocked(now);
            if (!_hasLastMousePoint || position != _lastMousePoint)
            {
                MarkActivityLocked(now);
            }
        }
    }

    public void RecordMouseWheel(int delta)
    {
        lock (_syncRoot)
        {
            var now = DateTime.Now;
            AccumulateActiveTimeLocked(now);
            EnsureCurrentDayLocked(now);
            MarkActivityLocked(now);

            var day = GetOrCreateDayLocked(now.Date);
            if (delta > 0)
            {
                day.ScrollUpCount++;
            }
            else if (delta < 0)
            {
                day.ScrollDownCount++;
            }
        }

        NotifyStatsChanged();
    }

    public void ResetToday()
    {
        lock (_syncRoot)
        {
            var today = DateTime.Today;
            _statsData.Days[Utils.ToDayKey(today)] = new DayStats();
            _typingSessionStart = null;
            _typingSessionLastKeyTime = null;
            _typingSessionKeyCount = 0;
            _lastStreakKeyTime = null;
            _currentTypingStreak = 0;
            _lastActivityTime = DateTime.MinValue;
            _lastActiveAccountingTime = DateTime.Now;
            _lastMousePoint = Cursor.Position;
            _hasLastMousePoint = true;
            SaveStatsLocked();
        }

        NotifyStatsChanged(force: true);
    }

    public void Save()
    {
        lock (_syncRoot)
        {
            var now = DateTime.Now;
            AccumulateActiveTimeLocked(now);
            EnsureCurrentDayLocked(now);
            SaveStatsLocked();
            SaveConfigLocked();
        }
    }

    public void FlushAndSave()
    {
        lock (_syncRoot)
        {
            var now = DateTime.Now;
            AccumulateActiveTimeLocked(now);
            EnsureCurrentDayLocked(now);
            FinalizeTypingSessionLocked();
            SaveStatsLocked();
            SaveConfigLocked();
        }
    }

    private T LoadJsonOrDefault<T>(string path, T defaultValue)
    {
        if (!File.Exists(path))
        {
            return defaultValue;
        }

        try
        {
            var json = File.ReadAllText(path);
            var data = JsonSerializer.Deserialize<T>(json, JsonOptions);
            return data ?? defaultValue;
        }
        catch
        {
            // Poškozený JSON aplikaci nesmí zastavit; soubor odložíme bokem a pokračujeme s defaulty.
            var corruptName = $"{Path.GetFileNameWithoutExtension(path)}.{DateTime.Now:yyyyMMdd_HHmmss}.corrupt{Path.GetExtension(path)}";
            var corruptPath = Path.Combine(Path.GetDirectoryName(path) ?? _dataDirectory, corruptName);

            try
            {
                File.Move(path, corruptPath, overwrite: true);
            }
            catch
            {
                // Ignorováno, cílem je jen zachovat aplikaci funkční.
            }

            return defaultValue;
        }
    }

    private void OnActivityTimerTick()
    {
        lock (_syncRoot)
        {
            var now = DateTime.Now;
            AccumulateActiveTimeLocked(now);
            EnsureCurrentDayLocked(now);

            if (_typingSessionLastKeyTime.HasValue && now - _typingSessionLastKeyTime.Value > TimeSpan.FromSeconds(3))
            {
                FinalizeTypingSessionLocked();
                NotifyStatsChanged(force: true);
                return;
            }
        }

        NotifyStatsChanged();
    }

    private void OnMouseDistanceTimerTick()
    {
        var shouldNotify = false;

        lock (_syncRoot)
        {
            var now = DateTime.Now;
            AccumulateActiveTimeLocked(now);
            EnsureCurrentDayLocked(now);

            var currentPoint = Cursor.Position;
            if (!_hasLastMousePoint)
            {
                _lastMousePoint = currentPoint;
                _hasLastMousePoint = true;
                return;
            }

            if (currentPoint == _lastMousePoint)
            {
                return;
            }

            var deltaX = currentPoint.X - _lastMousePoint.X;
            var deltaY = currentPoint.Y - _lastMousePoint.Y;
            var distance = Math.Sqrt((deltaX * deltaX) + (deltaY * deltaY));
            if (distance > 0)
            {
                var day = GetOrCreateDayLocked(now.Date);
                day.MouseDistancePixels += distance;
                _lastMousePoint = currentPoint;
                MarkActivityLocked(now);
                shouldNotify = true;
            }
        }

        if (shouldNotify)
        {
            NotifyStatsChanged();
        }
    }

    private void AccumulateActiveTimeLocked(DateTime now)
    {
        // Aktivní čas se přičítá jen do 60 s od posledního vstupu a umí se rozdělit přes půlnoc.
        if (_lastActiveAccountingTime == DateTime.MinValue)
        {
            _lastActiveAccountingTime = now;
            return;
        }

        if (_lastActivityTime == DateTime.MinValue)
        {
            _lastActiveAccountingTime = now;
            return;
        }

        var activeUntil = _lastActivityTime.AddSeconds(60);
        var effectiveEnd = now < activeUntil ? now : activeUntil;
        if (effectiveEnd <= _lastActiveAccountingTime)
        {
            _lastActiveAccountingTime = now;
            return;
        }

        AddActiveMinutesAcrossDaysLocked(_lastActiveAccountingTime, effectiveEnd);
        _lastActiveAccountingTime = now;
    }

    private void AddActiveMinutesAcrossDaysLocked(DateTime start, DateTime end)
    {
        if (end <= start)
        {
            return;
        }

        var cursor = start;
        while (cursor < end)
        {
            var dayEnd = cursor.Date.AddDays(1);
            var segmentEnd = end < dayEnd ? end : dayEnd;
            var day = GetOrCreateDayLocked(cursor.Date);
            day.ActiveMinutes += (segmentEnd - cursor).TotalMinutes;
            cursor = segmentEnd;
        }
    }

    private void EnsureCurrentDayLocked(DateTime now)
    {
        var today = now.Date;
        if (today == _currentDay)
        {
            EnsureDayExistsLocked(today);
            return;
        }

        FinalizeTypingSessionLocked();
        _lastStreakKeyTime = null;
        _currentTypingStreak = 0;
        _currentDay = today;
        EnsureDayExistsLocked(today);
        PruneOldDaysLocked(today);
    }

    private void EnsureDayExistsLocked(DateTime date)
    {
        var key = Utils.ToDayKey(date);
        if (!_statsData.Days.ContainsKey(key))
        {
            _statsData.Days[key] = new DayStats();
        }

        if (_statsData.FirstTrackedDay == default)
        {
            _statsData.FirstTrackedDay = date;
        }
    }

    private DayStats GetOrCreateDayLocked(DateTime date)
    {
        EnsureDayExistsLocked(date);
        return _statsData.Days[Utils.ToDayKey(date)];
    }

    private void PruneOldDaysLocked(DateTime today)
    {
        var threshold = today.AddDays(-89);
        var keysToRemove = _statsData.Days.Keys
            .Where(key => Utils.TryParseDayKey(key, out var date) && date.Date < threshold)
            .ToList();

        foreach (var key in keysToRemove)
        {
            _statsData.Days.Remove(key);
        }

        var remainingDates = _statsData.Days.Keys
            .Select(key => Utils.TryParseDayKey(key, out var date) ? date : (DateTime?)null)
            .Where(date => date.HasValue)
            .Select(date => date!.Value)
            .OrderBy(date => date)
            .ToList();

        if (remainingDates.Count > 0)
        {
            _statsData.FirstTrackedDay = remainingDates[0];
        }
    }

    private void MarkActivityLocked(DateTime now)
    {
        _lastActivityTime = now;
        if (_lastActiveAccountingTime == DateTime.MinValue)
        {
            _lastActiveAccountingTime = now;
        }
    }

    private void UpdateTypingSessionLocked(DateTime now)
    {
        // WPM session končí po 3 s bez kláves, takže nová sekvence začne novým vzorkem.
        if (_typingSessionLastKeyTime.HasValue && now - _typingSessionLastKeyTime.Value > TimeSpan.FromSeconds(3))
        {
            FinalizeTypingSessionLocked();
        }

        if (!_typingSessionStart.HasValue)
        {
            _typingSessionStart = now;
            _typingSessionKeyCount = 1;
            _typingSessionLastKeyTime = now;
            return;
        }

        _typingSessionKeyCount++;
        _typingSessionLastKeyTime = now;
    }

    private void UpdateTypingStreakLocked(DateTime now, DayStats day)
    {
        if (_lastStreakKeyTime.HasValue && now - _lastStreakKeyTime.Value < TimeSpan.FromSeconds(2))
        {
            _currentTypingStreak++;
        }
        else
        {
            _currentTypingStreak = 1;
        }

        _lastStreakKeyTime = now;
        day.LongestTypingStreak = Math.Max(day.LongestTypingStreak, _currentTypingStreak);
    }

    private void FinalizeTypingSessionLocked()
    {
        if (!_typingSessionStart.HasValue || !_typingSessionLastKeyTime.HasValue || _typingSessionKeyCount == 0)
        {
            _typingSessionStart = null;
            _typingSessionLastKeyTime = null;
            _typingSessionKeyCount = 0;
            return;
        }

        // Průměrné WPM držíme jako průběžný vážený průměr nad uzavřenými sessions daného dne.
        var sessionDate = _typingSessionLastKeyTime.Value.Date;
        var day = GetOrCreateDayLocked(sessionDate);
        var durationMinutes = Math.Max((_typingSessionLastKeyTime.Value - _typingSessionStart.Value).TotalMinutes, 1d / 60d);
        var wpm = (_typingSessionKeyCount / 5d) / durationMinutes;
        day.AverageWPM = ((day.AverageWPM * day.WPMSessionCount) + wpm) / (day.WPMSessionCount + 1);
        day.WPMSessionCount++;

        _typingSessionStart = null;
        _typingSessionLastKeyTime = null;
        _typingSessionKeyCount = 0;
    }

    private bool IsDoubleClickLocked(ref DateTime lastClickTime, ref Point lastClickPoint, DateTime currentTime, Point currentPoint)
    {
        var isDoubleClick =
            lastClickTime != DateTime.MinValue &&
            currentTime - lastClickTime <= TimeSpan.FromMilliseconds(GetDoubleClickTime()) &&
            Math.Abs(currentPoint.X - lastClickPoint.X) <= SystemInformation.DoubleClickSize.Width &&
            Math.Abs(currentPoint.Y - lastClickPoint.Y) <= SystemInformation.DoubleClickSize.Height;

        lastClickTime = currentTime;
        lastClickPoint = currentPoint;
        return isDoubleClick;
    }

    private void SaveStatsLocked()
    {
        if (File.Exists(_statsFilePath))
        {
            File.Copy(_statsFilePath, _backupFilePath, overwrite: true);
        }

        var json = JsonSerializer.Serialize(_statsData, JsonOptions);
        File.WriteAllText(_statsFilePath, json);
    }

    private void SaveConfigLocked()
    {
        var json = JsonSerializer.Serialize(_config, JsonOptions);
        File.WriteAllText(_configFilePath, json);
    }

    private void NotifyStatsChanged(bool force = false)
    {
        var shouldRaise = false;
        var nowUtc = DateTime.UtcNow;

        lock (_syncRoot)
        {
            if (force || nowUtc - _lastStatsNotificationUtc >= TimeSpan.FromMilliseconds(250))
            {
                _lastStatsNotificationUtc = nowUtc;
                shouldRaise = true;
            }
        }

        if (shouldRaise)
        {
            StatsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void OnConfigChanged()
    {
        ConfigChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _saveTimer.Stop();
        _activityTimer.Stop();
        _mouseDistanceTimer.Stop();
        FlushAndSave();
        _saveTimer.Dispose();
        _activityTimer.Dispose();
        _mouseDistanceTimer.Dispose();
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern uint GetDoubleClickTime();

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private static bool IsControlPressed()
    {
        const int highBitMask = 0x8000;
        return (GetAsyncKeyState((int)Keys.ControlKey) & highBitMask) != 0;
    }
}
