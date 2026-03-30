using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace KeyStatsTracker;

public sealed class TrayManager : IDisposable
{
    private readonly StatsEngine _statsEngine;
    private readonly NotifyIcon _notifyIcon;
    private readonly ContextMenuStrip _contextMenu;
    private readonly ToolStripMenuItem _autostartMenuItem;
    private readonly IntPtr _iconHandle;
    private bool _disposed;

    public TrayManager(StatsEngine statsEngine)
    {
        _statsEngine = statsEngine;

        _contextMenu = new ContextMenuStrip
        {
            BackColor = Utils.CardColor,
            ForeColor = Utils.TextColor
        };

        var openItem = new ToolStripMenuItem("Otevřít KeyStats");
        openItem.Click += (_, _) => OpenRequested?.Invoke(this, EventArgs.Empty);
        _contextMenu.Items.Add(openItem);
        _contextMenu.Items.Add(new ToolStripSeparator());

        var exportMenu = new ToolStripMenuItem("Exportovat statistiky");
        exportMenu.DropDownItems.Add(CreateExportItem("Dnes", ExportRange.Today));
        exportMenu.DropDownItems.Add(CreateExportItem("7 dní", ExportRange.Last7Days));
        exportMenu.DropDownItems.Add(CreateExportItem("30 dní", ExportRange.Last30Days));
        exportMenu.DropDownItems.Add(CreateExportItem("Vše", ExportRange.AllTime));
        _contextMenu.Items.Add(exportMenu);

        _autostartMenuItem = new ToolStripMenuItem("Spustit s Windows")
        {
            CheckOnClick = true
        };
        _autostartMenuItem.Click += (_, _) => AutostartToggled?.Invoke(this, _autostartMenuItem.Checked);
        _contextMenu.Items.Add(_autostartMenuItem);

        var resetItem = new ToolStripMenuItem("Resetovat dnešní data");
        resetItem.Click += (_, _) => ResetTodayRequested?.Invoke(this, EventArgs.Empty);
        _contextMenu.Items.Add(resetItem);

        _contextMenu.Items.Add(new ToolStripSeparator());

        var exitItem = new ToolStripMenuItem("Ukončit");
        exitItem.Click += (_, _) => ExitRequested?.Invoke(this, EventArgs.Empty);
        _contextMenu.Items.Add(exitItem);

        _iconHandle = CreateTrayIconHandle();
        _notifyIcon = new NotifyIcon
        {
            Visible = true,
            ContextMenuStrip = _contextMenu,
            Icon = Icon.FromHandle(_iconHandle),
            Text = "KeyStats Tracker"
        };
        _notifyIcon.DoubleClick += (_, _) => OpenRequested?.Invoke(this, EventArgs.Empty);

        _statsEngine.StatsChanged += (_, _) => RefreshFromStats();
        _statsEngine.ConfigChanged += (_, _) => RefreshFromConfig();

        RefreshFromConfig();
        RefreshFromStats();
    }

    public event EventHandler? OpenRequested;
    public event EventHandler<ExportRange>? ExportRequested;
    public event EventHandler<bool>? AutostartToggled;
    public event EventHandler? ResetTodayRequested;
    public event EventHandler? ExitRequested;

    public void ShowBalloon(string title, string text, ToolTipIcon icon = ToolTipIcon.Info)
    {
        _notifyIcon.BalloonTipTitle = title;
        _notifyIcon.BalloonTipText = text;
        _notifyIcon.BalloonTipIcon = icon;
        _notifyIcon.ShowBalloonTip(4000);
    }

    private ToolStripMenuItem CreateExportItem(string text, ExportRange range)
    {
        var item = new ToolStripMenuItem(text);
        item.Click += (_, _) => ExportRequested?.Invoke(this, range);
        return item;
    }

    private void RefreshFromStats()
    {
        var data = _statsEngine.GetDataSnapshot();
        var today = data.TryGetDay(DateTime.Today) ?? new DayStats();
        var clicks = today.TotalClicks;
        var tooltip = $"KeyStats: {today.TotalKeyPresses} kláves, {clicks} kliků";
        _notifyIcon.Text = tooltip.Length > 63 ? tooltip[..63] : tooltip;
    }

    private void RefreshFromConfig()
    {
        var config = _statsEngine.GetConfigSnapshot();
        _autostartMenuItem.Checked = config.StartWithWindows;
    }

    private static IntPtr CreateTrayIconHandle()
    {
        // Ikonu generujeme programaticky, aby projekt neměl externí asset jen kvůli tray.
        using var bitmap = new Bitmap(16, 16);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.Clear(Color.Transparent);

        using var backgroundBrush = new SolidBrush(Utils.AccentColor);
        graphics.FillRectangle(backgroundBrush, 0, 0, 16, 16);

        using var borderPen = new Pen(Utils.HighlightColor, 1.5f);
        graphics.DrawRectangle(borderPen, 0, 0, 15, 15);

        using var font = new Font("Segoe UI", 7f, FontStyle.Bold, GraphicsUnit.Point);
        using var textBrush = new SolidBrush(Color.White);
        var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        graphics.DrawString("KS", font, textBrush, new RectangleF(0, 0, 16, 16), format);

        return bitmap.GetHicon();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        _contextMenu.Dispose();

        if (_iconHandle != IntPtr.Zero)
        {
            DestroyIcon(_iconHandle);
        }
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(IntPtr hIcon);
}
