namespace StarshipETAs;

public partial class Form1 : Form
{
    private static readonly Color PageColor = Color.FromArgb(12, 19, 32);
    private static readonly Color CardColor = Color.FromArgb(22, 32, 49);
    private static readonly Color AccentColor = Color.FromArgb(111, 218, 198);
    private static readonly Color PrimaryTextColor = Color.FromArgb(239, 244, 250);
    private static readonly Color SecondaryTextColor = Color.FromArgb(163, 177, 195);
    private readonly List<Starship> _starships = LoadStarships();
    private readonly List<AstronomyTarget> _targets = LoadTargets();
    private DataGridView _starshipGrid = null!;
    private ListBox _targetList = null!;
    private TextBox _starshipDescription = null!;
    private ComboBox _travelModeSelector = null!;
    private TrackBar _speedSlider = null!;
    private Label _speedReadout = null!;
    private bool _updatingTravelControls;

    public Form1()
    {
        InitializeComponent();
        BuildPage();
    }

    private void BuildPage()
    {
        var page = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 3,
            Dock = DockStyle.Fill,
            BackColor = PageColor,
            Padding = new Padding(36, 30, 36, 30)
        };
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        var header = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 28)
        };
        header.Controls.Add(CreateLabel("FLIGHT OPERATIONS", 9, FontStyle.Bold, AccentColor, 0));
        header.Controls.Add(CreateLabel("Starship ETAs", 26, FontStyle.Bold, PrimaryTextColor, 6));
        header.Controls.Add(CreateLabel("A clear view of every arrival, all in one place.", 11, FontStyle.Regular, SecondaryTextColor, 8));

        var overview = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = CardColor,
            Padding = new Padding(24),
            Margin = new Padding(0)
        };
        overview.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(210, 72, 72));
            e.Graphics.DrawRectangle(pen, 0, 0, overview.Width - 1, overview.Height - 1);
        };
        overview.Controls.Add(CreateLabel("ARRIVAL OVERVIEW", 9, FontStyle.Bold, AccentColor, 22));

        var lists = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 3,
            Dock = DockStyle.Fill,
            Margin = new Padding(24, 58, 24, 84)
        };
        lists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        lists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        lists.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        lists.RowStyles.Add(new RowStyle(SizeType.Absolute, 380));
        lists.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        lists.Controls.Add(CreateLabel("STARSHIPS", 9, FontStyle.Bold, AccentColor, 0), 0, 0);
        lists.Controls.Add(CreateLabel("DESTINATIONS", 9, FontStyle.Bold, AccentColor, 0), 1, 0);

        _starshipGrid = CreateStarshipGrid();
        lists.Controls.Add(_starshipGrid, 0, 1);
        _starshipGrid.SelectionChanged += (_, _) => UpdateSelectedShipDescription();

        _starshipDescription = new TextBox
        {
            Dock = DockStyle.Fill,
            BackColor = CardColor,
            ForeColor = SecondaryTextColor,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10F),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            TabStop = false,
            Margin = new Padding(0, 14, 16, 0)
        };
        lists.Controls.Add(_starshipDescription, 0, 2);

        _targetList = CreateSelectionList();
        foreach (var target in _targets)
            _targetList.Items.Add(target);
        _targetList.SelectedIndexChanged += (_, _) => AssignSelectedDestination();

        var destinationControls = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        destinationControls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        destinationControls.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        destinationControls.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        destinationControls.Controls.Add(_targetList, 0, 0);
        destinationControls.Controls.Add(CreateTravelEditor(), 0, 1);
        lists.Controls.Add(destinationControls, 1, 1);
        lists.SetRowSpan(destinationControls, 2);
        overview.Controls.Add(lists);

        var randomizeButton = new Button
        {
            Text = "RANDOMIZE",
            AutoSize = true,
            Height = 40,
            BackColor = Color.FromArgb(36, 57, 72),
            ForeColor = PrimaryTextColor,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 12, 0, 0),
            Padding = new Padding(16, 6, 16, 6)
        };
        randomizeButton.FlatAppearance.BorderColor = Color.FromArgb(66, 94, 109);
        randomizeButton.Click += (_, _) => RandomizeDestinations();
        var buttonContainer = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 56,
            BackColor = Color.Transparent
        };
        buttonContainer.Controls.Add(randomizeButton);
        randomizeButton.Location = new Point(
            (buttonContainer.ClientSize.Width - randomizeButton.Width) / 2,
            8);
        buttonContainer.SizeChanged += (_, _) =>
            randomizeButton.Left = (buttonContainer.ClientSize.Width - randomizeButton.Width) / 2;
        overview.Controls.Add(buttonContainer);

        page.Controls.Add(header, 0, 0);
        page.Controls.Add(overview, 0, 1);
        page.Controls.Add(new StarshipIllustration
        {
            Dock = DockStyle.Fill,
            BackColor = PageColor,
            Margin = new Padding(0, 8, 0, 0)
        }, 0, 2);
        Controls.Add(page);
        UpdateShipRows();
        UpdateSelectedShipDescription();
    }

    private Control CreateTravelEditor()
    {
        var editor = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 4,
            Dock = DockStyle.Fill,
            BackColor = CardColor,
            Padding = new Padding(18, 18, 24, 6),
            Margin = new Padding(0, 12, 12, 0)
        };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

        editor.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            AutoSize = false,
            Text = "TRAVEL MODE",
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = AccentColor,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 9)
        }, 0, 0);

        _travelModeSelector = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = PageColor,
            ForeColor = PrimaryTextColor,
            Font = new Font("Segoe UI", 9F),
            Margin = new Padding(0, 3, 0, 12)
        };
        _travelModeSelector.Items.AddRange(new object[] { "Docked", "Sublight", "FTL" });
        _travelModeSelector.SelectedIndexChanged += (_, _) => ApplySelectedTravelMode();
        editor.Controls.Add(_travelModeSelector, 0, 1);

        _speedSlider = new TrackBar
        {
            Dock = DockStyle.Fill,
            BackColor = CardColor,
            Minimum = 0,
            Maximum = 80,
            TickFrequency = 10,
            TickStyle = TickStyle.BottomRight,
            SmallChange = 1,
            LargeChange = 10,
            Margin = new Padding(0)
        };
        _speedSlider.ValueChanged += (_, _) => ApplySelectedSpeed();
        editor.Controls.Add(_speedSlider, 0, 2);

        _speedReadout = new Label
        {
            Dock = DockStyle.Fill,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = SecondaryTextColor,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9F)
        };
        editor.Controls.Add(_speedReadout, 0, 3);
        return editor;
    }

    private ListBox CreateSelectionList()
    {
        return new ListBox
        {
            Dock = DockStyle.Fill,
            BackColor = CardColor,
            ForeColor = PrimaryTextColor,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10F),
            IntegralHeight = false,
            Margin = new Padding(0, 0, 12, 0)
        };
    }

    private DataGridView CreateStarshipGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackColor = CardColor,
            ForeColor = PrimaryTextColor,
            BackgroundColor = CardColor,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Color.FromArgb(44, 58, 77),
            ColumnHeadersVisible = true,
            ColumnHeadersHeight = 56,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeColumns = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 9F)
        };
        grid.Columns.Add("Name", "Starship");
        grid.Columns.Add("Destination", "Destination");
        grid.Columns.Add("Distance", "Distance");
        grid.Columns.Add("Speed", "Speed");
        grid.Columns.Add("ETA", "ETA");
        grid.Columns["Name"]!.Width = 190;
        grid.Columns["Destination"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        grid.Columns["Destination"]!.FillWeight = 60;
        grid.Columns["Distance"]!.Width = 144;
        grid.Columns["Speed"]!.Width = 168;
        grid.Columns["ETA"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        grid.Columns["ETA"]!.FillWeight = 36;
        grid.Columns["Name"]!.MinimumWidth = 170;
        grid.Columns["Destination"]!.MinimumWidth = 150;
        grid.Columns["Distance"]!.MinimumWidth = 144;
        grid.Columns["Speed"]!.MinimumWidth = 168;
        grid.Columns["ETA"]!.MinimumWidth = 130;

        grid.ColumnHeadersDefaultCellStyle.BackColor = CardColor;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = AccentColor;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 8, 12, 8);

        foreach (var starship in _starships)
        {
            starship.InitializeRandomTravel();
            starship.AssignRandomDestination(_targets);
            grid.Rows.Add(starship.Name, "", "", "", "");
        }

        grid.DefaultCellStyle.BackColor = CardColor;
        grid.DefaultCellStyle.ForeColor = PrimaryTextColor;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(42, 76, 82);
        grid.DefaultCellStyle.SelectionForeColor = PrimaryTextColor;
        grid.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
        grid.AdvancedCellBorderStyle.Left = DataGridViewAdvancedCellBorderStyle.None;
        grid.AdvancedCellBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
        grid.AdvancedCellBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
        grid.AdvancedCellBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;

        if (grid.Rows.Count > 0)
            grid.Rows[0].Selected = true;
        return grid;
    }

    private void UpdateShipRows()
    {
        for (var i = 0; i < _starships.Count && i < _starshipGrid.Rows.Count; i++)
        {
            var starship = _starships[i];
            var target = starship.Destination;
            var distanceLy = target is null ? 0 : GetDistanceInLightYears(target);
            var eta = CalculateEta(starship, distanceLy);
            _starshipGrid.Rows[i].Cells["Destination"].Value = target?.Name ?? "Unassigned";
            _starshipGrid.Rows[i].Cells["Distance"].Value =
                target is null ? "--" : FormatDistance(target);
            _starshipGrid.Rows[i].Cells["Speed"].Value = FormatSpeed(starship);
            _starshipGrid.Rows[i].Cells["ETA"].Value =
                starship.TravelMode == TravelMode.Docked
                    ? "Docked"
                    : starship.TravelSpeedFractionOfLight <= 0
                        ? "Stopped"
                    : target is null ? "--" : FormatDuration(eta);
        }
    }

    private void UpdateSelectedShipDescription()
    {
        if (_starshipGrid.SelectedRows.Count == 0)
            return;

        var index = _starshipGrid.SelectedRows[0].Index;
        if (index >= 0 && index < _starships.Count)
        {
            _starshipDescription.Text = _starships[index].Description;
            UpdateTravelControls(_starships[index]);
        }
    }

    private void UpdateTravelControls(Starship starship)
    {
        _updatingTravelControls = true;
        try
        {
            _travelModeSelector.SelectedIndex = (int)starship.TravelMode;
            switch (starship.TravelMode)
            {
                case TravelMode.Docked:
                    _speedSlider.Value = _speedSlider.Minimum;
                    _speedSlider.Maximum = 80;
                    _speedSlider.Minimum = 0;
                    _speedSlider.Value = 0;
                    _speedSlider.Enabled = false;
                    _speedReadout.Text = "Docked - 0% c";
                    break;
                case TravelMode.Sublight:
                    _speedSlider.Value = Math.Clamp(_speedSlider.Value, 0, 80);
                    _speedSlider.Maximum = 80;
                    _speedSlider.Minimum = 0;
                    _speedSlider.TickFrequency = 10;
                    _speedSlider.Enabled = true;
                    _speedSlider.Value = Math.Clamp(
                        (int)Math.Round(starship.TravelSpeedFractionOfLight * 100), 0, 80);
                    _speedReadout.Text = $"{_speedSlider.Value}% of light speed";
                    break;
                case TravelMode.FasterThanLight:
                    _speedSlider.Value = Math.Max(_speedSlider.Value, 1);
                    _speedSlider.Maximum = 6000;
                    _speedSlider.Minimum = 1;
                    _speedSlider.TickFrequency = 500;
                    _speedSlider.Enabled = true;
                    _speedSlider.Value = Math.Clamp(
                        (int)Math.Round(starship.TravelSpeedFractionOfLight), 1, 6000);
                    _speedReadout.Text = $"{_speedSlider.Value:N0} times light speed";
                    break;
            }
        }
        finally
        {
            _updatingTravelControls = false;
        }
    }

    private void ApplySelectedTravelMode()
    {
        if (_updatingTravelControls ||
            _starshipGrid.SelectedRows.Count == 0 ||
            _travelModeSelector.SelectedIndex < 0)
            return;

        var index = _starshipGrid.SelectedRows[0].Index;
        if (index < 0 || index >= _starships.Count)
            return;

        var starship = _starships[index];
        var mode = (TravelMode)_travelModeSelector.SelectedIndex;
        var speed = mode switch
        {
            TravelMode.Docked => 0,
            TravelMode.Sublight => starship.TravelMode == TravelMode.Sublight
                ? starship.TravelSpeedFractionOfLight
                : 0.4,
            TravelMode.FasterThanLight => starship.TravelMode == TravelMode.FasterThanLight
                ? starship.TravelSpeedFractionOfLight
                : 1,
            _ => 0
        };

        starship.SetTravelMode(mode, speed);
        UpdateTravelControls(starship);
        UpdateShipRows();
    }

    private void ApplySelectedSpeed()
    {
        if (_updatingTravelControls || _starshipGrid.SelectedRows.Count == 0)
            return;

        var index = _starshipGrid.SelectedRows[0].Index;
        if (index < 0 || index >= _starships.Count)
            return;

        var starship = _starships[index];
        var speed = starship.TravelMode switch
        {
            TravelMode.Sublight => _speedSlider.Value / 100.0,
            TravelMode.FasterThanLight => _speedSlider.Value,
            _ => 0
        };
        starship.SetTravelMode(starship.TravelMode, speed);
        _speedReadout.Text = starship.TravelMode switch
        {
            TravelMode.Sublight => $"{_speedSlider.Value}% of light speed",
            TravelMode.FasterThanLight => $"{_speedSlider.Value:N0} times light speed",
            _ => "Docked - 0% c"
        };
        UpdateShipRows();
    }

    private void AssignSelectedDestination()
    {
        if (_starshipGrid.SelectedRows.Count == 0 ||
            _targetList.SelectedItem is not AstronomyTarget target)
            return;

        var index = _starshipGrid.SelectedRows[0].Index;
        if (index < 0 || index >= _starships.Count)
            return;

        _starships[index].Destination = target;
        UpdateShipRows();
    }

    private void RandomizeDestinations()
    {
        foreach (var starship in _starships)
            starship.AssignRandomDestination(_targets);

        _targetList.ClearSelected();
        UpdateShipRows();
    }

    private static string FormatDistance(AstronomyTarget target)
    {
        if (target.DistanceFromEarth.Unit.Equals("AU", StringComparison.OrdinalIgnoreCase))
        {
            if (target.DistanceFromEarth.Value < 0.01)
                return $"{target.DistanceFromEarth.Value:N4} AU";
            return $"{target.DistanceFromEarth.Value:N2} AU";
        }
        if (target.DistanceFromEarth.Value >= 1_000_000)
            return $"{target.DistanceFromEarth.Value / 1_000_000:N2} million ly";
        if (target.DistanceFromEarth.Value >= 10_000)
            return $"{target.DistanceFromEarth.Value:N0} ly";
        if (target.DistanceFromEarth.Value >= 100)
            return $"{target.DistanceFromEarth.Value:N1} ly";
        return $"{target.DistanceFromEarth.Value:N3} ly";
    }

    private static string FormatSpeed(Starship starship)
    {
        return starship.TravelMode switch
        {
            TravelMode.Docked => "Docked",
            TravelMode.Sublight => $"{starship.TravelSpeedFractionOfLight * 100:N1}% PSL",
            TravelMode.FasterThanLight => $"{starship.TravelSpeedFractionOfLight:N0} c SOL",
            _ => "Unknown"
        };
    }

    private static double CalculateEta(Starship starship, double distanceLy)
    {
        if (starship.TravelMode == TravelMode.Docked || distanceLy <= 0)
            return 0;
        if (starship.TravelSpeedFractionOfLight <= 0)
            return double.PositiveInfinity;
        if (starship.TravelMode == TravelMode.FasterThanLight)
            return distanceLy / starship.TravelSpeedFractionOfLight;

        var maxBeta = starship.TravelSpeedFractionOfLight;
        return CalculateTravelYears(distanceLy, maxBeta, maxBeta);
    }

    private static double CalculateTravelYears(double distanceLy, double rampMaxBeta, double coastSpeedFraction)
    {
        rampMaxBeta = Math.Clamp(rampMaxBeta, 0.0000001, 0.8);
        var rampDistanceLy = 2 * AccelerationDistanceLy(rampMaxBeta);

        double peakBeta;
        if (rampDistanceLy <= distanceLy)
        {
            peakBeta = rampMaxBeta;
        }
        else
        {
            peakBeta = BisectPeakBeta(distanceLy);
        }

        var rampTimeYears = 2 * AccelerationTimeYears(peakBeta);
        var peakRampDistance = 2 * AccelerationDistanceLy(peakBeta);
        var coastDistanceLy = Math.Max(0, distanceLy - peakRampDistance);
        if (coastSpeedFraction <= 0)
            return rampTimeYears;

        var coastTimeYears = coastDistanceLy / coastSpeedFraction;
        return rampTimeYears + coastTimeYears;
    }

    private static double BisectPeakBeta(double distanceLy)
    {
        double low = 0.0000001;
        double high = 0.8;
        for (var i = 0; i < 80; i++)
        {
            var middle = (low + high) / 2;
            var symmetricRampDistance = 2 * AccelerationDistanceLy(middle);
            if (symmetricRampDistance < distanceLy)
                low = middle;
            else
                high = middle;
        }
        return (low + high) / 2;
    }

    private static double AccelerationDistanceLy(double beta)
    {
        const double cSquaredOverGInLightYears = 0.96874;
        var gamma = 1 / Math.Sqrt(1 - beta * beta);
        return cSquaredOverGInLightYears * (gamma - 1);
    }

    private static double AccelerationTimeYears(double beta)
    {
        const double cOverGYears = 0.96874;
        return cOverGYears * Math.Atanh(beta);
    }

    private static double GetDistanceInLightYears(AstronomyTarget target)
    {
        if (target.DistanceFromEarth.Unit.Equals("AU", StringComparison.OrdinalIgnoreCase))
            return target.DistanceFromEarth.Value / 63241.077;
        return target.DistanceFromEarth.Value;
    }

    private static string FormatDuration(double years)
    {
        if (years < 1)
            return $"{years * 365.25:N0} days";
        if (years < 100)
            return $"{years:N1} years";
        return $"{years:N0} years";
    }

    private static Label CreateLabel(string text, float size, FontStyle style, Color color, int top)
    {
        return new Label
        {
            AutoSize = true,
            Text = text,
            Font = new Font("Segoe UI", size, style),
            ForeColor = color,
            BackColor = Color.Transparent,
            Location = new Point(24, top)
        };
    }

    private static List<Starship> LoadStarships()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "starships.json");
        using var stream = File.OpenRead(path);
        var catalog = System.Text.Json.JsonSerializer.Deserialize<StarshipCatalog>(
            stream,
            new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        return catalog?.Starships ?? [];
    }

    private static List<AstronomyTarget> LoadTargets()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "astronomy-targets.json");
        using var stream = File.OpenRead(path);
        var catalog = System.Text.Json.JsonSerializer.Deserialize<AstronomyCatalog>(
            stream,
            new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        return catalog?.Objects ?? [];
    }

    private sealed class StarshipCatalog
    {
        public List<Starship>? Starships { get; set; }
    }

    private sealed class AstronomyCatalog
    {
        public List<AstronomyTarget>? Objects { get; set; }
    }

    private sealed class StarshipIllustration : Panel
    {
        private readonly System.Windows.Forms.Timer _animationTimer = new() { Interval = 50 };
        private float _shipX = 120;

        public StarshipIllustration()
        {
            DoubleBuffered = true;
            _animationTimer.Tick += (_, _) =>
            {
                _shipX += 32;
                if (_shipX > Width + 80)
                    _shipX = -80;
                Invalidate();
            };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            _animationTimer.Start();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            _animationTimer.Stop();
            base.OnHandleDestroyed(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _animationTimer.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var graphics = e.Graphics;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var centerY = Height / 2f;

            using (var starPen = new Pen(Color.FromArgb(52, 94, 116), 1))
            {
                for (var i = 0; i < 18; i++)
                {
                    var x = (i * 137 + 41) % Math.Max(Width, 1);
                    var y = 5 + (i * 19) % Math.Max(Height - 10, 1);
                    graphics.DrawLine(starPen, x, y, x + 3, y);
                }
            }

            using (var trailPen = new Pen(Color.FromArgb(55, 74, 151, 174), 1))
            using (var accentTrailPen = new Pen(Color.FromArgb(80, 111, 218, 198), 1))
            {
                for (var i = 0; i < 5; i++)
                {
                    var y = centerY - 13 + i * 6;
                    var length = 28 + i * 17;
                    graphics.DrawLine(i % 2 == 0 ? accentTrailPen : trailPen,
                        _shipX - 40 - length, y, _shipX - 40, y);
                }
            }

            var ship = new PointF[]
            {
                new(_shipX - 34, centerY - 5),
                new(_shipX + 16, centerY - 7),
                new(_shipX + 38, centerY),
                new(_shipX + 16, centerY + 7),
                new(_shipX - 34, centerY + 5)
            };
            using (var exhaustBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                new PointF(_shipX - 34, centerY),
                new PointF(_shipX - 78, centerY),
                Color.FromArgb(245, 177, 103),
                Color.FromArgb(70, 111, 218, 198)))
            using (var hullBrush = new SolidBrush(Color.FromArgb(190, 210, 221)))
            using (var hullPen = new Pen(Color.FromArgb(111, 218, 198), 1))
            using (var cockpitBrush = new SolidBrush(Color.FromArgb(80, 178, 210, 224)))
            {
                graphics.FillPolygon(exhaustBrush, new[]
                {
                    new PointF(_shipX - 34, centerY - 3),
                    new PointF(_shipX - 76, centerY),
                    new PointF(_shipX - 34, centerY + 3)
                });
                graphics.FillPolygon(hullBrush, ship);
                graphics.DrawPolygon(hullPen, ship);
                graphics.FillPolygon(hullBrush, new[]
                {
                    new PointF(_shipX - 6, centerY - 6),
                    new PointF(_shipX + 7, centerY - 14),
                    new PointF(_shipX + 21, centerY - 6)
                });
                graphics.FillPolygon(cockpitBrush, new[]
                {
                    new PointF(_shipX + 2, centerY - 7),
                    new PointF(_shipX + 9, centerY - 12),
                    new PointF(_shipX + 17, centerY - 6)
                });
                graphics.DrawLine(hullPen, _shipX - 16, centerY - 5, _shipX - 25, centerY - 12);
                graphics.DrawLine(hullPen, _shipX - 16, centerY + 5, _shipX - 25, centerY + 12);
            }
        }
    }
}

