namespace KeyStatsTracker;

public partial class MainForm : Form
{
    private readonly StatsEngine _statsEngine;
    private readonly Dictionary<ExportInterval, string> _intervalLabels = new()
    {
        [ExportInterval.Hourly] = "Každou hodinu",
        [ExportInterval.Daily] = "Denně",
        [ExportInterval.Weekly] = "Týdně"
    };
    private readonly Dictionary<ExportRange, string> _rangeLabels = new()
    {
        [ExportRange.Today] = "Dnes",
        [ExportRange.Last7Days] = "Posledních 7 dní",
        [ExportRange.Last30Days] = "Posledních 30 dní",
        [ExportRange.AllTime] = "Vše"
    };

    private bool _updatingSettings;

    private Label _lblTotalKeysValue = null!;
    private Label _lblTotalKeysSub = null!;
    private Label _lblClicksValue = null!;
    private Label _lblClicksSub = null!;
    private Label _lblWpmValue = null!;
    private Label _lblWpmSub = null!;
    private Label _lblDistanceValue = null!;
    private Label _lblDistanceSub = null!;
    private Label _lblBackspaceValue = null!;
    private Label _lblBackspaceSub = null!;
    private Label _lblCopyPasteValue = null!;
    private Label _lblCopyPasteSub = null!;
    private Label _lblScrollValue = null!;
    private Label _lblScrollSub = null!;
    private Label _lblEnterValue = null!;
    private Label _lblEnterSub = null!;
    private Label _lblStreakValue = null!;
    private Label _lblStreakSub = null!;
    private Label _lblActiveTimeValue = null!;
    private Label _lblActiveTimeSub = null!;

    public MainForm(StatsEngine statsEngine)
    {
        _statsEngine = statsEngine;
        InitializeComponent();
        ConfigureTheme();
        ConfigureDashboardCards();
        ConfigureHistoryGrid();
        ConfigureSettingsSources();
        HookEvents();
        RefreshUi();
    }

    public bool AllowClose { get; set; }

