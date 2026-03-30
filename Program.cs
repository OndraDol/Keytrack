using System.Runtime.InteropServices;

namespace KeyStatsTracker;

internal static class Program
{
    private const string MutexName = "KeyStatsTracker.SingleInstance";
    private const string ShowAppMessageName = "WM_SHOWAPP_KEYSTATSTRACKER";

    [STAThread]
    private static void Main()
    {
        // Aplikace běží bez hlavního okna v Application.Run(Form); vše řídí vlastní ApplicationContext.
        ApplicationConfiguration.Initialize();

        using var mutex = new Mutex(initiallyOwned: true, MutexName, out var createdNew);
        var showAppMessage = RegisterWindowMessage(ShowAppMessageName);

        if (!createdNew)
        {
            // Druhá instance pouze probudí tu první a sama ihned skončí.
            PostMessage((IntPtr)0xffff, showAppMessage, IntPtr.Zero, IntPtr.Zero);
            return;
        }

        using var context = new KeyStatsApplicationContext(showAppMessage);
        Application.Run(context);
        GC.KeepAlive(mutex);
    }

    private sealed class KeyStatsApplicationContext : ApplicationContext
    {
        private readonly StatsEngine _statsEngine;
        private readonly StatsExporter _statsExporter;
        private readonly ScheduledExporter _scheduledExporter;
        private readonly TrayManager _trayManager;
        private readonly GlobalHooks _globalHooks;
        private readonly MessageWindow _messageWindow;
        private readonly MainForm _mainForm;
        private bool _isExiting;

        public KeyStatsApplicationContext(uint showAppMessage)
        {
            _statsEngine = new StatsEngine();
            _statsExporter = new StatsExporter();
            _scheduledExporter = new ScheduledExporter(_statsEngine, _statsExporter);
            _trayManager = new TrayManager(_statsEngine);
            _globalHooks = new GlobalHooks();
            _messageWindow = new MessageWindow(showAppMessage);
            _mainForm = new MainForm(_statsEngine);

            _messageWindow.ShowAppRequested += (_, _) => ShowMainForm();
            _trayManager.OpenRequested += (_, _) => ShowMainForm();
            _trayManager.ExportRequested += (_, range) => ExportWithDialog(range);
            _trayManager.AutostartToggled += (_, enabled) => _statsEngine.SetAutostart(enabled);
            _trayManager.ResetTodayRequested += (_, _) => ResetTodayWithConfirmation();
            _trayManager.ExitRequested += (_, _) => ExitThread();

            _scheduledExporter.ExportFailed += (_, message) =>
            {
                _trayManager.ShowBalloon("KeyStats Tracker", message, ToolTipIcon.Warning);
            };

            _globalHooks.KeyDown += (_, key) => _statsEngine.RecordKeyDown(key);
            _globalHooks.MouseClick += (_, args) => _statsEngine.RecordMouseClick(args.Button, args.Position);
            _globalHooks.MouseMove += (_, point) => _statsEngine.RecordMouseMove(point);
            _globalHooks.MouseWheel += (_, delta) => _statsEngine.RecordMouseWheel(delta);
            _globalHooks.Start();

            _mainForm.ManualExportRequested += (_, _) => ExportWithDialog(_statsEngine.GetConfigSnapshot().Export.Range);
            _mainForm.ExportNowRequested += (_, _) => ExportConfiguredNow();

            ShowMainForm();
            _scheduledExporter.CheckAndExportIfDue();
        }

        private void ShowMainForm()
        {
            if (_mainForm.IsDisposed)
            {
                return;
            }

            if (!_mainForm.Visible)
            {
                _mainForm.Show();
            }

            if (_mainForm.WindowState == FormWindowState.Minimized)
            {
                _mainForm.WindowState = FormWindowState.Normal;
            }

            _mainForm.ShowInTaskbar = true;
            _mainForm.BringToFront();
            _mainForm.Activate();
        }

        private void ResetTodayWithConfirmation()
        {
            var result = MessageBox.Show(
                _mainForm,
                "Opravdu chceš resetovat dnešní statistiky?",
                "Potvrzení resetu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _statsEngine.ResetToday();
                _trayManager.ShowBalloon("KeyStats Tracker", "Dnešní statistiky byly resetovány.");
            }
        }

        private void ExportConfiguredNow()
        {
            if (_scheduledExporter.ExportNow())
            {
                _trayManager.ShowBalloon("KeyStats Tracker", "Export do nastaveného adresáře byl dokončen.");
                return;
            }

            MessageBox.Show(
                _mainForm,
                "Export do nastaveného adresáře se nepodařilo dokončit. Zkontroluj prosím nastavení exportu.",
                "Export se nezdařil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void ExportWithDialog(ExportRange range)
        {
            using var saveDialog = new SaveFileDialog
            {
                Title = "Exportovat statistiky do Markdown",
                Filter = "Markdown (*.md)|*.md|Všechny soubory (*.*)|*.*",
                DefaultExt = "md",
                AddExtension = true,
                FileName = Utils.GetDefaultExportFileName()
            };

            if (saveDialog.ShowDialog(_mainForm) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _statsExporter.ExportToMarkdown(_statsEngine.GetDataSnapshot(), saveDialog.FileName, range);
                _trayManager.ShowBalloon("KeyStats Tracker", "Export statistik byl dokončen.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    _mainForm,
                    $"Export selhal: {ex.Message}",
                    "Chyba exportu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        protected override void ExitThreadCore()
        {
            if (_isExiting)
            {
                base.ExitThreadCore();
                return;
            }

            _isExiting = true;

            try
            {
                // Nejdřív flush statistik, až potom případný finální export, aby report obsahoval poslední stav.
                _statsEngine.FlushAndSave();
                _scheduledExporter.ExportOnShutdown();

                _mainForm.AllowClose = true;
                _mainForm.Close();
                _mainForm.Dispose();
                _globalHooks.Dispose();
                _scheduledExporter.Dispose();
                _trayManager.Dispose();
                _messageWindow.Dispose();
                _statsEngine.Dispose();
            }
            finally
            {
                base.ExitThreadCore();
            }
        }
    }

    private sealed class MessageWindow : NativeWindow, IDisposable
    {
        private readonly uint _showAppMessage;
        private bool _disposed;

        public MessageWindow(uint showAppMessage)
        {
            _showAppMessage = showAppMessage;
            CreateHandle(new CreateParams
            {
                Caption = "KeyStatsTrackerHiddenWindow",
                X = -32000,
                Y = -32000,
                Width = 1,
                Height = 1,
                Style = 0
            });
        }

        public event EventHandler? ShowAppRequested;

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == _showAppMessage)
            {
                ShowAppRequested?.Invoke(this, EventArgs.Empty);
            }

            base.WndProc(ref m);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            DestroyHandle();
        }
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern uint RegisterWindowMessage(string lpString);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
}
