using System.Drawing.Drawing2D;

namespace KeyStatsTracker;

public enum ChartDisplayMode
{
    VerticalBars,
    HorizontalBars
}

public sealed record ChartDataPoint
{
    public string Label { get; init; } = string.Empty;
    public double Value { get; init; }
    public string Tooltip { get; init; } = string.Empty;
    public bool Highlight { get; init; }
    public bool Peak { get; init; }
}

public sealed class ChartPanel : Panel
{
    private readonly ToolTip _toolTip;
    private readonly List<(RectangleF Bounds, string Tooltip)> _hotZones = new();
    private IReadOnlyList<ChartDataPoint> _dataPoints = Array.Empty<ChartDataPoint>();
    private string _lastTooltip = string.Empty;

    public ChartPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Utils.CardColor;
        ForeColor = Utils.TextColor;
        _toolTip = new ToolTip
        {
            BackColor = Utils.CardColor,
            ForeColor = Utils.TextColor
        };
    }

    public ChartDisplayMode DisplayMode { get; set; } = ChartDisplayMode.VerticalBars;
    public string ChartTitle { get; set; } = string.Empty;

    public IReadOnlyList<ChartDataPoint> DataPoints
    {
        get => _dataPoints;
        set
        {
            _dataPoints = value ?? Array.Empty<ChartDataPoint>();
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        // Celý graf kreslíme ručně přes GDI+, včetně gridu, os a hover oblastí pro tooltip.
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Utils.CardColor);
        _hotZones.Clear();

        var bounds = ClientRectangle;
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        Utils.DrawRoundedCard(e.Graphics, bounds, Utils.CardColor, Utils.BorderColor);

        using var titleFont = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        using var axisFont = new Font("Segoe UI", 8f, FontStyle.Regular, GraphicsUnit.Point);
        using var titleBrush = new SolidBrush(Utils.TextColor);
        using var axisBrush = new SolidBrush(Utils.MutedTextColor);
        using var gridPen = new Pen(Utils.GridColor, 1f);
        using var axisPen = new Pen(Utils.BorderColor, 1f);

        var titleHeight = string.IsNullOrWhiteSpace(ChartTitle) ? 0 : 28;
        if (!string.IsNullOrWhiteSpace(ChartTitle))
        {
            e.Graphics.DrawString(ChartTitle, titleFont, titleBrush, new PointF(16, 12));
        }

        if (_dataPoints.Count == 0)
        {
            e.Graphics.DrawString("Zatím bez dat", titleFont, axisBrush, new PointF(16, 16 + titleHeight));
            return;
        }

        var maxValue = Math.Max(_dataPoints.Max(point => point.Value), 1d);

        if (DisplayMode == ChartDisplayMode.VerticalBars)
        {
            DrawVerticalBars(e.Graphics, bounds, titleHeight, axisFont, axisBrush, gridPen, axisPen, maxValue);
        }
        else
        {
            DrawHorizontalBars(e.Graphics, bounds, titleHeight, axisFont, axisBrush, gridPen, axisPen, maxValue);
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        foreach (var hotZone in _hotZones)
        {
            if (!hotZone.Bounds.Contains(e.Location))
            {
                continue;
            }

            if (_lastTooltip != hotZone.Tooltip)
            {
                _lastTooltip = hotZone.Tooltip;
                _toolTip.SetToolTip(this, hotZone.Tooltip);
            }

            return;
        }

        if (!string.IsNullOrEmpty(_lastTooltip))
        {
            _lastTooltip = string.Empty;
            _toolTip.SetToolTip(this, string.Empty);
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _lastTooltip = string.Empty;
        _toolTip.SetToolTip(this, string.Empty);
    }

    private void DrawVerticalBars(
        Graphics graphics,
        Rectangle bounds,
        int titleHeight,
        Font axisFont,
        Brush axisBrush,
        Pen gridPen,
        Pen axisPen,
        double maxValue)
    {
        var chartArea = new RectangleF(52, 18 + titleHeight, bounds.Width - 68, bounds.Height - (titleHeight + 62));
        if (chartArea.Width <= 0 || chartArea.Height <= 0)
        {
            return;
        }

        DrawHorizontalGrid(graphics, chartArea, axisFont, axisBrush, gridPen, maxValue);
        graphics.DrawLine(axisPen, chartArea.Left, chartArea.Bottom, chartArea.Right, chartArea.Bottom);
        graphics.DrawLine(axisPen, chartArea.Left, chartArea.Top, chartArea.Left, chartArea.Bottom);

        var gap = 6f;
        var barWidth = Math.Max(8f, (chartArea.Width - ((_dataPoints.Count - 1) * gap)) / _dataPoints.Count);

        for (var index = 0; index < _dataPoints.Count; index++)
        {
            var point = _dataPoints[index];
            var ratio = point.Value / maxValue;
            var height = (float)(chartArea.Height * ratio);
            var left = chartArea.Left + (index * (barWidth + gap));
            var rect = new RectangleF(left, chartArea.Bottom - height, barWidth, height);
            DrawBar(graphics, rect, point);
            _hotZones.Add((rect, string.IsNullOrWhiteSpace(point.Tooltip) ? $"{point.Label}: {point.Value:0}" : point.Tooltip));

            using var labelFormat = new StringFormat
            {
                Alignment = StringAlignment.Center
            };
            graphics.DrawString(point.Label, axisFont, axisBrush, new RectangleF(left - 4, chartArea.Bottom + 6, barWidth + 8, 18), labelFormat);
        }
    }

    private void DrawHorizontalBars(
        Graphics graphics,
        Rectangle bounds,
        int titleHeight,
        Font axisFont,
        Brush axisBrush,
        Pen gridPen,
        Pen axisPen,
        double maxValue)
    {
        var chartArea = new RectangleF(84, 18 + titleHeight, bounds.Width - 104, bounds.Height - (titleHeight + 36));
        if (chartArea.Width <= 0 || chartArea.Height <= 0)
        {
            return;
        }

        DrawVerticalGrid(graphics, chartArea, gridPen, maxValue);
        graphics.DrawLine(axisPen, chartArea.Left, chartArea.Bottom, chartArea.Right, chartArea.Bottom);
        graphics.DrawLine(axisPen, chartArea.Left, chartArea.Top, chartArea.Left, chartArea.Bottom);

        var gap = 4f;
        var barHeight = Math.Max(8f, (chartArea.Height - ((_dataPoints.Count - 1) * gap)) / _dataPoints.Count);

        for (var index = 0; index < _dataPoints.Count; index++)
        {
            var point = _dataPoints[index];
            var ratio = point.Value / maxValue;
            var width = (float)(chartArea.Width * ratio);
            var top = chartArea.Top + (index * (barHeight + gap));
            var rect = new RectangleF(chartArea.Left, top, width, barHeight);
            DrawBar(graphics, rect, point);
            _hotZones.Add((rect, string.IsNullOrWhiteSpace(point.Tooltip) ? $"{point.Label}: {point.Value:0}" : point.Tooltip));

            var labelRect = new RectangleF(8, top - 1, 70, barHeight + 2);
            graphics.DrawString(point.Label, axisFont, axisBrush, labelRect);
        }
    }

    private void DrawHorizontalGrid(Graphics graphics, RectangleF area, Font axisFont, Brush axisBrush, Pen gridPen, double maxValue)
    {
        for (var step = 0; step <= 4; step++)
        {
            var ratio = step / 4f;
            var y = area.Bottom - (area.Height * ratio);
            graphics.DrawLine(gridPen, area.Left, y, area.Right, y);

            var value = maxValue * ratio;
            graphics.DrawString(value.ToString("0"), axisFont, axisBrush, new RectangleF(4, y - 8, 42, 16));
        }
    }

    private void DrawVerticalGrid(Graphics graphics, RectangleF area, Pen gridPen, double maxValue)
    {
        for (var step = 0; step <= 4; step++)
        {
            var ratio = step / 4f;
            var x = area.Left + (area.Width * ratio);
            graphics.DrawLine(gridPen, x, area.Top, x, area.Bottom);

            using var font = new Font("Segoe UI", 8f);
            using var brush = new SolidBrush(Utils.MutedTextColor);
            graphics.DrawString((maxValue * ratio).ToString("0"), font, brush, new PointF(x - 10, area.Bottom + 6));
        }
    }

    private static void DrawBar(Graphics graphics, RectangleF rect, ChartDataPoint point)
    {
        if (rect.Width <= 0 || rect.Height <= 0)
        {
            return;
        }

        var fillColor = point.Peak
            ? Utils.HighlightColor
            : point.Highlight
                ? ColorTranslator.FromHtml("#f59e0b")
                : Utils.AccentColor;

        var borderColor = point.Peak ? ColorTranslator.FromHtml("#ff8ba7") : Utils.BorderColor;

        using var brush = new LinearGradientBrush(rect, ControlPaint.Light(fillColor), fillColor, LinearGradientMode.Vertical);
        using var pen = new Pen(borderColor, 1f);
        using var path = Utils.CreateRoundedRectangle(Rectangle.Round(rect), 6);

        graphics.FillPath(brush, path);
        graphics.DrawPath(pen, path);
    }
}