    public event EventHandler? ManualExportRequested;
    public event EventHandler? ExportNowRequested;

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!AllowClose && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            ShowInTaskbar = false;
            return;
        }

        base.OnFormClosing(e);
    }

    private void ConfigureTheme()
    {
        Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
        ForeColor = Utils.TextColor;

        foreach (var tabPage in tabMain.TabPages.OfType<TabPage>())
        {
            tabPage.UseVisualStyleBackColor = false;
            tabPage.BackColor = Utils.BackgroundColor;
            tabPage.ForeColor = Utils.TextColor;
        }

        btnExportMd.BackColor = Utils.AccentColor;
        btnExportMd.ForeColor = Color.White;
        btnExportMd.FlatAppearance.BorderColor = Utils.BorderColor;

        chkStartWithWindows.ForeColor = Utils.TextColor;
        chkAutoExport.ForeColor = Utils.TextColor;
        grpAutoExport.ForeColor = Utils.TextColor;

        txtExportDirectory.BackColor = Utils.CardColor;
        txtExportDirectory.ForeColor = Utils.TextColor;
        txtExportDirectory.BorderStyle = BorderStyle.FixedSingle;

        foreach (var button in new[] { btnBrowseExportDirectory, btnExportNow })
        {
            button.BackColor = Utils.AccentColor;
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderColor = Utils.BorderColor;
        }

        foreach (var combo in new[] { cboExportInterval, cboExportRange })
        {
            combo.BackColor = Utils.CardColor;
            combo.ForeColor = Utils.TextColor;
        }

        lblHeatmapLegend.ForeColor = Utils.MutedTextColor;
        rdoHeatmapToday.ForeColor = Utils.TextColor;
        rdoHeatmapAllTime.ForeColor = Utils.TextColor;
    }

    private void ConfigureDashboardCards()
    {
        AddCard(tlpTopCards, 0, 0, "🔤 Celkem kláves", out _lblTotalKeysValue, out _lblTotalKeysSub, true);
        AddCard(tlpTopCards, 1, 0, "🖱️ Celkem kliků", out _lblClicksValue, out _lblClicksSub, true);
        AddCard(tlpTopCards, 2, 0, "⌨️ Průměrné WPM dnes", out _lblWpmValue, out _lblWpmSub, true);
        AddCard(tlpTopCards, 3, 0, "🏃 Vzdálenost myši dnes", out _lblDistanceValue, out _lblDistanceSub, true);

        AddCard(tlpDetailCards, 0, 0, "Backspace ratio", out _lblBackspaceValue, out _lblBackspaceSub, false);
        AddCard(tlpDetailCards, 1, 0, "Copy / Paste / Undo", out _lblCopyPasteValue, out _lblCopyPasteSub, false);
        AddCard(tlpDetailCards, 2, 0, "Scroll", out _lblScrollValue, out _lblScrollSub, false);
        AddCard(tlpDetailCards, 0, 1, "Enter count", out _lblEnterValue, out _lblEnterSub, false);
        AddCard(tlpDetailCards, 1, 1, "Nejdelší streak dnes", out _lblStreakValue, out _lblStreakSub, false);
        AddCard(tlpDetailCards, 2, 1, "Aktivní čas dnes", out _lblActiveTimeValue, out _lblActiveTimeSub, false);
    }

    private void AddCard(TableLayoutPanel host, int column, int row, string title, out Label valueLabel, out Label subLabel, bool large)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(6)
        };
        card.Paint += (_, args) => Utils.DrawRoundedCard(args.Graphics, card.ClientRectangle, Utils.CardColor, Utils.BorderColor);

        var titleLabel = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 30,
            ForeColor = Utils.MutedTextColor,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(14, 14, 14, 0)
        };

        valueLabel = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Utils.TextColor,
            Font = new Font("Segoe UI", large ? 24f : 16f, FontStyle.Bold, GraphicsUnit.Point),
            Padding = new Padding(14, 6, 14, 0),
            TextAlign = ContentAlignment.MiddleLeft
        };

        subLabel = new Label
        {
            Dock = DockStyle.Bottom,
            Height = large ? 34 : 42,
            ForeColor = Utils.MutedTextColor,
            Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point),
            Padding = new Padding(14, 0, 14, 12),
            TextAlign = ContentAlignment.MiddleLeft
        };

        card.Controls.Add(valueLabel);
        card.Controls.Add(subLabel);
        card.Controls.Add(titleLabel);
        host.Controls.Add(card, column, row);
    }

    private void ConfigureHistoryGrid()
    {
        gridHistory.Columns.Clear();
        gridHistory.Columns.Add("Date", "Datum");
        gridHistory.Columns.Add("Keys", "Klávesy");
        gridHistory.Columns.Add("Clicks", "Kliky");
        gridHistory.Columns.Add("Wpm", "WPM");
        gridHistory.Columns.Add("Active", "Aktivní čas");
        gridHistory.Columns.Add("Distance", "Vzdálenost myši");

        gridHistory.BackgroundColor = Utils.CardColor;
        gridHistory.BorderStyle = BorderStyle.None;
        gridHistory.EnableHeadersVisualStyles = false;
        gridHistory.ColumnHeadersDefaultCellStyle.BackColor = Utils.AccentColor;
        gridHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        gridHistory.DefaultCellStyle.BackColor = Utils.CardColor;
        gridHistory.DefaultCellStyle.ForeColor = Utils.TextColor;
        gridHistory.DefaultCellStyle.SelectionBackColor = Utils.AccentColor;
        gridHistory.DefaultCellStyle.SelectionForeColor = Color.White;
        gridHistory.GridColor = Utils.BorderColor;
    }

    private void ConfigureSettingsSources()
    {
        cboExportInterval.DisplayMember = "Value";
        cboExportInterval.ValueMember = "Key";
        cboExportInterval.DataSource = _intervalLabels.ToList();

        cboExportRange.DisplayMember = "Value";
        cboExportRange.ValueMember = "Key";
        cboExportRange.DataSource = _rangeLabels.ToList();
    }

    private void HookEvents()
    {
        btnExportMd.Click += (_, _) => ManualExportRequested?.Invoke(this, EventArgs.Empty);
        btnExportNow.Click += (_, _) => ExportNowRequested?.Invoke(this, EventArgs.Empty);
        rdoHeatmapToday.CheckedChanged += (_, _) => RefreshUi();
        rdoHeatmapAllTime.CheckedChanged += (_, _) => RefreshUi();

        chkStartWithWindows.CheckedChanged += (_, _) =>
        {
            if (_updatingSettings)
            {
                return;
            }

            _statsEngine.SetAutostart(chkStartWithWindows.Checked);
        };

        chkAutoExport.CheckedChanged += (_, _) =>
        {
            if (_updatingSettings)
            {
                return;
            }

            _statsEngine.UpdateConfig(config => config.Export.AutoExportEnabled = chkAutoExport.Checked);
        };

        txtExportDirectory.TextChanged += (_, _) =>
        {
            if (_updatingSettings)
            {
                return;
            }

            _statsEngine.UpdateConfig(config => config.Export.ExportDirectory = txtExportDirectory.Text.Trim());
        };

        btnBrowseExportDirectory.Click += (_, _) =>
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Vyber cílový adresář pro automatický export"
            };

            if (Directory.Exists(txtExportDirectory.Text))
            {
                dialog.SelectedPath = txtExportDirectory.Text;
            }

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                txtExportDirectory.Text = dialog.SelectedPath;
            }
        };

        cboExportInterval.SelectedIndexChanged += (_, _) =>
        {
            if (_updatingSettings || cboExportInterval.SelectedItem is not KeyValuePair<ExportInterval, string> pair)
            {
                return;
            }

            _statsEngine.UpdateConfig(config => config.Export.Interval = pair.Key);
        };

        cboExportRange.SelectedIndexChanged += (_, _) =>
        {
            if (_updatingSettings || cboExportRange.SelectedItem is not KeyValuePair<ExportRange, string> pair)
            {
                return;
            }

            _statsEngine.UpdateConfig(config => config.Export.Range = pair.Key);
        };

        _statsEngine.StatsChanged += (_, _) => BeginRefreshUi();
        _statsEngine.ConfigChanged += (_, _) => BeginRefreshUi();
    }

    private void BeginRefreshUi()
    {
        if (IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke((MethodInvoker)RefreshUi);
            return;
        }

        RefreshUi();
    }

    private void RefreshUi()
    {
        if (IsDisposed)
        {
            return;
        }

        // Form si vždy bere čerstvý snapshot a celé zobrazení překreslí z jednoho konzistentního stavu.
        var data = _statsEngine.GetDataSnapshot();
        var config = _statsEngine.GetConfigSnapshot();
        var today = data.TryGetDay(DateTime.Today) ?? new DayStats();
        var allTime = Utils.AggregateDays(data.EnumerateDays().Select(pair => pair.Value));

        _lblTotalKeysValue.Text = Utils.FormatLong(today.TotalKeyPresses);
        _lblTotalKeysSub.Text = $"Celkem: {Utils.FormatLong(allTime.TotalKeyPresses)}";
        _lblClicksValue.Text = Utils.FormatLong(today.TotalClicks);
        _lblClicksSub.Text = $"Celkem: {Utils.FormatLong(allTime.TotalClicks)}";
        _lblWpmValue.Text = today.AverageWPM.ToString("0", Utils.CzechCulture);
        _lblWpmSub.Text = $"Sessions: {today.WPMSessionCount}";
        _lblDistanceValue.Text = Utils.FormatDistanceFromPixels(today.MouseDistancePixels);
        _lblDistanceSub.Text = $"Celkem: {Utils.FormatDistanceFromPixels(allTime.MouseDistancePixels)}";

        var backspaceRatio = today.TotalKeyPresses == 0 ? 0d : (double)today.BackspaceCount / today.TotalKeyPresses * 100d;
        _lblBackspaceValue.Text = $"{Utils.FormatLong(today.BackspaceCount)} ({Utils.FormatPercent(backspaceRatio)})";
        _lblBackspaceSub.Text = $"Indikátor: {Utils.GetBackspaceIndicatorText(backspaceRatio)}";
        _lblBackspaceSub.ForeColor = Utils.GetBackspaceIndicatorColor(backspaceRatio);

        _lblCopyPasteValue.Text = $"{Utils.FormatLong(today.CtrlCCount)} / {Utils.FormatLong(today.CtrlVCount)} / {Utils.FormatLong(today.CtrlZCount)}";
        _lblCopyPasteSub.Text = "Ctrl+C / Ctrl+V / Ctrl+Z";

        _lblScrollValue.Text = $"↑ {Utils.FormatLong(today.ScrollUpCount)} / ↓ {Utils.FormatLong(today.ScrollDownCount)}";
        _lblScrollSub.Text = "Scroll kolečko";

        _lblEnterValue.Text = Utils.FormatLong(today.EnterCount);
        _lblEnterSub.Text = "Stisknutí Enter dnes";

        _lblStreakValue.Text = Utils.FormatLong(today.LongestTypingStreak);
        _lblStreakSub.Text = "Kláves v nejdelší sérii";

        _lblActiveTimeValue.Text = Utils.FormatMinutes(today.ActiveMinutes);
        _lblActiveTimeSub.Text = $"Celkem: {Utils.FormatMinutes(allTime.ActiveMinutes)}";

        UpdateHourlyChart(today);
        UpdateHeatmap(today, allTime);
        UpdateHistory(data);
        UpdateSettings(config);
    }

    private void UpdateHourlyChart(DayStats today)
    {
        var peakHour = Utils.GetPeakHour(today.HourlyKeyPresses);
        chartHourly.DataPoints = Enumerable.Range(0, 24)
            .Select(hour => new ChartDataPoint
            {
                Label = hour.ToString("00"),
                Value = today.HourlyKeyPresses[hour],
                Tooltip = $"{Utils.FormatHourRange(hour)}: {Utils.FormatLong(today.HourlyKeyPresses[hour])} kláves",
                Highlight = hour == DateTime.Now.Hour,
                Peak = hour == peakHour && today.HourlyKeyPresses[hour] > 0
            })
            .ToList();
    }

    private void UpdateHeatmap(DayStats today, StatsAggregate allTime)
    {
        var counts = rdoHeatmapToday.Checked ? today.KeyCounts : allTime.KeyCounts;
        heatmapPanel.KeyCounts = new Dictionary<string, long>(counts, StringComparer.OrdinalIgnoreCase);

        var minValue = 0L;
        var maxValue = counts.Count == 0 ? 0 : counts.Values.Max();
        lblHeatmapLegend.Text = $"Legenda: min {Utils.FormatLong(minValue)} | max {Utils.FormatLong(maxValue)}";
    }

    private void UpdateHistory(StatsData data)
    {
        var days = data.EnumerateDays().ToDictionary(pair => pair.Key.Date, pair => pair.Value);

        var keysChartPoints = new List<ChartDataPoint>();
        var clickChartPoints = new List<ChartDataPoint>();
        for (var offset = 13; offset >= 0; offset--)
        {
            var date = DateTime.Today.AddDays(-offset);
            days.TryGetValue(date.Date, out var day);
            day ??= new DayStats();

            keysChartPoints.Add(new ChartDataPoint
            {
                Label = date.ToString("dd.MM"),
                Value = day.TotalKeyPresses,
                Tooltip = $"{Utils.FormatDate(date)}: {Utils.FormatLong(day.TotalKeyPresses)} kláves",
                Highlight = date.Date == DateTime.Today,
                Peak = false
            });

            clickChartPoints.Add(new ChartDataPoint
            {
                Label = date.ToString("dd.MM"),
                Value = day.TotalClicks,
                Tooltip = $"{Utils.FormatDate(date)}: {Utils.FormatLong(day.TotalClicks)} kliků",
                Highlight = date.Date == DateTime.Today,
                Peak = false
            });
        }

        var peakKeyValue = keysChartPoints.Max(point => point.Value);
        chartDailyKeys.DataPoints = keysChartPoints
            .Select(point => point with { Peak = point.Value == peakKeyValue && point.Value > 0 })
            .ToList();

        var peakClickValue = clickChartPoints.Max(point => point.Value);
        chartDailyClicks.DataPoints = clickChartPoints
            .Select(point => point with { Peak = point.Value == peakClickValue && point.Value > 0 })
            .ToList();

        gridHistory.Rows.Clear();
        foreach (var pair in days.OrderByDescending(pair => pair.Key).Take(30))
        {
            gridHistory.Rows.Add(
                Utils.FormatDate(pair.Key),
                Utils.FormatLong(pair.Value.TotalKeyPresses),
                Utils.FormatLong(pair.Value.TotalClicks),
                pair.Value.AverageWPM.ToString("0", Utils.CzechCulture),
                Utils.FormatMinutes(pair.Value.ActiveMinutes),
                Utils.FormatDistanceFromPixels(pair.Value.MouseDistancePixels));
        }
    }

    private void UpdateSettings(AppConfig config)
    {
        _updatingSettings = true;
        try
        {
            if (chkStartWithWindows.Checked != config.StartWithWindows)
            {
                chkStartWithWindows.Checked = config.StartWithWindows;
            }

            if (chkAutoExport.Checked != config.Export.AutoExportEnabled)
            {
                chkAutoExport.Checked = config.Export.AutoExportEnabled;
            }

            if (!string.Equals(txtExportDirectory.Text, config.Export.ExportDirectory, StringComparison.Ordinal))
            {
                txtExportDirectory.Text = config.Export.ExportDirectory;
            }

            SelectComboValue(cboExportInterval, config.Export.Interval);
            SelectComboValue(cboExportRange, config.Export.Range);
            lblLastExportValue.Text = config.Export.LastExportTime == default
                ? "Ještě nikdy"
                : Utils.FormatDateTime(config.Export.LastExportTime);
        }
        finally
        {
            _updatingSettings = false;
        }
    }

    private static void SelectComboValue<TEnum>(ComboBox comboBox, TEnum value) where TEnum : struct, Enum
    {
        for (var index = 0; index < comboBox.Items.Count; index++)
        {
            if (comboBox.Items[index] is KeyValuePair<TEnum, string> pair && EqualityComparer<TEnum>.Default.Equals(pair.Key, value))
            {
                if (comboBox.SelectedIndex != index)
                {
                    comboBox.SelectedIndex = index;
                }

                return;
            }
        }
    }
}
