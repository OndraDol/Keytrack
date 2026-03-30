namespace KeyStatsTracker;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private Button btnExportMd = null!;
    private TabControl tabMain = null!;
    private TabPage tabOverview = null!;
    private TabPage tabHeatmap = null!;
    private TabPage tabHistory = null!;
    private TabPage tabSettings = null!;
    private TableLayoutPanel tlpOverview = null!;
    private TableLayoutPanel tlpTopCards = null!;
    private TableLayoutPanel tlpDetailCards = null!;
    private ChartPanel chartHourly = null!;
    private Panel pnlHeatmapTop = null!;
    private RadioButton rdoHeatmapToday = null!;
    private RadioButton rdoHeatmapAllTime = null!;
    private Label lblHeatmapLegend = null!;
    private HeatmapPanel heatmapPanel = null!;
    private TableLayoutPanel tlpHistory = null!;
    private ChartPanel chartDailyKeys = null!;
    private ChartPanel chartDailyClicks = null!;
    private DataGridView gridHistory = null!;
    private CheckBox chkStartWithWindows = null!;
    private GroupBox grpAutoExport = null!;
    private CheckBox chkAutoExport = null!;
    private TextBox txtExportDirectory = null!;
    private Button btnBrowseExportDirectory = null!;
    private ComboBox cboExportInterval = null!;
    private ComboBox cboExportRange = null!;
    private Label lblLastExportCaption = null!;
    private Label lblLastExportValue = null!;
    private Button btnExportNow = null!;
    private Label lblExportDirectoryCaption = null!;
    private Label lblExportIntervalCaption = null!;
    private Label lblExportRangeCaption = null!;
    private TableLayoutPanel tlpSettings = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        btnExportMd = new Button();
        tabMain = new TabControl();
        tabOverview = new TabPage();
        tabHeatmap = new TabPage();
        tabHistory = new TabPage();
        tabSettings = new TabPage();
        tlpOverview = new TableLayoutPanel();
        tlpTopCards = new TableLayoutPanel();
        tlpDetailCards = new TableLayoutPanel();
        chartHourly = new ChartPanel();
        pnlHeatmapTop = new Panel();
        rdoHeatmapToday = new RadioButton();
        rdoHeatmapAllTime = new RadioButton();
        lblHeatmapLegend = new Label();
        heatmapPanel = new HeatmapPanel();
        tlpHistory = new TableLayoutPanel();
        chartDailyKeys = new ChartPanel();
        chartDailyClicks = new ChartPanel();
        gridHistory = new DataGridView();
        chkStartWithWindows = new CheckBox();
        grpAutoExport = new GroupBox();
        chkAutoExport = new CheckBox();
        txtExportDirectory = new TextBox();
        btnBrowseExportDirectory = new Button();
        cboExportInterval = new ComboBox();
        cboExportRange = new ComboBox();
        lblLastExportCaption = new Label();
        lblLastExportValue = new Label();
        btnExportNow = new Button();
        lblExportDirectoryCaption = new Label();
        lblExportIntervalCaption = new Label();
        lblExportRangeCaption = new Label();
        tlpSettings = new TableLayoutPanel();
        tabMain.SuspendLayout();
        tabOverview.SuspendLayout();
        tabHeatmap.SuspendLayout();
        tabHistory.SuspendLayout();
        tabSettings.SuspendLayout();
        tlpOverview.SuspendLayout();
        pnlHeatmapTop.SuspendLayout();
        tlpHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridHistory).BeginInit();
        grpAutoExport.SuspendLayout();
        tlpSettings.SuspendLayout();
        SuspendLayout();
        //
        // btnExportMd
        //
        btnExportMd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExportMd.FlatStyle = FlatStyle.Flat;
        btnExportMd.Location = new Point(734, 14);
        btnExportMd.Name = "btnExportMd";
        btnExportMd.Size = new Size(138, 34);
        btnExportMd.TabIndex = 0;
        btnExportMd.Text = "📄 Export MD";
        btnExportMd.UseVisualStyleBackColor = true;
        //
        // tabMain
        //
        tabMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabMain.Controls.Add(tabOverview);
        tabMain.Controls.Add(tabHeatmap);
        tabMain.Controls.Add(tabHistory);
        tabMain.Controls.Add(tabSettings);
        tabMain.Location = new Point(14, 60);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(858, 576);
        tabMain.TabIndex = 1;
        //
        // tabOverview
        //
        tabOverview.Controls.Add(tlpOverview);
        tabOverview.Location = new Point(4, 29);
        tabOverview.Name = "tabOverview";
        tabOverview.Padding = new Padding(8);
        tabOverview.Size = new Size(850, 543);
        tabOverview.TabIndex = 0;
        tabOverview.Text = "Přehled";
        tabOverview.UseVisualStyleBackColor = true;
        //
        // tlpOverview
        //
        tlpOverview.ColumnCount = 1;
        tlpOverview.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpOverview.Controls.Add(tlpTopCards, 0, 0);
        tlpOverview.Controls.Add(tlpDetailCards, 0, 1);
        tlpOverview.Controls.Add(chartHourly, 0, 2);
        tlpOverview.Dock = DockStyle.Fill;
        tlpOverview.Location = new Point(8, 8);
        tlpOverview.Name = "tlpOverview";
        tlpOverview.RowCount = 3;
        tlpOverview.RowStyles.Add(new RowStyle(SizeType.Percent, 31F));
        tlpOverview.RowStyles.Add(new RowStyle(SizeType.Percent, 31F));
        tlpOverview.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
        tlpOverview.Size = new Size(834, 527);
        tlpOverview.TabIndex = 0;
        //
        // tlpTopCards
        //
        tlpTopCards.ColumnCount = 4;
        tlpTopCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpTopCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpTopCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpTopCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpTopCards.Dock = DockStyle.Fill;
        tlpTopCards.Location = new Point(0, 0);
        tlpTopCards.Margin = new Padding(0, 0, 0, 10);
        tlpTopCards.Name = "tlpTopCards";
        tlpTopCards.RowCount = 1;
        tlpTopCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpTopCards.Size = new Size(834, 163);
        tlpTopCards.TabIndex = 0;
        //
        // tlpDetailCards
        //
        tlpDetailCards.ColumnCount = 3;
        tlpDetailCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        tlpDetailCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        tlpDetailCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        tlpDetailCards.Dock = DockStyle.Fill;
        tlpDetailCards.Location = new Point(0, 173);
        tlpDetailCards.Margin = new Padding(0, 0, 0, 10);
        tlpDetailCards.Name = "tlpDetailCards";
        tlpDetailCards.RowCount = 2;
        tlpDetailCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpDetailCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpDetailCards.Size = new Size(834, 163);
        tlpDetailCards.TabIndex = 1;
        //
        // chartHourly
        //
        chartHourly.ChartTitle = "Nejaktivnější hodina dne";
        chartHourly.DisplayMode = ChartDisplayMode.HorizontalBars;
        chartHourly.Dock = DockStyle.Fill;
        chartHourly.Location = new Point(0, 346);
        chartHourly.Margin = new Padding(0);
        chartHourly.Name = "chartHourly";
        chartHourly.Size = new Size(834, 181);
        chartHourly.TabIndex = 2;
        //
        // tabHeatmap
        //
        tabHeatmap.Controls.Add(heatmapPanel);
        tabHeatmap.Controls.Add(pnlHeatmapTop);
        tabHeatmap.Location = new Point(4, 29);
        tabHeatmap.Name = "tabHeatmap";
        tabHeatmap.Padding = new Padding(8);
        tabHeatmap.Size = new Size(850, 543);
        tabHeatmap.TabIndex = 1;
        tabHeatmap.Text = "Heatmapa";
        tabHeatmap.UseVisualStyleBackColor = true;
        //
        // pnlHeatmapTop
        //
        pnlHeatmapTop.Controls.Add(lblHeatmapLegend);
        pnlHeatmapTop.Controls.Add(rdoHeatmapAllTime);
        pnlHeatmapTop.Controls.Add(rdoHeatmapToday);
        pnlHeatmapTop.Dock = DockStyle.Top;
        pnlHeatmapTop.Location = new Point(8, 8);
        pnlHeatmapTop.Name = "pnlHeatmapTop";
        pnlHeatmapTop.Size = new Size(834, 44);
        pnlHeatmapTop.TabIndex = 0;
        //
        // rdoHeatmapToday
        //
        rdoHeatmapToday.AutoSize = true;
        rdoHeatmapToday.Checked = true;
        rdoHeatmapToday.Location = new Point(8, 10);
        rdoHeatmapToday.Name = "rdoHeatmapToday";
        rdoHeatmapToday.Size = new Size(65, 24);
        rdoHeatmapToday.TabIndex = 0;
        rdoHeatmapToday.TabStop = true;
        rdoHeatmapToday.Text = "Dnes";
        rdoHeatmapToday.UseVisualStyleBackColor = true;
        //
        // rdoHeatmapAllTime
        //
        rdoHeatmapAllTime.AutoSize = true;
        rdoHeatmapAllTime.Location = new Point(88, 10);
        rdoHeatmapAllTime.Name = "rdoHeatmapAllTime";
        rdoHeatmapAllTime.Size = new Size(74, 24);
        rdoHeatmapAllTime.TabIndex = 1;
        rdoHeatmapAllTime.Text = "Celkem";
        rdoHeatmapAllTime.UseVisualStyleBackColor = true;
        //
        // lblHeatmapLegend
        //
        lblHeatmapLegend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblHeatmapLegend.Location = new Point(511, 10);
        lblHeatmapLegend.Name = "lblHeatmapLegend";
        lblHeatmapLegend.Size = new Size(315, 24);
        lblHeatmapLegend.TabIndex = 2;
        lblHeatmapLegend.Text = "Legenda:";
        lblHeatmapLegend.TextAlign = ContentAlignment.MiddleRight;
        //
        // heatmapPanel
        //
        heatmapPanel.Dock = DockStyle.Fill;
        heatmapPanel.Location = new Point(8, 52);
        heatmapPanel.Name = "heatmapPanel";
        heatmapPanel.Size = new Size(834, 483);
        heatmapPanel.TabIndex = 1;
        //
        // tabHistory
        //
        tabHistory.Controls.Add(tlpHistory);
        tabHistory.Location = new Point(4, 29);
        tabHistory.Name = "tabHistory";
        tabHistory.Padding = new Padding(8);
        tabHistory.Size = new Size(850, 543);
        tabHistory.TabIndex = 2;
        tabHistory.Text = "Historie";
        tabHistory.UseVisualStyleBackColor = true;
        //
        // tlpHistory
        //
        tlpHistory.ColumnCount = 1;
        tlpHistory.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpHistory.Controls.Add(chartDailyKeys, 0, 0);
        tlpHistory.Controls.Add(chartDailyClicks, 0, 1);
        tlpHistory.Controls.Add(gridHistory, 0, 2);
        tlpHistory.Dock = DockStyle.Fill;
        tlpHistory.Location = new Point(8, 8);
        tlpHistory.Name = "tlpHistory";
        tlpHistory.RowCount = 3;
        tlpHistory.RowStyles.Add(new RowStyle(SizeType.Percent, 31F));
        tlpHistory.RowStyles.Add(new RowStyle(SizeType.Percent, 31F));
        tlpHistory.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
        tlpHistory.Size = new Size(834, 527);
        tlpHistory.TabIndex = 0;
        //
        // chartDailyKeys
        //
        chartDailyKeys.ChartTitle = "Klávesy za posledních 14 dní";
        chartDailyKeys.DisplayMode = ChartDisplayMode.VerticalBars;
        chartDailyKeys.Dock = DockStyle.Fill;
        chartDailyKeys.Location = new Point(0, 0);
        chartDailyKeys.Margin = new Padding(0, 0, 0, 10);
        chartDailyKeys.Name = "chartDailyKeys";
        chartDailyKeys.Size = new Size(834, 163);
        chartDailyKeys.TabIndex = 0;
        //
        // chartDailyClicks
        //
        chartDailyClicks.ChartTitle = "Kliky za posledních 14 dní";
        chartDailyClicks.DisplayMode = ChartDisplayMode.VerticalBars;
        chartDailyClicks.Dock = DockStyle.Fill;
        chartDailyClicks.Location = new Point(0, 173);
        chartDailyClicks.Margin = new Padding(0, 0, 0, 10);
        chartDailyClicks.Name = "chartDailyClicks";
        chartDailyClicks.Size = new Size(834, 163);
        chartDailyClicks.TabIndex = 1;
        //
        // gridHistory
        //
        gridHistory.AllowUserToAddRows = false;
        gridHistory.AllowUserToDeleteRows = false;
        gridHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridHistory.Dock = DockStyle.Fill;
        gridHistory.Location = new Point(0, 346);
        gridHistory.Margin = new Padding(0);
        gridHistory.Name = "gridHistory";
        gridHistory.ReadOnly = true;
        gridHistory.RowHeadersVisible = false;
        gridHistory.Size = new Size(834, 181);
        gridHistory.TabIndex = 2;
        //
        // tabSettings
        //
        tabSettings.Controls.Add(tlpSettings);
        tabSettings.Location = new Point(4, 29);
        tabSettings.Name = "tabSettings";
        tabSettings.Padding = new Padding(8);
        tabSettings.Size = new Size(850, 543);
        tabSettings.TabIndex = 3;
        tabSettings.Text = "Nastavení";
        tabSettings.UseVisualStyleBackColor = true;
        //
        // tlpSettings
        //
        tlpSettings.ColumnCount = 1;
        tlpSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSettings.Controls.Add(chkStartWithWindows, 0, 0);
        tlpSettings.Controls.Add(grpAutoExport, 0, 1);
        tlpSettings.Dock = DockStyle.Fill;
        tlpSettings.Location = new Point(8, 8);
        tlpSettings.Name = "tlpSettings";
        tlpSettings.RowCount = 2;
        tlpSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tlpSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSettings.Size = new Size(834, 527);
        tlpSettings.TabIndex = 0;
        //
        // chkStartWithWindows
        //
        chkStartWithWindows.AutoSize = true;
        chkStartWithWindows.Location = new Point(12, 12);
        chkStartWithWindows.Margin = new Padding(12, 12, 3, 3);
        chkStartWithWindows.Name = "chkStartWithWindows";
        chkStartWithWindows.Size = new Size(177, 24);
        chkStartWithWindows.TabIndex = 0;
        chkStartWithWindows.Text = "Spustit aplikaci s Windows";
        chkStartWithWindows.UseVisualStyleBackColor = true;
        //
        // grpAutoExport
        //
        grpAutoExport.Controls.Add(btnExportNow);
        grpAutoExport.Controls.Add(lblLastExportValue);
        grpAutoExport.Controls.Add(lblLastExportCaption);
        grpAutoExport.Controls.Add(cboExportRange);
        grpAutoExport.Controls.Add(lblExportRangeCaption);
        grpAutoExport.Controls.Add(cboExportInterval);
        grpAutoExport.Controls.Add(lblExportIntervalCaption);
        grpAutoExport.Controls.Add(btnBrowseExportDirectory);
        grpAutoExport.Controls.Add(txtExportDirectory);
        grpAutoExport.Controls.Add(lblExportDirectoryCaption);
        grpAutoExport.Controls.Add(chkAutoExport);
        grpAutoExport.Dock = DockStyle.Top;
        grpAutoExport.Location = new Point(12, 64);
        grpAutoExport.Margin = new Padding(12);
        grpAutoExport.Name = "grpAutoExport";
        grpAutoExport.Size = new Size(810, 262);
        grpAutoExport.TabIndex = 1;
        grpAutoExport.TabStop = false;
        grpAutoExport.Text = "Automatický export";
        //
        // chkAutoExport
        //
        chkAutoExport.AutoSize = true;
        chkAutoExport.Location = new Point(22, 34);
        chkAutoExport.Name = "chkAutoExport";
        chkAutoExport.Size = new Size(193, 24);
        chkAutoExport.TabIndex = 0;
        chkAutoExport.Text = "Zapnout automatický export";
        chkAutoExport.UseVisualStyleBackColor = true;
        //
        // lblExportDirectoryCaption
        //
        lblExportDirectoryCaption.AutoSize = true;
        lblExportDirectoryCaption.Location = new Point(22, 78);
        lblExportDirectoryCaption.Name = "lblExportDirectoryCaption";
        lblExportDirectoryCaption.Size = new Size(108, 20);
        lblExportDirectoryCaption.TabIndex = 1;
        lblExportDirectoryCaption.Text = "Cílový adresář";
        //
        // txtExportDirectory
        //
        txtExportDirectory.Location = new Point(22, 104);
        txtExportDirectory.Name = "txtExportDirectory";
        txtExportDirectory.Size = new Size(614, 27);
        txtExportDirectory.TabIndex = 2;
        //
        // btnBrowseExportDirectory
        //
        btnBrowseExportDirectory.FlatStyle = FlatStyle.Flat;
        btnBrowseExportDirectory.Location = new Point(652, 101);
        btnBrowseExportDirectory.Name = "btnBrowseExportDirectory";
        btnBrowseExportDirectory.Size = new Size(136, 32);
        btnBrowseExportDirectory.TabIndex = 3;
        btnBrowseExportDirectory.Text = "Procházet...";
        btnBrowseExportDirectory.UseVisualStyleBackColor = true;
        //
        // lblExportIntervalCaption
        //
        lblExportIntervalCaption.AutoSize = true;
        lblExportIntervalCaption.Location = new Point(22, 152);
        lblExportIntervalCaption.Name = "lblExportIntervalCaption";
        lblExportIntervalCaption.Size = new Size(59, 20);
        lblExportIntervalCaption.TabIndex = 4;
        lblExportIntervalCaption.Text = "Interval";
        //
        // cboExportInterval
        //
        cboExportInterval.DropDownStyle = ComboBoxStyle.DropDownList;
        cboExportInterval.FormattingEnabled = true;
        cboExportInterval.Location = new Point(22, 178);
        cboExportInterval.Name = "cboExportInterval";
        cboExportInterval.Size = new Size(240, 28);
        cboExportInterval.TabIndex = 5;
        //
        // lblExportRangeCaption
        //
        lblExportRangeCaption.AutoSize = true;
        lblExportRangeCaption.Location = new Point(304, 152);
        lblExportRangeCaption.Name = "lblExportRangeCaption";
        lblExportRangeCaption.Size = new Size(84, 20);
        lblExportRangeCaption.TabIndex = 6;
        lblExportRangeCaption.Text = "Rozsah dat";
        //
        // cboExportRange
        //
        cboExportRange.DropDownStyle = ComboBoxStyle.DropDownList;
        cboExportRange.FormattingEnabled = true;
        cboExportRange.Location = new Point(304, 178);
        cboExportRange.Name = "cboExportRange";
        cboExportRange.Size = new Size(240, 28);
        cboExportRange.TabIndex = 7;
        //
        // lblLastExportCaption
        //
        lblLastExportCaption.AutoSize = true;
        lblLastExportCaption.Location = new Point(22, 221);
        lblLastExportCaption.Name = "lblLastExportCaption";
        lblLastExportCaption.Size = new Size(110, 20);
        lblLastExportCaption.TabIndex = 8;
        lblLastExportCaption.Text = "Poslední export:";
        //
        // lblLastExportValue
        //
        lblLastExportValue.AutoSize = true;
        lblLastExportValue.Location = new Point(138, 221);
        lblLastExportValue.Name = "lblLastExportValue";
        lblLastExportValue.Size = new Size(82, 20);
        lblLastExportValue.TabIndex = 9;
        lblLastExportValue.Text = "Ještě nikdy";
        //
        // btnExportNow
        //
        btnExportNow.FlatStyle = FlatStyle.Flat;
        btnExportNow.Location = new Point(652, 174);
        btnExportNow.Name = "btnExportNow";
        btnExportNow.Size = new Size(136, 34);
        btnExportNow.TabIndex = 10;
        btnExportNow.Text = "Exportovat teď";
        btnExportNow.UseVisualStyleBackColor = true;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Utils.BackgroundColor;
        ClientSize = new Size(886, 650);
        Controls.Add(tabMain);
        Controls.Add(btnExportMd);
        MinimumSize = new Size(800, 600);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "KeyStats Tracker";
        tabMain.ResumeLayout(false);
        tabOverview.ResumeLayout(false);
        tabHeatmap.ResumeLayout(false);
        tabHistory.ResumeLayout(false);
        tabSettings.ResumeLayout(false);
        tlpOverview.ResumeLayout(false);
        pnlHeatmapTop.ResumeLayout(false);
        pnlHeatmapTop.PerformLayout();
        tlpHistory.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridHistory).EndInit();
        grpAutoExport.ResumeLayout(false);
        grpAutoExport.PerformLayout();
        tlpSettings.ResumeLayout(false);
        tlpSettings.PerformLayout();
        ResumeLayout(false);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }
}
