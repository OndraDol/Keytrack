using System.Globalization;

namespace KeyStatsTracker;

public class StatsData
{
    public Dictionary<string, DayStats> Days { get; set; } = new();
    public DateTime FirstTrackedDay { get; set; }

    public StatsData Clone()
    {
        var clone = new StatsData
        {
            FirstTrackedDay = FirstTrackedDay
        };

        foreach (var pair in Days)
        {
            clone.Days[pair.Key] = pair.Value.Clone();
        }

        return clone;
    }
}

public class DayStats
{
    public long TotalKeyPresses { get; set; }
    public long TotalLeftClicks { get; set; }
    public long TotalRightClicks { get; set; }
    public long TotalMiddleClicks { get; set; }
    public long BackspaceCount { get; set; }
    public long EnterCount { get; set; }
    public long CtrlCCount { get; set; }
    public long CtrlVCount { get; set; }
    public long CtrlZCount { get; set; }
    public long ScrollUpCount { get; set; }
    public long ScrollDownCount { get; set; }
    public long DoubleClickCount { get; set; }
    public double MouseDistancePixels { get; set; }
    public double ActiveMinutes { get; set; }
    public int LongestTypingStreak { get; set; }
    public double AverageWPM { get; set; }
    public int WPMSessionCount { get; set; }
    public Dictionary<string, long> KeyCounts { get; set; } = new();
    public long[] HourlyKeyPresses { get; set; } = new long[24];

    public DayStats Clone()
    {
        return new DayStats
        {
            TotalKeyPresses = TotalKeyPresses,
            TotalLeftClicks = TotalLeftClicks,
            TotalRightClicks = TotalRightClicks,
            TotalMiddleClicks = TotalMiddleClicks,
            BackspaceCount = BackspaceCount,
            EnterCount = EnterCount,
            CtrlCCount = CtrlCCount,
            CtrlVCount = CtrlVCount,
            CtrlZCount = CtrlZCount,
            ScrollUpCount = ScrollUpCount,
            ScrollDownCount = ScrollDownCount,
            DoubleClickCount = DoubleClickCount,
            MouseDistancePixels = MouseDistancePixels,
            ActiveMinutes = ActiveMinutes,
            LongestTypingStreak = LongestTypingStreak,
            AverageWPM = AverageWPM,
            WPMSessionCount = WPMSessionCount,
            KeyCounts = new Dictionary<string, long>(KeyCounts, StringComparer.OrdinalIgnoreCase),
            HourlyKeyPresses = (long[])HourlyKeyPresses.Clone()
        };
    }

    public long TotalClicks => TotalLeftClicks + TotalRightClicks + TotalMiddleClicks;
}

public class AppConfig
{
    public bool StartWithWindows { get; set; }
    public ExportConfig Export { get; set; } = new();

    public AppConfig Clone()
    {
        return new AppConfig
        {
            StartWithWindows = StartWithWindows,
            Export = Export.Clone()
        };
    }
}

public class ExportConfig
{
    public bool AutoExportEnabled { get; set; }
    public string ExportDirectory { get; set; } = string.Empty;
    public ExportInterval Interval { get; set; } = ExportInterval.Daily;
    public ExportRange Range { get; set; } = ExportRange.Last7Days;
    public DateTime LastExportTime { get; set; }

    public ExportConfig Clone()
    {
        return new ExportConfig
        {
            AutoExportEnabled = AutoExportEnabled,
            ExportDirectory = ExportDirectory,
            Interval = Interval,
            Range = Range,
            LastExportTime = LastExportTime
        };
    }
}

public enum ExportRange
{
    Today,
    Last7Days,
    Last30Days,
    AllTime
}

public enum ExportInterval
{
    Hourly,
    Daily,
    Weekly
}

public enum MouseButtonType
{
    Left,
    Right,
    Middle
}

public sealed class StatsAggregate
{
    public long TotalKeyPresses { get; set; }
    public long TotalLeftClicks { get; set; }
    public long TotalRightClicks { get; set; }
    public long TotalMiddleClicks { get; set; }
    public long BackspaceCount { get; set; }
    public long EnterCount { get; set; }
    public long CtrlCCount { get; set; }
    public long CtrlVCount { get; set; }
    public long CtrlZCount { get; set; }
    public long ScrollUpCount { get; set; }
    public long ScrollDownCount { get; set; }
    public long DoubleClickCount { get; set; }
    public double MouseDistancePixels { get; set; }
    public double ActiveMinutes { get; set; }
    public int LongestTypingStreak { get; set; }
    public double AverageWPM { get; set; }
    public int WPMSessionCount { get; set; }
    public Dictionary<string, long> KeyCounts { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public long[] HourlyKeyPresses { get; set; } = new long[24];

    public long TotalClicks => TotalLeftClicks + TotalRightClicks + TotalMiddleClicks;
    public double BackspaceRatio => TotalKeyPresses == 0 ? 0 : (double)BackspaceCount / TotalKeyPresses * 100d;
}

public sealed class DailyHistoryRow
{
    public DateTime Date { get; init; }
    public long Keys { get; init; }
    public long Clicks { get; init; }
    public double Wpm { get; init; }
    public double ActiveMinutes { get; init; }
    public double MouseDistanceMeters { get; init; }
}

public sealed class ExportDataset
{
    public ExportRange Range { get; init; }
    public List<KeyValuePair<DateTime, DayStats>> Days { get; init; } = new();
    public StatsAggregate Aggregate { get; init; } = new();
    public DateTime? StartDate => Days.Count == 0 ? null : Days.Min(pair => pair.Key);
    public DateTime? EndDate => Days.Count == 0 ? null : Days.Max(pair => pair.Key);
}

public static class StatsDataExtensions
{
    public static DayStats? TryGetDay(this StatsData data, DateTime date)
    {
        return data.Days.TryGetValue(Utils.ToDayKey(date), out var stats) ? stats : null;
    }

    public static IEnumerable<KeyValuePair<DateTime, DayStats>> EnumerateDays(this StatsData data)
    {
        foreach (var pair in data.Days)
        {
            if (!DateTime.TryParseExact(pair.Key, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                continue;
            }

            yield return new KeyValuePair<DateTime, DayStats>(date, pair.Value);
        }
    }
}