public sealed class Starship
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Class { get; set; } = "";
    public double CruiseSpeedFractionOfLight { get; set; }
    public string Description { get; set; } = "";
    public TravelMode TravelMode { get; private set; }
    public double TravelSpeedFractionOfLight { get; private set; }
    public AstronomyTarget? Destination { get; set; }

    public void InitializeRandomTravel()
    {
        var mode = Random.Shared.Next(3);
        switch (mode)
        {
            case 0:
                TravelMode = TravelMode.Docked;
                TravelSpeedFractionOfLight = 0;
                break;
            case 1:
                TravelMode = TravelMode.Sublight;
                TravelSpeedFractionOfLight = Random.Shared.NextDouble() * 0.8;
                break;
            default:
                TravelMode = TravelMode.FasterThanLight;
                TravelSpeedFractionOfLight = 1 + Random.Shared.NextDouble() * 5999;
                break;
        }
    }

    public void AssignRandomDestination(IReadOnlyList<AstronomyTarget> targets)
    {
        Destination = targets.Count == 0 ? null : targets[Random.Shared.Next(targets.Count)];
    }

    public void SetTravelMode(TravelMode mode, double speedFractionOfLight)
    {
        TravelMode = mode;
        TravelSpeedFractionOfLight = mode switch
        {
            TravelMode.Docked => 0,
            TravelMode.Sublight => Math.Clamp(speedFractionOfLight, 0, 0.8),
            TravelMode.FasterThanLight => Math.Clamp(speedFractionOfLight, 1, 6000),
            _ => throw new ArgumentOutOfRangeException(nameof(mode))
        };
    }

    public override string ToString()
    {
        return $"{Name} - {Class}";
    }
}

public enum TravelMode
{
    Docked,
    Sublight,
    FasterThanLight
}

public sealed class AstronomyTarget
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public TargetDistance DistanceFromEarth { get; set; } = new();
    public string Description { get; set; } = "";

    public override string ToString()
    {
        return $"{Name} ({Type})";
    }
}

public sealed class TargetDistance
{
    public double Value { get; set; }
    public string Unit { get; set; } = "";
}
