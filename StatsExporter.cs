using System.Text;

namespace KeyStatsTracker;

public sealed class StatsExporter
{
    public void ExportToMarkdown(StatsData data, string filePath, ExportRange range)
    {
        var now = DateTime.Now;
        var dataset = Utils.BuildExportDataset(data, range, now);
        var aggregate = dataset.Aggregate;
        var builder = new StringBuilder();

        builder.AppendLine("# 📊 KeyStats Tracker — Report");
        builder.AppendLine();
        builder.AppendLine($"> Vygenerováno: {Utils.FormatDateTime(now)} | Období: {Utils.GetRangeLabel(dataset)}");
        builder.AppendLine();
        builder.AppendLine("---");
        builder.AppendLine();
        builder.AppendLine("## ⌨️ Klávesnice");
        builder.AppendLine();
        builder.AppendLine("| Metrika | Hodnota |");
        builder.AppendLine("|---|---|");
        builder.AppendLine($"| Celkem stisknutých kláves | {Utils.FormatLong(aggregate.TotalKeyPresses)} |");
        builder.AppendLine($"| Průměr kláves/den | {GetAveragePerDay(dataset.Days.Count, aggregate.TotalKeyPresses)} |");
        builder.AppendLine($"| Backspace count | {Utils.FormatLong(aggregate.BackspaceCount)} ({Utils.FormatPercent(aggregate.BackspaceRatio)}) |");
        builder.AppendLine($"| Enter count | {Utils.FormatLong(aggregate.EnterCount)} |");
        builder.AppendLine($"| Ctrl+C / Ctrl+V / Ctrl+Z | {Utils.FormatLong(aggregate.CtrlCCount)} / {Utils.FormatLong(aggregate.CtrlVCount)} / {Utils.FormatLong(aggregate.CtrlZCount)} |");
        builder.AppendLine($"| Průměrné WPM | {aggregate.AverageWPM.ToString("0", Utils.CzechCulture)} |");
        builder.AppendLine($"| Nejdelší typing streak | {Utils.FormatLong(aggregate.LongestTypingStreak)} kláves |");
        builder.AppendLine();
        builder.AppendLine("## 🖱️ Myš");
        builder.AppendLine();
        builder.AppendLine("| Metrika | Hodnota |");
        builder.AppendLine("|---|---|");
        builder.AppendLine($"| Levý klik | {Utils.FormatLong(aggregate.TotalLeftClicks)} |");
        builder.AppendLine($"| Pravý klik | {Utils.FormatLong(aggregate.TotalRightClicks)} |");
        builder.AppendLine($"| Prostřední klik | {Utils.FormatLong(aggregate.TotalMiddleClicks)} |");
        builder.AppendLine($"| Double-click | {Utils.FormatLong(aggregate.DoubleClickCount)} |");
        builder.AppendLine($"| Vzdálenost myši | {Utils.FormatDistanceFromPixels(aggregate.MouseDistancePixels)} |");
        builder.AppendLine($"| Scroll nahoru / dolů | {Utils.FormatLong(aggregate.ScrollUpCount)} / {Utils.FormatLong(aggregate.ScrollDownCount)} |");
        builder.AppendLine();
        builder.AppendLine("## ⏱️ Aktivita");
        builder.AppendLine();
        builder.AppendLine("| Metrika | Hodnota |");
        builder.AppendLine("|---|---|");
        builder.AppendLine($"| Celkový aktivní čas | {Utils.FormatMinutes(aggregate.ActiveMinutes)} |");
        builder.AppendLine($"| Průměr aktivního času/den | {GetAverageMinutesPerDay(dataset.Days.Count, aggregate.ActiveMinutes)} |");
        builder.AppendLine($"| Nejaktivnější hodina | {Utils.FormatHourRange(Utils.GetPeakHour(aggregate.HourlyKeyPresses))} |");
        builder.AppendLine();
        builder.AppendLine("## 🔥 Top 10 kláves");
        builder.AppendLine();
        builder.AppendLine("| # | Klávesa | Počet |");
        builder.AppendLine("|---|---|---|");

        var topKeys = aggregate.KeyCounts
            .OrderByDescending(pair => pair.Value)
            .ThenBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase)
            .Take(10)
            .ToList();

        if (topKeys.Count == 0)
        {
            builder.AppendLine("| 1 | Bez dat | 0 |");
        }
        else
        {
            for (var index = 0; index < topKeys.Count; index++)
            {
                var pair = topKeys[index];
                builder.AppendLine($"| {index + 1} | {pair.Key} | {Utils.FormatLong(pair.Value)} |");
            }
        }

        builder.AppendLine();
        builder.AppendLine("## 📅 Denní přehled");
        builder.AppendLine();
        builder.AppendLine("| Datum | Klávesy | Kliky | WPM | Aktivní čas | Myš (m) |");
        builder.AppendLine("|---|---|---|---|---|---|");

        if (dataset.Days.Count == 0)
        {
            builder.AppendLine("| Bez dat | 0 | 0 | 0 | 0h 00min | 0 |");
        }
        else
        {
            foreach (var pair in dataset.Days.OrderByDescending(pair => pair.Key))
            {
                var day = pair.Value;
                builder.AppendLine(
                    $"| {Utils.FormatDateShort(pair.Key)} | {Utils.FormatLong(day.TotalKeyPresses)} | {Utils.FormatLong(day.TotalClicks)} | {day.AverageWPM.ToString("0", Utils.CzechCulture)} | {Utils.FormatMinutes(day.ActiveMinutes)} | {Utils.PixelsToMeters(day.MouseDistancePixels).ToString("0", Utils.CzechCulture)} |");
            }
        }

        builder.AppendLine();
        builder.AppendLine($"> Poslední aktualizace: {Utils.FormatDateTime(now)}");

        Directory.CreateDirectory(Path.GetDirectoryName(filePath) ?? ".");
        File.WriteAllText(filePath, builder.ToString(), Encoding.UTF8);
    }

    private static string GetAveragePerDay(int dayCount, long totalValue)
    {
        if (dayCount <= 0)
        {
            return "0";
        }

        var average = totalValue / (double)dayCount;
        return average.ToString("N0", Utils.CzechCulture);
    }

    private static string GetAverageMinutesPerDay(int dayCount, double totalMinutes)
    {
        if (dayCount <= 0)
        {
            return "0h 00min";
        }

        return Utils.FormatMinutes(totalMinutes / dayCount);
    }
}
