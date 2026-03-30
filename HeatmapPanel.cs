using System.Drawing.Drawing2D;

namespace KeyStatsTracker;

public sealed class HeatmapPanel : Panel
{
    private readonly List<HeatmapKey[]> _rows =
    [
        [
            new("Esc", 1f),
            new("1", 1f),
            new("2", 1f),
            new("3", 1f),
            new("4", 1f),
            new("5", 1f),
            new("6", 1f),
            new("7", 1f),
            new("8", 1f),
            new("9", 1f),
            new("0", 1f),
            new("-", 1f),
            new("=", 1f),
            new("Backspace", 2f)
        ],
        [
            new("Tab", 1.5f),
            new("Q", 1f),
            new("W", 1f),
            new("E", 1f),
            new("R", 1f),
            new("T", 1f),
            new("Y", 1f),
            new("U", 1f),
            new("I", 1f),
            new("O", 1f),
            new("P", 1f),
            new("[", 1f),
            new("]", 1f),
            new("\\", 1.5f)
        ],
        [
            new("CapsLock", 1.8f),
            new("A", 1f),
            new("S", 1f),
            new("D", 1f),
            new("F", 1f),
            new("G", 1f),
            new("H", 1f),
            new("J", 1f),
            new("K", 1f),
            new("L", 1f),
            new(";", 1f),
            new("'", 1f),
            new("Enter", 2.2f)
        ],
        [
            new("Shift", 2.3f),
            new("Z", 1f),
            new("X", 1f),
            new("C", 1f),
            new("V", 1f),
            new("B", 1f),
            new("N", 1f),
            new("M", 1f),
            new(",", 1f),
            new(".", 1f),
            new("/", 1f),
            new("Shift", 2.7f)
        ],
        [
            new("Ctrl", 1.3f),
            new("Alt", 1.3f),
            new("Space", 6.2f),
            new("Alt", 1.3f),
            new("Ctrl", 1.3f)
        ]
    ];

    private IReadOnlyDictionary<string, long> _keyCounts = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

    public HeatmapPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Utils.CardColor;
    }

    public IReadOnlyDictionary<string, long> KeyCounts
    {
        get => _keyCounts;
        set
        {
            _keyCounts = value ?? new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        // Heatmapa používá pevný US QWERTY layout a barvu interpoluje podle relativní četnosti klávesy.
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Utils.CardColor);
        Utils.DrawRoundedCard(e.Graphics, ClientRectangle, Utils.CardColor, Utils.BorderColor);

        var maxValue = Math.Max(_keyCounts.Values.DefaultIfEmpty(0).Max(), 1L);
        var padding = 18f;
        var gap = 8f;
        var maxUnits = _rows.Max(row => row.Sum(key => key.WidthUnits));
        var longestRow = _rows.Max(row => row.Length);
        var unitWidth = (ClientSize.Width - (padding * 2) - ((longestRow - 1) * gap)) / maxUnits;
        var rowHeight = Math.Min(58f, (ClientSize.Height - (padding * 2) - ((_rows.Count - 1) * gap)) / _rows.Count);

        using var labelFont = new Font("Segoe UI", 9f, FontStyle.Bold, GraphicsUnit.Point);
        using var countFont = new Font("Segoe UI", 7.5f, FontStyle.Regular, GraphicsUnit.Point);
        using var textBrush = new SolidBrush(Utils.TextColor);
        using var countBrush = new SolidBrush(Utils.MutedTextColor);

        for (var rowIndex = 0; rowIndex < _rows.Count; rowIndex++)
        {
            var row = _rows[rowIndex];
            var totalUnits = row.Sum(key => key.WidthUnits);
            var x = padding + ((maxUnits - totalUnits) * unitWidth / 2f);
            var y = padding + (rowIndex * (rowHeight + gap));

            foreach (var key in row)
            {
                var width = (key.WidthUnits * unitWidth) + ((key.WidthUnits - 1) * gap);
                var rect = new RectangleF(x, y, width, rowHeight);
                var count = GetKeyCount(key.Name);
                var fillColor = GetHeatColor(count, maxValue);

                using var brush = new SolidBrush(fillColor);
                using var borderPen = new Pen(Utils.BorderColor, 1f);
                using var path = Utils.CreateRoundedRectangle(Rectangle.Round(rect), 10);

                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(borderPen, path);

                var labelRect = new RectangleF(rect.Left, rect.Top + 8, rect.Width, rect.Height / 2f - 4);
                var countRect = new RectangleF(rect.Left, rect.Top + rect.Height / 2f - 4, rect.Width, rect.Height / 2f);
                using var labelFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                e.Graphics.DrawString(key.Name, labelFont, textBrush, labelRect, labelFormat);
                e.Graphics.DrawString(Utils.FormatLong(count), countFont, countBrush, countRect, labelFormat);

                x += width + gap;
            }
        }
    }

    private long GetKeyCount(string keyName)
    {
        return _keyCounts.TryGetValue(keyName, out var count) ? count : 0;
    }

    private static Color GetHeatColor(long count, long maxValue)
    {
        if (count <= 0 || maxValue <= 0)
        {
            return Utils.BackgroundColor;
        }

        var ratio = count / (double)maxValue;
        if (ratio < 0.33d)
        {
            return Utils.InterpolateColor(Utils.BackgroundColor, ColorTranslator.FromHtml("#00a676"), ratio / 0.33d);
        }

        if (ratio < 0.66d)
        {
            return Utils.InterpolateColor(ColorTranslator.FromHtml("#00a676"), ColorTranslator.FromHtml("#facc15"), (ratio - 0.33d) / 0.33d);
        }

        return Utils.InterpolateColor(ColorTranslator.FromHtml("#facc15"), Utils.HighlightColor, (ratio - 0.66d) / 0.34d);
    }

    private sealed record HeatmapKey(string Name, float WidthUnits);
}
