using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using Guna.UI2.WinForms;
using MongoDB.Driver;
using MySqlConnector;
using TourDestination_VisitorFeed_App.Config;
using TourDestination_VisitorFeed_App.Data;
using TourDestination_VisitorFeed_App.Data.Mongo;
using TourDestination_VisitorFeed_App.Data.MySql;
using TourDestination_VisitorFeed_App.Models;
using TourDestination_VisitorFeed_App.Services;

namespace TourDestination_VisitorFeed_App.Forms
{
    public sealed class MainForm : Form
    {
        private static readonly string[] Categories =
        {
            "Beach & Island",
            "Mountain & Highland",
            "Waterfall & River",
            "Eco-Park & Cave",
            "Heritage & Historical",
            "Museum & Art Gallery",
            "Religious & Pilgrimage",
            "Resort & Staycation",
            "Theme Park & Recreation",
            "Adventure & Sports",
            "Food & Night Market",
            "Urban Landmark & Mall",
            "Park",
            "City"
        };

        private static readonly string[] VisitTypes =
        {
            "Solo", "Family", "Couple", "Friends", "Group", "Backpacker", "Budget Trip"
        };

        private static readonly string[] AllowedImageExtensions =
        {
            ".jpg", ".jpeg", ".png", ".bmp", ".webp"
        };

        private readonly User _currentUser;
        private readonly DestinationRepository _destinationRepo = new();
        private readonly MongoFeedbackRepository _feedbackRepo = new();
        private readonly ErrorProvider _errorProvider = new();
        private readonly System.Windows.Forms.Timer _searchDebounceTimer = new() { Interval = 250 };

        private List<DestinationDisplayItem> _allDestinations = new();
        private List<DestinationDisplayItem> _filteredDestinations = new();
        private int _currentPage = 1;
        private int _pageSize = 10;
        private string _sortColumnName = string.Empty;
        private bool _sortAscending = true;
        private List<VisitorFeedback> _currentDestinationFeedback = new();
        private DashboardMetrics _currentMetrics = new();
        private int? _editingDestinationId;
        private string? _editingFeedbackId;
        private string? _selectedImagePath;
        private string? _selectedFeedbackImagePath;
        private int _selectedRating = 5;
        private bool _isLoading;
        private bool _hasUnsavedDestChanges;
        private bool _suppressDirtyTracking;
        private Image? _noPhotosThumb;

        public bool SignOutRequested { get; private set; }


        private Label _lblUserBadge = null!;
        private Guna2Button _btnSignOut = null!;
        private Label _lblStatusBanner = null!;


        private Label _lblKpiDestinations = null!;
        private Label _lblKpiFeedback = null!;
        private Label _lblKpiAvgRating = null!;
        private Label _lblKpiTopRated = null!;
        private Label _lblKpiTopSub = null!;


        private Guna2TextBox _txtSearch = null!;
        private Guna2ComboBox _cmbCategoryFilter = null!;
        private Guna2ComboBox _cmbMinRatingFilter = null!;
        private Guna2ComboBox _cmbBudgetFilter = null!;
        private Guna2Button _btnResetFilters = null!;
        private Guna2Button _btnExportCsv = null!;
        private Guna2Button _btnExportPdf = null!;
        private Guna2Button _btnRefresh = null!;


        private Guna2DataGridView _dgvDestinations = null!;
        private Label _lblNoSearchFound = null!;
        private Panel _paginationBar = null!;
        private Guna2Button _btnPrevPage = null!;
        private Guna2Button _btnNextPage = null!;
        private Label _lblPageInfo = null!;
        private Guna2ComboBox _cmbPageSize = null!;


        private Guna2TabControl _rightTabs = null!;

        
        private Guna2PictureBox _picDestination = null!;
        private Guna2Button _btnBrowsePhoto = null!;
        private Guna2Button _btnClearPhoto = null!;
        private Guna2Button _btnOpenMaps = null!;
        private Guna2Button _btnCopyMapsLink = null!;
        private Guna2Button _btnWriteReview = null!;
        private Label _lblDetailRatingBadge = null!;

     
        private Panel _adminDetailHost = null!;
        private Guna2TextBox _txtDestName = null!;
        private Guna2ComboBox _cmbDestCategory = null!;
        private Guna2TextBox _txtDestLocation = null!;
        private Guna2NumericUpDown _numEntryFee = null!;
        private Guna2DateTimePicker _dtpOpenTime = null!;
        private Guna2DateTimePicker _dtpCloseTime = null!;
        private readonly Guna2Button[] _dayToggleButtons = new Guna2Button[7];
        private Panel _operatingDaysPanel = null!;
        private Guna2TextBox _txtDescription = null!;
        private Guna2Button _btnNewDest = null!;
        private Guna2Button _btnSaveDest = null!;
        private Guna2Button _btnDeleteDest = null!;


        private Guna2ShadowPanel _visitorDetailCard = null!;
        private Label _lblViewName = null!;
        private Label _lblViewCategory = null!;
        private Label _lblViewStatusPill = null!;
        private Label _lblViewLocation = null!;
        private Label _lblViewFee = null!;
        private Label _lblViewHours = null!;
        private readonly Label[] _viewDayPills = new Label[7];
        private Label _lblViewDescription = null!;

   
        private Label _lblFeedbackDestHeader = null!;
        private Label _lblRatingBreakdown = null!;
        private Guna2ComboBox _cmbFeedbackRatingFilter = null!;
        private Guna2ComboBox _cmbFeedbackSort = null!;
        private Guna2DataGridView _dgvFeedback = null!;
        private Guna2Panel _feedbackDetailCard = null!;
        private Label _lblPreviewComment = null!;
        private Label _lblPreviewReplyBadge = null!;
        private Label _lblPreviewReply = null!;
        private Guna2PictureBox _picPreviewPhoto = null!;
        private string? _previewPhotoPath;
        private string? _previewPhotoVisitor;
        private Guna2Button _btnEditFeedback = null!;
        private Guna2Button _btnDeleteFeedback = null!;
        private Guna2Button _btnFlagFeedback = null!;
        private Guna2Button _btnHideFeedback = null!;
        private Guna2Button _btnReplyFeedback = null!;
        private readonly List<Guna2Button> _feedbackTagButtons = new();
        private Guna2TextBox _txtVisitorName = null!;
        private Guna2CheckBox _chkAnonymous = null!;
        private readonly Label[] _starButtons = new Label[5];
        private Label _lblRatingStarsPreview = null!;
        private Guna2DateTimePicker _dtpVisitDate = null!;
        private Guna2ComboBox _cmbVisitType = null!;
        private Guna2TextBox _txtFeedbackTags = null!;
        private Guna2TextBox _txtFeedbackComment = null!;
        private Guna2PictureBox _picFeedbackThumb = null!;
        private Guna2Button _btnAttachFeedbackPhoto = null!;
        private Guna2Button _btnClearFeedbackPhoto = null!;
        private Guna2Button _btnSubmitFeedback = null!;
        private Guna2Button _btnCancelFeedbackEdit = null!;

        public MainForm(User currentUser)
        {
            _currentUser = currentUser;
            KeyPreview = true;
            InitializeUi();
            AppIconHelper.ApplyFormIcon(this);
            ApplyRoleBasedAccess();

            _searchDebounceTimer.Tick += (_, _) =>
            {
                _searchDebounceTimer.Stop();
                ApplyFilters();
            };

            Shown += async (_, _) => await LoadAllDataAsync();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Control && e.KeyCode == Keys.S && _currentUser.IsAdmin && _rightTabs.SelectedIndex == 0)
            {
                e.SuppressKeyPress = true;
                BtnSaveDest_Click(this, EventArgs.Empty);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                if (_rightTabs.SelectedIndex == 0 && _currentUser.IsAdmin)
                    ClearDestinationEditor();
                else if (_rightTabs.SelectedIndex == 1 && !string.IsNullOrEmpty(_editingFeedbackId))
                    ResetFeedbackForm();
            }
        }

        private void InitializeUi()
        {
            Text = "Tourist Destination Directory and Visitor Feedback System";
            MinimumSize = new Size(1200, 760);
            Size = new Size(1380, 840);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ColorTranslator.FromHtml("#F4F6F9");
            Font = new Font("Segoe UI", 9.5f);


            _errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            var rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(16, 12, 16, 12),
                BackColor = ColorTranslator.FromHtml("#F4F6F9")
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 102));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(rootLayout);

            rootLayout.Controls.Add(BuildHeaderPanel(), 0, 0);
            rootLayout.Controls.Add(BuildKpiRow(), 0, 1);
            rootLayout.Controls.Add(BuildFilterBar(), 0, 2);
            rootLayout.Controls.Add(BuildWorkspace(), 0, 3);
        }

        private Control BuildHeaderPanel()
        {
            var header = new Panel { Dock = DockStyle.Fill };

            var lblTitle = new Label
            {
                Text = "Tourist Destination Directory and Visitor Feedback",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0F172A"),
                Location = new Point(0, 4),
                AutoSize = true
            };

            _lblStatusBanner = new Label
            {
                Text = "Ready",
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = ColorTranslator.FromHtml("#64748B"),
                Location = new Point(2, 36),
                AutoSize = true
            };

            _btnSignOut = new Guna2Button
            {
                Text = "Sign Out",
                Size = new Size(96, 36),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BorderRadius = 8,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FillColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#334155"),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnSignOut.Click += (_, _) =>
            {
                if (!ConfirmDiscardUnsavedChanges())
                    return;
                SignOutRequested = true;
                Close();
            };

            _lblUserBadge = new Label
            {
                Text = $"{_currentUser.FullName}  •  {_currentUser.Role}",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = _currentUser.IsAdmin
                    ? ColorTranslator.FromHtml("#0F766E")
                    : ColorTranslator.FromHtml("#1E3A5F"),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            header.Controls.AddRange(new Control[] { lblTitle, _lblStatusBanner, _lblUserBadge, _btnSignOut });
            header.Resize += (_, _) =>
            {
                _btnSignOut.Location = new Point(header.Width - _btnSignOut.Width, 10);
                _lblUserBadge.Location = new Point(_btnSignOut.Left - _lblUserBadge.Width - 16, 18);
            };
            return header;
        }

        private Control BuildKpiRow()
        {
            var kpiGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0, 4, 0, 4)
            };
            for (int i = 0; i < 4; i++)
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            var (c1, v1, _) = CreateKpiCard("TOTAL DESTINATIONS", "0", "Active listed destinations", "#0F766E");
            v1.ForeColor = ColorTranslator.FromHtml("#0F766E"); // Deep Teal

            var (c2, v2, _) = CreateKpiCard("VISITOR FEEDBACK", "0", "Submitted visitor reviews", "#1E3A5F");
            v2.ForeColor = ColorTranslator.FromHtml("#1E3A8A"); // Deep Navy

            var (c3, v3, _) = CreateKpiCard("OVERALL AVG RATING", "0.0 ★", "Across all reviews", "#D97706");
            v3.ForeColor = ColorTranslator.FromHtml("#B45309"); // Rich Amber (crisp contrast on white)

            var (c4, v4, sub4) = CreateKpiCard("TOP RATED SPOT", "N/A", "0 free-entry spots", "#059669");
            v4.ForeColor = ColorTranslator.FromHtml("#065F46"); // Deep Emerald (distinct from Card 1)

            _lblKpiDestinations = v1;
            _lblKpiFeedback = v2;
            _lblKpiAvgRating = v3;
            _lblKpiTopRated = v4;
            _lblKpiTopSub = sub4;

            kpiGrid.Controls.Add(c1, 0, 0);
            kpiGrid.Controls.Add(c2, 1, 0);
            kpiGrid.Controls.Add(c3, 2, 0);
            kpiGrid.Controls.Add(c4, 3, 0);

            return kpiGrid;
        }

        private static (Guna2ShadowPanel Card, Label ValueLabel, Label SubLabel) CreateKpiCard(
            string title, string initialValue, string subtitle, string accentHex)
        {
            var card = new Guna2ShadowPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 2, 4, 4),
                FillColor = Color.White,
                Radius = 10,
                ShadowColor = Color.FromArgb(24, 15, 23, 42),
                ShadowDepth = 10,
                ShadowShift = 2
            };

            var accentBar = new Panel
            {
                BackColor = ColorTranslator.FromHtml(accentHex),
                Size = new Size(4, 54),
                Location = new Point(12, 18)
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#64748B"),
                Location = new Point(24, 14),
                AutoSize = true
            };

            var lblValue = new Label
            {
                Text = initialValue,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0F172A"),
                Location = new Point(24, 32),
                Size = new Size(260, 30),
                AutoEllipsis = true
            };

            var lblSub = new Label
            {
                Text = subtitle,
                Font = new Font("Segoe UI", 8.2f),
                ForeColor = ColorTranslator.FromHtml("#64748B"),
                Location = new Point(24, 64),
                AutoSize = true
            };

            card.Controls.AddRange(new Control[] { accentBar, lblTitle, lblValue, lblSub });
            return (card, lblValue, lblSub);
        }

        private Control BuildFilterBar()
        {
            var bar = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = Color.White,
                BorderRadius = 10,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#E2E8F0"),
                Margin = new Padding(4, 2, 4, 4)
            };

            _txtSearch = new Guna2TextBox
            {
                Location = new Point(12, 7),
                Size = new Size(280, 34),
                BorderRadius = 7,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FocusedState = { BorderColor = ColorTranslator.FromHtml("#0F766E") },
                PlaceholderText = "Search name, location, or category...",
                Font = new Font("Segoe UI", 9.5f)
            };
            _txtSearch.TextChanged += (_, _) =>
            {
                _searchDebounceTimer.Stop();
                _searchDebounceTimer.Start();
            };

            _cmbCategoryFilter = new Guna2ComboBox
            {
                Location = new Point(302, 7),
                Size = new Size(155, 34),
                BorderRadius = 7,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            _cmbCategoryFilter.Items.Add("All Categories");
            _cmbCategoryFilter.Items.AddRange(Categories);
            _cmbCategoryFilter.SelectedIndex = 0;
            _cmbCategoryFilter.SelectedIndexChanged += (_, _) => ApplyFilters();

            _cmbMinRatingFilter = new Guna2ComboBox
            {
                Location = new Point(467, 7),
                Size = new Size(145, 34),
                BorderRadius = 7,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            _cmbMinRatingFilter.Items.AddRange(new object[]
            {
                "All Ratings", "4.0+ Stars", "3.0+ Stars", "2.0+ Stars", "1.0+ Stars"
            });
            _cmbMinRatingFilter.SelectedIndex = 0;
            _cmbMinRatingFilter.SelectedIndexChanged += (_, _) => ApplyFilters();

            _cmbBudgetFilter = new Guna2ComboBox
            {
                Location = new Point(622, 7),
                Size = new Size(135, 34),
                BorderRadius = 7,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            _cmbBudgetFilter.Items.AddRange(new object[]
            {
                "All Budgets", "Free Only", "Up to ₱50", "Up to ₱100", "Up to ₱200"
            });
            _cmbBudgetFilter.SelectedIndex = 0;
            _cmbBudgetFilter.SelectedIndexChanged += (_, _) => ApplyFilters();

            _btnResetFilters = new Guna2Button
            {
                Text = "Reset",
                Location = new Point(767, 7),
                Size = new Size(76, 34),
                BorderRadius = 7,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FillColor = ColorTranslator.FromHtml("#F8FAFC"),
                ForeColor = ColorTranslator.FromHtml("#334155"),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnResetFilters.Click += (_, _) =>
            {
                _txtSearch.Clear();
                _cmbCategoryFilter.SelectedIndex = 0;
                _cmbMinRatingFilter.SelectedIndex = 0;
                _cmbBudgetFilter.SelectedIndex = 0;
                ApplyFilters();
            };

            _btnRefresh = new Guna2Button
            {
                Text = "Refresh",
                Size = new Size(88, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BorderRadius = 7,
                FillColor = ColorTranslator.FromHtml("#1E3A5F"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnRefresh.Click += async (_, _) => await LoadAllDataAsync();

            _btnExportCsv = new Guna2Button
            {
                Text = "Export CSV",
                Size = new Size(102, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BorderRadius = 7,
                FillColor = ColorTranslator.FromHtml("#0F766E"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnExportCsv.Click += BtnExportCsv_Click;

            _btnExportPdf = new Guna2Button
            {
                Text = "Export PDF",
                Size = new Size(102, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BorderRadius = 7,
                FillColor = ColorTranslator.FromHtml("#D97706"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnExportPdf.Click += BtnExportPdf_Click;

            bar.Controls.AddRange(new Control[]
            {
                _txtSearch, _cmbCategoryFilter, _cmbMinRatingFilter, _cmbBudgetFilter, _btnResetFilters,
                _btnRefresh, _btnExportCsv, _btnExportPdf
            });

            bar.Resize += (_, _) =>
            {
                int right = bar.Width - 12;
                if (_btnExportPdf.Visible)
                {
                    _btnExportPdf.Location = new Point(right - _btnExportPdf.Width, 7);
                    right = _btnExportPdf.Left - 8;
                }
                if (_btnExportCsv.Visible)
                {
                    _btnExportCsv.Location = new Point(right - _btnExportCsv.Width, 7);
                    right = _btnExportCsv.Left - 8;
                }
                _btnRefresh.Location = new Point(right - _btnRefresh.Width, 7);
            };

            return bar;
        }

        private Control BuildWorkspace()
        {
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterWidth = 8,
                BackColor = ColorTranslator.FromHtml("#F4F6F9")
            };
            split.HandleCreated += (_, _) =>
            {
                if (split.Width >= 980)
                {
                    split.Panel1MinSize = 520;
                    split.Panel2MinSize = 460;
                }
                split.SplitterDistance = Math.Max(split.Panel1MinSize, (int)(split.Width * 0.56));
            };

            var gridCard = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = Color.White,
                BorderRadius = 10,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#E2E8F0"),
                Padding = new Padding(12)
            };

            var lblGridHeader = new Label
            {
                Text = "Destination Directory",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0F172A"),
                Dock = DockStyle.Top,
                Height = 28
            };

            _dgvDestinations = new Guna2DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoGenerateColumns = false,
                EnableHeadersVisualStyles = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = ColorTranslator.FromHtml("#E2E8F0"),
                RowTemplate = { Height = 44 }
            };
            StyleGrid(_dgvDestinations);

            _dgvDestinations.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn
                {
                    Name = "Destination",
                    DataPropertyName = "Name",
                    HeaderText = "Destination",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 120,
                    HeaderCell = { Style = { Alignment = DataGridViewContentAlignment.MiddleLeft } },
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Category",
                    DataPropertyName = "Category",
                    HeaderText = "Category",
                    Width = 112,
                    HeaderCell = { Style = { Alignment = DataGridViewContentAlignment.MiddleCenter } },
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Location",
                    DataPropertyName = "Location",
                    HeaderText = "Location",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 100,
                    HeaderCell = { Style = { Alignment = DataGridViewContentAlignment.MiddleLeft } },
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "EntryFee",
                    DataPropertyName = "EntryFeeDisplay",
                    HeaderText = "Entry Fee",
                    Width = 88,
                    HeaderCell = { Style = { Alignment = DataGridViewContentAlignment.MiddleCenter } },
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Status",
                    DataPropertyName = "StatusDisplay",
                    HeaderText = "Status",
                    Width = 104,
                    HeaderCell = { Style = { Alignment = DataGridViewContentAlignment.MiddleCenter } },
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Rating",
                    DataPropertyName = "RatingDisplay",
                    HeaderText = "Rating",
                    Width = 112,
                    HeaderCell = { Style = { Alignment = DataGridViewContentAlignment.MiddleCenter } },
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                }
            });
            _dgvDestinations.SelectionChanged += DgvDestinations_SelectionChanged;
            _dgvDestinations.CellFormatting += DgvDestinations_CellFormatting;
            _dgvDestinations.CellPainting += DgvDestinations_CellPainting;
            _dgvDestinations.ColumnHeaderMouseClick += DgvDestinations_ColumnHeaderMouseClick;

            _lblNoSearchFound = new Label
            {
                Text = "No search found",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#64748B"),
                BackColor = Color.White,
                Visible = false
            };

            _paginationBar = BuildPaginationBar();

            gridCard.Controls.Add(_lblNoSearchFound);
            gridCard.Controls.Add(_dgvDestinations);
            gridCard.Controls.Add(_paginationBar);
            gridCard.Controls.Add(lblGridHeader);
            _lblNoSearchFound.BringToFront();
            split.Panel1.Controls.Add(gridCard);

            _rightTabs = new Guna2TabControl
            {
                Dock = DockStyle.Fill,
                TabMenuBackColor = ColorTranslator.FromHtml("#F4F6F9"),
                TabButtonIdleState =
                {
                    FillColor = ColorTranslator.FromHtml("#E2E8F0"),
                    ForeColor = ColorTranslator.FromHtml("#475569"),
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
                },
                TabButtonSelectedState =
                {
                    FillColor = ColorTranslator.FromHtml("#0F766E"),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
                }
            };

            var tabDetails = new TabPage("Destination Details") { BackColor = Color.White, Padding = new Padding(12) };
            var tabFeedback = new TabPage("Visitor Feedback") { BackColor = Color.White, Padding = new Padding(12) };

            tabDetails.Controls.Add(BuildDestinationDetailPanel());
            tabFeedback.Controls.Add(BuildFeedbackPanel());

            _rightTabs.TabPages.Add(tabDetails);
            _rightTabs.TabPages.Add(tabFeedback);
            split.Panel2.Controls.Add(_rightTabs);

            return split;
        }

        private Control BuildDestinationDetailPanel()
        {
            var scrollHost = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White
            };

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1,
                Padding = new Padding(4)
            };

            // Full-Width Hero Image Header + Rating & Action Bar Below
            var photoPanel = new Panel { Dock = DockStyle.Top, Height = 328, Padding = new Padding(0, 4, 0, 8) };
            var heroFrame = new Guna2Panel
            {
                Location = new Point(0, 4),
                Size = new Size(440, 224),
                BorderRadius = 12,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#E2E8F0"),
                FillColor = ColorTranslator.FromHtml("#F8FAFC"),
                Padding = new Padding(1)
            };

            _picDestination = new Guna2PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderRadius = 11,
                FillColor = ColorTranslator.FromHtml("#F8FAFC")
            };
            heroFrame.Controls.Add(_picDestination);
            DrawPlaceholderImage();

            _lblDetailRatingBadge = new Label
            {
                Text = "Select a destination",
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#D97706"),
                Margin = new Padding(0, 6, 12, 0)
            };

            var actionRow = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Margin = new Padding(0)
            };

            _btnOpenMaps = new Guna2Button
            {
                Text = "Google Maps",
                Size = new Size(106, 32),
                BorderRadius = 7,
                FillColor = ColorTranslator.FromHtml("#0F766E"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 6, 4)
            };
            _btnOpenMaps.Click += BtnOpenMaps_Click;

            _btnCopyMapsLink = new Guna2Button
            {
                Text = "Copy Link",
                Size = new Size(86, 32),
                BorderRadius = 7,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#0F766E"),
                FillColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#0F766E"),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 6, 4)
            };
            _btnCopyMapsLink.Click += BtnCopyMapsLink_Click;

            _btnWriteReview = new Guna2Button
            {
                Text = "Write a Review",
                Size = new Size(150, 32),
                BorderRadius = 7,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FillColor = ColorTranslator.FromHtml("#F8FAFC"),
                HoverState = { FillColor = ColorTranslator.FromHtml("#CCFBF1"), ForeColor = ColorTranslator.FromHtml("#0F766E") },
                ForeColor = ColorTranslator.FromHtml("#334155"),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 4)
            };
            _btnWriteReview.Click += (_, _) => _rightTabs.SelectedIndex = 1;

            var adminPhotoBar = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0)
            };

            _btnBrowsePhoto = new Guna2Button
            {
                Text = "Browse Photo...",
                Size = new Size(118, 30),
                BorderRadius = 7,
                FillColor = ColorTranslator.FromHtml("#1E3A5F"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 6, 0)
            };
            _btnBrowsePhoto.Click += BtnBrowsePhoto_Click;

            _btnClearPhoto = new Guna2Button
            {
                Text = "Clear Photo",
                Size = new Size(94, 30),
                BorderRadius = 7,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FillColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#475569"),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnClearPhoto.Click += (_, _) =>
            {
                _selectedImagePath = null;
                DrawPlaceholderImage();
            };

            actionRow.Controls.AddRange(new Control[] { _lblDetailRatingBadge, _btnOpenMaps, _btnCopyMapsLink, _btnWriteReview });
            adminPhotoBar.Controls.AddRange(new Control[] { _btnBrowsePhoto, _btnClearPhoto });
            photoPanel.Controls.AddRange(new Control[] { heroFrame, actionRow, adminPhotoBar });
            photoPanel.Resize += (_, _) =>
            {
                int w = Math.Max(320, photoPanel.Width - 4);
                heroFrame.Size = new Size(w, 224);
                heroFrame.Location = new Point(2, 4);
                actionRow.Location = new Point(2, 236);
                adminPhotoBar.Location = new Point(2, 276);
                bool hasAdminButtons = _btnBrowsePhoto.Visible || _btnClearPhoto.Visible;
                adminPhotoBar.Visible = hasAdminButtons;
                photoPanel.Height = hasAdminButtons ? 316 : 280;
            };
            root.Controls.Add(photoPanel, 0, 0);

            // Admin Editor Panel
            _adminDetailHost = BuildAdminEditorPanel();
            root.Controls.Add(_adminDetailHost, 0, 1);

            // Visitor Read-Only Card
            _visitorDetailCard = BuildVisitorDetailCard();
            root.Controls.Add(_visitorDetailCard, 0, 2);

            scrollHost.Controls.Add(root);
            return scrollHost;
        }

        private Panel BuildAdminEditorPanel()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                Padding = new Padding(0, 4, 0, 0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            _txtDestName = CreateFormTextBox("Destination Name (2–120 chars)", 120);
            _cmbDestCategory = new Guna2ComboBox
            {
                Dock = DockStyle.Top,
                Height = 36,
                BorderRadius = 7,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            _cmbDestCategory.Items.Add("Select Category");
            _cmbDestCategory.Items.AddRange(Categories);
            _cmbDestCategory.SelectedIndex = 0;

            layout.Controls.Add(WrapField("Destination Name *", _txtDestName), 0, 0);
            layout.Controls.Add(WrapField("Category *", _cmbDestCategory), 1, 0);

            _txtDestLocation = CreateFormTextBox("Search location (e.g. Caloocan, Metro Manila)", 150);
            var psgcSource = new AutoCompleteStringCollection();
            psgcSource.AddRange(PsgcLocations.Locations);
            _txtDestLocation.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            _txtDestLocation.AutoCompleteSource = AutoCompleteSource.CustomSource;
            _txtDestLocation.AutoCompleteCustomSource = psgcSource;

            _numEntryFee = new Guna2NumericUpDown
            {
                Dock = DockStyle.Top,
                Height = 36,
                BorderRadius = 7,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 999999.99m,
                Font = new Font("Segoe UI", 9.5f)
            };

            layout.Controls.Add(WrapField("Location *", _txtDestLocation), 0, 1);
            layout.Controls.Add(WrapField("Entry Fee (PHP) *", _numEntryFee), 1, 1);

            _dtpOpenTime = new Guna2DateTimePicker
            {
                Dock = DockStyle.Top,
                Height = 36,
                BorderRadius = 7,
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Value = DateTime.Today.AddHours(6),
                FillColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#0F172A"),
                Font = new Font("Segoe UI", 9.5f)
            };
            _dtpCloseTime = new Guna2DateTimePicker
            {
                Dock = DockStyle.Top,
                Height = 36,
                BorderRadius = 7,
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Value = DateTime.Today.AddHours(18),
                FillColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#0F172A"),
                Font = new Font("Segoe UI", 9.5f)
            };

            layout.Controls.Add(WrapField("Opening Time *", _dtpOpenTime), 0, 2);
            layout.Controls.Add(WrapField("Closing Time *", _dtpCloseTime), 1, 2);

            _operatingDaysPanel = BuildOperatingDaysSelector();
            var daysWrapper = WrapField("Operating Days *", _operatingDaysPanel, 76);
            layout.Controls.Add(daysWrapper, 0, 3);
            layout.SetColumnSpan(daysWrapper, 2);

            _txtDescription = new Guna2TextBox
            {
                Dock = DockStyle.Top,
                Height = 76,
                Multiline = true,
                BorderRadius = 7,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FocusedState = { BorderColor = ColorTranslator.FromHtml("#0F766E") },
                PlaceholderText = "Optional description (max 1,000 characters)...",
                MaxLength = 1000,
                Font = new Font("Segoe UI", 9.5f)
            };
            var descWrapper = WrapField("Description", _txtDescription, 102);
            layout.Controls.Add(descWrapper, 0, 4);
            layout.SetColumnSpan(descWrapper, 2);

            var actionPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 46,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 6, 0, 0)
            };

            _btnNewDest = new Guna2Button
            {
                Text = "Clear",
                Size = new Size(92, 36),
                BorderRadius = 7,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FillColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#0F172A"),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnNewDest.Click += (_, _) => ClearDestinationEditor();

            _btnSaveDest = new Guna2Button
            {
                Text = "Save Destination",
                Size = new Size(150, 36),
                BorderRadius = 7,
                FillColor = ColorTranslator.FromHtml("#0F766E"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnSaveDest.Click += BtnSaveDest_Click;

            _txtDestName.TextChanged += (_, _) => MarkDestinationDirty();
            _cmbDestCategory.SelectedIndexChanged += (_, _) => MarkDestinationDirty();
            _txtDestLocation.TextChanged += (_, _) => MarkDestinationDirty();
            _numEntryFee.ValueChanged += (_, _) => MarkDestinationDirty();
            _dtpOpenTime.ValueChanged += (_, _) => MarkDestinationDirty();
            _dtpCloseTime.ValueChanged += (_, _) => MarkDestinationDirty();
            _txtDescription.TextChanged += (_, _) => MarkDestinationDirty();

            _btnDeleteDest = new Guna2Button
            {
                Text = "Delete",
                Size = new Size(100, 36),
                BorderRadius = 7,
                FillColor = ColorTranslator.FromHtml("#DC2626"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnDeleteDest.Click += BtnDeleteDest_Click;

            actionPanel.Controls.AddRange(new Control[] { _btnNewDest, _btnSaveDest, _btnDeleteDest });
            layout.Controls.Add(actionPanel, 0, 5);
            layout.SetColumnSpan(actionPanel, 2);

            return layout;
        }

        private Panel BuildOperatingDaysSelector()
        {
            var container = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 4),
                Margin = new Padding(0, 0, 0, 8)
            };

            string[] dayNames = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            for (int i = 0; i < dayNames.Length; i++)
            {
                var btn = new Guna2Button
                {
                    Text = dayNames[i],
                    Size = new Size(46, 28),
                    BorderRadius = 6,
                    Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                    Padding = new Padding(0),
                    TextOffset = new Point(0, 0),
                    TextAlign = HorizontalAlignment.Center,
                    UseTransparentBackground = true,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0, 0, 4, 4),
                    Tag = true
                };
                UpdateDayPillVisual(btn, true);
                btn.Click += (_, _) =>
                {
                    bool next = !(btn.Tag is bool b && b);
                    btn.Tag = next;
                    UpdateDayPillVisual(btn, next);
                    MarkDestinationDirty();
                };
                _dayToggleButtons[i] = btn;
                container.Controls.Add(btn);
            }

            void AddPresetButton(string label, string presetDays)
            {
                var font = new Font("Segoe UI", 8f, FontStyle.Bold);
                int textWidth = TextRenderer.MeasureText(
                    label,
                    font,
                    new Size(int.MaxValue, 28),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;

                var presetBtn = new Guna2Button
                {
                    Text = label,
                    Size = new Size(textWidth + 27, 30),
                    BorderRadius = 6,
                    BorderThickness = 1,
                    BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                    FillColor = Color.White,
                    ForeColor = ColorTranslator.FromHtml("#0D7377"),
                    Font = font,
                    Padding = new Padding(0),
                    TextOffset = new Point(0, 0),
                    TextAlign = HorizontalAlignment.Center,
                    UseTransparentBackground = true,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(4, 0, 0, 4)
                };
                presetBtn.Click += (_, _) =>
                {
                    SetOperatingDays(presetDays);
                    MarkDestinationDirty();
                };
                container.Controls.Add(presetBtn);
            }

            AddPresetButton("Daily", "Mon,Tue,Wed,Thu,Fri,Sat,Sun");
            AddPresetButton("Weekdays", "Mon,Tue,Wed,Thu,Fri");
            AddPresetButton("Weekends", "Sat,Sun");

            return container;
        }

        private static void UpdateDayPillVisual(Guna2Button btn, bool selected)
        {
            btn.FillColor = selected
                ? ColorTranslator.FromHtml("#0D7377")
                : ColorTranslator.FromHtml("#F1F5F9");
            btn.ForeColor = selected
                ? Color.White
                : ColorTranslator.FromHtml("#475569");
            btn.Font = new Font("Segoe UI", 8.2f, selected ? FontStyle.Bold : FontStyle.Regular);
            btn.Padding = new Padding(5);
            btn.TextOffset = new Point(0, 0);
            btn.TextAlign = HorizontalAlignment.Center;
        }

        private void SetOperatingDays(string? operatingDays)
        {
            var active = DestinationDisplayItem.ParseOperatingDays(operatingDays);
            DayOfWeek[] order =
            {
                DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
            };

            for (int i = 0; i < order.Length; i++)
            {
                bool selected = active.Contains(order[i]);
                _dayToggleButtons[i].Tag = selected;
                UpdateDayPillVisual(_dayToggleButtons[i], selected);
            }
        }

        private string GetSelectedOperatingDays()
        {
            string[] dayNames = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            var selected = new List<string>(7);
            for (int i = 0; i < _dayToggleButtons.Length; i++)
            {
                if (_dayToggleButtons[i].Tag is bool b && b)
                    selected.Add(dayNames[i]);
            }
            return string.Join(",", selected);
        }

        private Guna2ShadowPanel BuildVisitorDetailCard()
        {
            var card = new Guna2ShadowPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                MinimumSize = new Size(420, 250),
                FillColor = Color.White,
                Radius = 10,
                ShadowColor = Color.FromArgb(18, 15, 23, 42),
                ShadowDepth = 6,
                ShadowShift = 2,
                Padding = new Padding(14)
            };

            var stack = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1,
                Padding = new Padding(2)
            };

            _lblViewName = new Label
            {
                Text = "Select a destination",
                Font = new Font("Segoe UI", 15.5f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0F172A"),
                AutoSize = true,
                MaximumSize = new Size(430, 0),
                Margin = new Padding(0, 0, 0, 6)
            };

            var badgeRow = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Margin = new Padding(0, 0, 0, 12)
            };

            _lblViewCategory = new Label
            {
                Text = "CATEGORY",
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0F766E"),
                BackColor = ColorTranslator.FromHtml("#CCFBF1"),
                AutoSize = true,
                Padding = new Padding(10, 4, 10, 4),
                Margin = new Padding(0, 0, 8, 0)
            };

            _lblViewStatusPill = new Label
            {
                Text = "Open Now",
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#15803D"),
                BackColor = ColorTranslator.FromHtml("#DCFCE7"),
                AutoSize = true,
                Padding = new Padding(10, 4, 10, 4),
                Margin = new Padding(0)
            };

            badgeRow.Controls.Add(_lblViewCategory);
            badgeRow.Controls.Add(_lblViewStatusPill);

            var metaGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0, 0, 0, 12)
            };
            metaGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            metaGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            metaGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            metaGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _lblViewLocation = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 9.3f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0F172A"),
                AutoSize = true,
                MaximumSize = new Size(185, 0)
            };

            _lblViewFee = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0F766E"),
                AutoSize = true,
                MaximumSize = new Size(185, 0)
            };

            _lblViewHours = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0F172A"),
                AutoSize = true,
                MaximumSize = new Size(390, 0)
            };

            metaGrid.Controls.Add(CreateMetaTile("LOCATION", _lblViewLocation, new Padding(0, 0, 6, 0)), 0, 0);
            metaGrid.Controls.Add(CreateMetaTile("ENTRY FEE", _lblViewFee, new Padding(6, 0, 0, 0)), 1, 0);

            var hoursTile = BuildOperatingHoursTile();
            metaGrid.Controls.Add(hoursTile, 0, 1);
            metaGrid.SetColumnSpan(hoursTile, 2);

            var descCard = new Guna2Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FillColor = ColorTranslator.FromHtml("#F8FAFC"),
                BorderRadius = 10,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#E2E8F0"),
                Padding = new Padding(12, 10, 12, 12),
                Margin = new Padding(0)
            };

            var descStack = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1
            };

            var lblAboutHeader = new Label
            {
                Text = "ABOUT THIS DESTINATION",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#64748B"),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            };

            _lblViewDescription = new Label
            {
                Text = "No description provided.",
                Font = new Font("Segoe UI", 10f),
                ForeColor = ColorTranslator.FromHtml("#334155"),
                AutoSize = true,
                MaximumSize = new Size(410, 0),
                Margin = new Padding(0)
            };

            descStack.Controls.Add(lblAboutHeader);
            descStack.Controls.Add(_lblViewDescription);
            descCard.Controls.Add(descStack);

            stack.Controls.Add(_lblViewName);
            stack.Controls.Add(badgeRow);
            stack.Controls.Add(metaGrid);
            stack.Controls.Add(descCard);

            card.Controls.Add(stack);
            return card;
        }

        private static Guna2Panel CreateMetaTile(string caption, Label valueLabel, Padding margin)
        {
            var tile = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                MinimumSize = new Size(0, 60),
                FillColor = ColorTranslator.FromHtml("#F8FAFC"),
                BorderRadius = 8,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#E2E8F0"),
                Padding = new Padding(10, 8, 10, 8),
                Margin = margin
            };

            var inner = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1
            };

            var lblCaption = new Label
            {
                Text = caption,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#64748B"),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 3)
            };

            inner.Controls.Add(lblCaption);
            inner.Controls.Add(valueLabel);
            tile.Controls.Add(inner);
            return tile;
        }

        private Guna2Panel BuildOperatingHoursTile()
        {
            var tile = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                MinimumSize = new Size(0, 72),
                FillColor = ColorTranslator.FromHtml("#F8FAFC"),
                BorderRadius = 10,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#E2E8F0"),
                Padding = new Padding(12, 10, 12, 10),
                Margin = new Padding(0, 10, 0, 0)
            };

            var inner = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 1
            };

            var lblCaption = new Label
            {
                Text = "OPERATING HOURS",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#64748B"),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 4)
            };

            var dayPillsRow = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Margin = new Padding(0, 6, 0, 0)
            };

            string[] dayLabels = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            for (int i = 0; i < dayLabels.Length; i++)
            {
                var pill = new Label
                {
                    Text = dayLabels[i],
                    Font = new Font("Segoe UI", 8f, FontStyle.Regular),
                    ForeColor = ColorTranslator.FromHtml("#94A3B8"),
                    BackColor = ColorTranslator.FromHtml("#F1F5F9"),
                    AutoSize = true,
                    Padding = new Padding(6, 2, 6, 2),
                    Margin = new Padding(0, 0, 4, 2)
                };
                _viewDayPills[i] = pill;
                dayPillsRow.Controls.Add(pill);
            }

            inner.Controls.Add(lblCaption);
            inner.Controls.Add(_lblViewHours);
            inner.Controls.Add(dayPillsRow);
            tile.Controls.Add(inner);
            return tile;
        }

        private Control BuildFeedbackPanel()
        {
            var container = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5
            };
            container.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            container.RowStyles.Add(new RowStyle(SizeType.Percent, 48f));
            container.RowStyles.Add(new RowStyle(SizeType.Absolute, 118));
            container.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            container.RowStyles.Add(new RowStyle(SizeType.Percent, 52f));

            _lblFeedbackDestHeader = new Label
            {
                Text = "Select a destination to view or submit feedback",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0F172A"),
                Dock = DockStyle.Top,
                Height = 24,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var feedbackFilterBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 32,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 2, 0, 0)
            };

            _lblRatingBreakdown = new Label
            {
                Text = "No reviews yet",
                AutoSize = true,
                Font = new Font("Segoe UI", 8.3f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#D97706"),
                Margin = new Padding(0, 6, 10, 0)
            };

            _cmbFeedbackRatingFilter = new Guna2ComboBox
            {
                Size = new Size(105, 26),
                BorderRadius = 6,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 8.3f)
            };
            _cmbFeedbackRatingFilter.Items.AddRange(new object[] { "All Stars", "5 Stars", "4 Stars", "3 Stars", "2 Stars", "1 Star" });
            _cmbFeedbackRatingFilter.SelectedIndex = 0;
            _cmbFeedbackRatingFilter.SelectedIndexChanged += (_, _) => ApplyFeedbackFilters();

            _cmbFeedbackSort = new Guna2ComboBox
            {
                Size = new Size(115, 26),
                BorderRadius = 6,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 8.3f)
            };
            _cmbFeedbackSort.Items.AddRange(new object[] { "Newest", "Highest Rated", "Lowest Rated" });
            _cmbFeedbackSort.SelectedIndex = 0;
            _cmbFeedbackSort.SelectedIndexChanged += (_, _) => ApplyFeedbackFilters();

            feedbackFilterBar.Controls.AddRange(new Control[] { _lblRatingBreakdown, _cmbFeedbackRatingFilter, _cmbFeedbackSort });

            var feedbackHeaderHost = new Panel { Dock = DockStyle.Fill };
            feedbackHeaderHost.Controls.Add(feedbackFilterBar);
            feedbackHeaderHost.Controls.Add(_lblFeedbackDestHeader);
            container.RowStyles[0] = new RowStyle(SizeType.Absolute, 60);
            container.Controls.Add(feedbackHeaderHost, 0, 0);

            _dgvFeedback = new Guna2DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                ShowCellToolTips = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                GridColor = ColorTranslator.FromHtml("#E2E8F0"),
                RowTemplate = { Height = 44 }
            };
            StyleGrid(_dgvFeedback);
            _dgvFeedback.Paint += DgvFeedback_Paint;
            _dgvFeedback.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "VisitorName", HeaderText = "Visitor", Width = 95 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Rating", HeaderText = "★", Width = 34 },
                new DataGridViewTextBoxColumn { DataPropertyName = "VisitType", HeaderText = "Type", Width = 72 },
                new DataGridViewTextBoxColumn
                {
                    Name = "Comment",
                    DataPropertyName = "Comment",
                    HeaderText = "Comment",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 140,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        WrapMode = DataGridViewTriState.True,
                        Padding = new Padding(4, 6, 4, 6)
                    }
                },
                new DataGridViewImageColumn
                {
                    Name = "Photo",
                    HeaderText = "Photo",
                    ImageLayout = DataGridViewImageCellLayout.Zoom,
                    Width = 56,
                    DefaultCellStyle = { NullValue = null }
                },
                new DataGridViewTextBoxColumn { Name = "Status", DataPropertyName = "Status", HeaderText = "Status", Width = 64 },
                new DataGridViewTextBoxColumn
                {
                    Name = "AdminReply",
                    DataPropertyName = "AdminReply",
                    HeaderText = "Admin Reply",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    FillWeight = 110,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        WrapMode = DataGridViewTriState.True,
                        Padding = new Padding(4, 6, 4, 6)
                    }
                }
            });
            _dgvFeedback.SelectionChanged += (_, _) => UpdateFeedbackActionButtons();
            _dgvFeedback.CellFormatting += DgvFeedback_CellFormatting;
            _dgvFeedback.CellPainting += DgvFeedback_CellPainting;
            _dgvFeedback.CellToolTipTextNeeded += DgvFeedback_CellToolTipTextNeeded;
            _dgvFeedback.CellClick += DgvFeedback_CellClick;
            container.Controls.Add(_dgvFeedback, 0, 1);

           
            _feedbackDetailCard = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = ColorTranslator.FromHtml("#F8FAFC"),
                BorderRadius = 8,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#E2E8F0"),
                Padding = new Padding(10, 8, 10, 8),
                Margin = new Padding(0, 4, 0, 2),
                AutoScroll = true
            };

            var previewLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 1
            };
            previewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            previewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var previewTextStack = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Margin = new Padding(0)
            };

            var lblPreviewCommentHeader = new Label
            {
                Text = "VISITOR COMMENT",
                AutoSize = true,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#64748B"),
                Margin = new Padding(0, 0, 0, 2)
            };

            _lblPreviewComment = new Label
            {
                Text = "Select a review to preview full comment and admin reply.",
                AutoSize = true,
                MaximumSize = new Size(460, 0),
                Font = new Font("Segoe UI", 9f),
                ForeColor = ColorTranslator.FromHtml("#0F172A"),
                Margin = new Padding(0, 0, 0, 6)
            };

            _lblPreviewReplyBadge = new Label
            {
                Text = "ADMIN REPLY",
                AutoSize = true,
                Font = new Font("Segoe UI", 7.3f, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#CCFBF1"),
                ForeColor = ColorTranslator.FromHtml("#0F766E"),
                Padding = new Padding(6, 2, 6, 2),
                Margin = new Padding(0, 0, 0, 3),
                Visible = false
            };

            _lblPreviewReply = new Label
            {
                Text = string.Empty,
                AutoSize = true,
                MaximumSize = new Size(460, 0),
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = ColorTranslator.FromHtml("#334155"),
                Margin = new Padding(0),
                Visible = false
            };

            previewTextStack.Controls.AddRange(new Control[]
            {
                lblPreviewCommentHeader, _lblPreviewComment, _lblPreviewReplyBadge, _lblPreviewReply
            });

            _picPreviewPhoto = new Guna2PictureBox
            {
                Size = new Size(84, 84),
                BorderRadius = 6,
                SizeMode = PictureBoxSizeMode.Zoom,
                FillColor = ColorTranslator.FromHtml("#E2E8F0"),
                Cursor = Cursors.Hand,
                Margin = new Padding(10, 2, 0, 2),
                Visible = false
            };
            _picPreviewPhoto.Click += (_, _) =>
            {
                if (!string.IsNullOrWhiteSpace(_previewPhotoPath) && File.Exists(_previewPhotoPath))
                    ShowFeedbackPhotoPreview(_previewPhotoPath, _previewPhotoVisitor ?? "Visitor");
            };

            previewLayout.Controls.Add(previewTextStack, 0, 0);
            previewLayout.Controls.Add(_picPreviewPhoto, 1, 0);
            _feedbackDetailCard.Controls.Add(previewLayout);
            container.Controls.Add(_feedbackDetailCard, 0, 2);

            var modBarHost = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0)
            };

            var modBar = new Panel
            {
                Height = 36,
                Top = 10,
                BackColor = Color.Transparent
            };

            _btnEditFeedback = new Guna2Button
            {
                Text = "Edit Selected",
                Size = new Size(118, 36),
                BorderRadius = 8,
                FillColor = ColorTranslator.FromHtml("#1E3A5F"),
                HoverState = { FillColor = ColorTranslator.FromHtml("#172554") },
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnEditFeedback.Click += BtnEditFeedback_Click;

            _btnDeleteFeedback = new Guna2Button
            {
                Text = "Delete Selected",
                Size = new Size(130, 36),
                BorderRadius = 8,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#FECACA"),
                FillColor = ColorTranslator.FromHtml("#FEF2F2"),
                HoverState = { FillColor = ColorTranslator.FromHtml("#FEE2E2") },
                ForeColor = ColorTranslator.FromHtml("#B91C1C"),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnDeleteFeedback.Click += BtnDeleteFeedback_Click;

            _btnFlagFeedback = new Guna2Button
            {
                Text = "Flag",
                Size = new Size(84, 36),
                BorderRadius = 8,
                FillColor = ColorTranslator.FromHtml("#D97706"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnFlagFeedback.Click += async (_, _) => await ModerateSelectedFeedbackAsync("Flagged");

            _btnHideFeedback = new Guna2Button
            {
                Text = "Hide/Show",
                Size = new Size(104, 36),
                BorderRadius = 8,
                FillColor = ColorTranslator.FromHtml("#475569"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnHideFeedback.Click += async (_, _) => await ToggleHideSelectedFeedbackAsync();

            _btnReplyFeedback = new Guna2Button
            {
                Text = "Reply",
                Size = new Size(88, 36),
                BorderRadius = 8,
                FillColor = ColorTranslator.FromHtml("#0F766E"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnReplyFeedback.Click += BtnReplyFeedback_Click;

            modBar.Controls.AddRange(new Control[]
            {
                _btnEditFeedback, _btnDeleteFeedback, _btnFlagFeedback, _btnHideFeedback, _btnReplyFeedback
            });
            modBarHost.Controls.Add(modBar);
            modBarHost.Resize += (_, _) => CenterFeedbackActionButtons(modBarHost, modBar);
            CenterFeedbackActionButtons(modBarHost, modBar);
            container.Controls.Add(modBarHost, 0, 3);

            // Submit / Update Feedback Form
            var submitCard = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                FillColor = ColorTranslator.FromHtml("#F8FAFC"),
                BorderRadius = 8,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#E2E8F0"),
                Padding = new Padding(10),
                AutoScroll = true
            };

            var formGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2
            };
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            var lblSubmitTitle = new Label
            {
                Text = "Submit Visitor Feedback",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0F766E"),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            };
            formGrid.Controls.Add(lblSubmitTitle, 0, 0);
            formGrid.SetColumnSpan(lblSubmitTitle, 2);

            _txtVisitorName = CreateFormTextBox("Your name (2–100 chars)", 100);
            _txtVisitorName.Text = _currentUser.FullName;

            _chkAnonymous = new Guna2CheckBox
            {
                Text = "Post as Anonymous",
                Dock = DockStyle.Top,
                Height = 24,
                ForeColor = ColorTranslator.FromHtml("#475569"),
                Font = new Font("Segoe UI", 8.5f),
                CheckedState =
                {
                    FillColor = ColorTranslator.FromHtml("#0F766E"),
                    BorderColor = ColorTranslator.FromHtml("#0F766E")
                }
            };
            _chkAnonymous.CheckedChanged += (_, _) =>
            {
                if (_chkAnonymous.Checked)
                {
                    _txtVisitorName.Text = $"Anonymous {Random.Shared.Next(100, 999)}";
                    _txtVisitorName.ReadOnly = true;
                }
                else
                {
                    _txtVisitorName.ReadOnly = false;
                    _txtVisitorName.Text = _currentUser.FullName;
                }
            };

            var visitorNamePanel = new Panel { Dock = DockStyle.Top, Height = 86, Padding = new Padding(0, 0, 8, 4) };
            var lblVisitorName = new Label
            {
                Text = "Visitor Name *",
                Dock = DockStyle.Top,
                Height = 20,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#334155")
            };
            visitorNamePanel.Controls.Add(_chkAnonymous);
            visitorNamePanel.Controls.Add(_txtVisitorName);
            visitorNamePanel.Controls.Add(lblVisitorName);

            // Interactive Star Rating Selector
            var ratingHost = new Panel { Dock = DockStyle.Top, Height = 36, BackColor = Color.Transparent };
            for (int i = 0; i < 5; i++)
            {
                int starValue = i + 1;
                var starBtn = new Label
                {
                    Text = "★",
                    Location = new Point(i * 30, 2),
                    Size = new Size(28, 30),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent,
                    ForeColor = ColorTranslator.FromHtml("#D97706"),
                    Font = new Font("Segoe UI Symbol", 15f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                starBtn.Click += (_, _) => SetSelectedRating(starValue);
                _starButtons[i] = starBtn;
                ratingHost.Controls.Add(starBtn);
            }
            _lblRatingStarsPreview = new Label
            {
                Text = "5/5",
                Location = new Point(156, 7),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#D97706")
            };
            ratingHost.Controls.Add(_lblRatingStarsPreview);
            SetSelectedRating(5);

            formGrid.Controls.Add(visitorNamePanel, 0, 1);
            formGrid.Controls.Add(WrapField("Rating *", ratingHost), 1, 1);

            _dtpVisitDate = new Guna2DateTimePicker
            {
                Dock = DockStyle.Top,
                Height = 36,
                BorderRadius = 7,
                Format = DateTimePickerFormat.Long,
                MaxDate = DateTime.Today,
                Value = DateTime.Today,
                FillColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#0F172A"),
                Font = new Font("Segoe UI", 9.2f)
            };

            _cmbVisitType = new Guna2ComboBox
            {
                Dock = DockStyle.Top,
                Height = 36,
                BorderRadius = 7,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            _cmbVisitType.Items.AddRange(VisitTypes);
            _cmbVisitType.SelectedIndex = 0;

            formGrid.Controls.Add(WrapField("Visit Date *", _dtpVisitDate), 0, 2);
            formGrid.Controls.Add(WrapField("Visit Type *", _cmbVisitType), 1, 2);

            _txtFeedbackTags = CreateFormTextBox("Optional tags (e.g. scenic, sunset, affordable)", 200);
            _txtFeedbackTags.TextChanged += (_, _) => SyncFeedbackTagButtons();
            var tagsWrapper = WrapField("Tags (comma-separated)", _txtFeedbackTags);
            formGrid.Controls.Add(tagsWrapper, 0, 3);
            formGrid.SetColumnSpan(tagsWrapper, 2);

            var prefixTagsPanel = BuildPrefixTagsPanel();
            formGrid.Controls.Add(prefixTagsPanel, 0, 4);
            formGrid.SetColumnSpan(prefixTagsPanel, 2);

            _txtFeedbackComment = new Guna2TextBox
            {
                Dock = DockStyle.Top,
                Height = 64,
                Multiline = true,
                BorderRadius = 7,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FocusedState = { BorderColor = ColorTranslator.FromHtml("#0F766E") },
                PlaceholderText = "Share your experience (5–1,000 characters)...",
                MaxLength = 1000,
                Font = new Font("Segoe UI", 9.5f)
            };
            var commentWrapper = WrapField("Comment *", _txtFeedbackComment, 90);
            formGrid.Controls.Add(commentWrapper, 0, 5);
            formGrid.SetColumnSpan(commentWrapper, 2);

            // Optional Photo Attachment Row
            var photoAttachCard = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 66,
                FillColor = Color.White,
                BorderRadius = 8,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#E2E8F0"),
                Padding = new Padding(8, 6, 8, 6),
                Margin = new Padding(0, 2, 0, 6)
            };

            _picFeedbackThumb = new Guna2PictureBox
            {
                Location = new Point(8, 7),
                Size = new Size(68, 50),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderRadius = 6,
                FillColor = ColorTranslator.FromHtml("#F1F5F9")
            };

            _btnAttachFeedbackPhoto = new Guna2Button
            {
                Text = "Attach Photo (Optional)",
                Location = new Point(86, 16),
                Size = new Size(165, 32),
                BorderRadius = 7,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#0F766E"),
                FillColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#0F766E"),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnAttachFeedbackPhoto.Click += BtnAttachFeedbackPhoto_Click;

            _btnClearFeedbackPhoto = new Guna2Button
            {
                Text = "Remove",
                Location = new Point(259, 16),
                Size = new Size(82, 32),
                BorderRadius = 7,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FillColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#64748B"),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false
            };
            _btnClearFeedbackPhoto.Click += (_, _) =>
            {
                _selectedFeedbackImagePath = null;
                LoadFeedbackThumbSafely(null);
            };

            photoAttachCard.Controls.AddRange(new Control[]
            {
                _picFeedbackThumb, _btnAttachFeedbackPhoto, _btnClearFeedbackPhoto
            });
            formGrid.Controls.Add(photoAttachCard, 0, 6);
            formGrid.SetColumnSpan(photoAttachCard, 2);

            var feedbackBtnBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 4, 0, 0)
            };

            _btnSubmitFeedback = new Guna2Button
            {
                Text = "Submit Feedback",
                Size = new Size(150, 35),
                BorderRadius = 10,
                FillColor = ColorTranslator.FromHtml("#0F766E"),
                HoverState = { FillColor = ColorTranslator.FromHtml("#115E59") },
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnSubmitFeedback.Click += BtnSubmitFeedback_Click;

            _btnCancelFeedbackEdit = new Guna2Button
            {
                Text = "Cancel Edit",
                Size = new Size(112, 38),
                BorderRadius = 10,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FillColor = Color.White,
                HoverState = { FillColor = ColorTranslator.FromHtml("#F1F5F9") },
                ForeColor = ColorTranslator.FromHtml("#334155"),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false
            };
            _btnCancelFeedbackEdit.Click += (_, _) => ResetFeedbackForm();

            feedbackBtnBar.Controls.AddRange(new Control[] { _btnSubmitFeedback, _btnCancelFeedbackEdit });
            formGrid.Controls.Add(feedbackBtnBar, 0, 7);
            formGrid.SetColumnSpan(feedbackBtnBar, 2);

            submitCard.Controls.Add(formGrid);
            container.Controls.Add(submitCard, 0, 4);

            return container;
        }

        private Control BuildPrefixTagsPanel()
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(0, 0, 0, 6)
            };

            string[] prefixTags =
            {
                "Great View", "Well-Maintained", "Peaceful", "Crowded", "Instagrammable",
                "Budget-Friendly", "Overpriced", "Easy Access", "Difficult Trail",
                "Family-Friendly", "Kid-Friendly", "Romantic", "Solo-Friendly", "Barkada",
                "Friendly Staff", "Secure", "Needs Maintenance", "Limited Food"
            };

            foreach (string tag in prefixTags)
            {
                var tagButton = new Guna2Button
                {
                    Text = $"+ {tag}",
                    BorderRadius = 15,
                    BorderThickness = 1,
                    BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                    FillColor = ColorTranslator.FromHtml("#F8FAFC"),
                    HoverState =
                    {
                        FillColor = ColorTranslator.FromHtml("#CCFBF1"),
                        ForeColor = ColorTranslator.FromHtml("#0F766E")
                    },
                    ForeColor = ColorTranslator.FromHtml("#334155"),
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Margin = new Padding(0, 0, 6, 6),
                    Cursor = Cursors.Hand,
                    Tag = tag
                };
                tagButton.Size = new Size(TextRenderer.MeasureText(tagButton.Text, tagButton.Font).Width + 24, 30);
                tagButton.Click += (_, _) => ToggleFeedbackTag(tag);
                _feedbackTagButtons.Add(tagButton);
                panel.Controls.Add(tagButton);
            }

            SyncFeedbackTagButtons();
            return panel;
        }

        private void ToggleFeedbackTag(string tag)
        {
            var existing = Regex.Split(_txtFeedbackTags.Text, ",")
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .ToList();

            if (existing.RemoveAll(t => string.Equals(t, tag, StringComparison.OrdinalIgnoreCase)) == 0)
                existing.Add(tag);

            _txtFeedbackTags.Text = string.Join(", ", existing);
        }

        private void SyncFeedbackTagButtons()
        {
            var selectedTags = Regex.Split(_txtFeedbackTags.Text, ",")
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var button in _feedbackTagButtons)
            {
                var tag = (string)button.Tag!;
                bool selected = selectedTags.Contains(tag);
                button.Text = $"{(selected ? "✓" : "+")} {tag}";
                button.Size = new Size(TextRenderer.MeasureText(button.Text, button.Font).Width + 24, button.Height);
                button.FillColor = selected
                    ? ColorTranslator.FromHtml("#0F766E")
                    : ColorTranslator.FromHtml("#F8FAFC");
                button.BorderColor = selected
                    ? ColorTranslator.FromHtml("#0F766E")
                    : ColorTranslator.FromHtml("#CBD5E1");
                button.ForeColor = selected ? Color.White : ColorTranslator.FromHtml("#334155");
                button.HoverState.FillColor = selected
                    ? ColorTranslator.FromHtml("#115E59")
                    : ColorTranslator.FromHtml("#CCFBF1");
                button.HoverState.ForeColor = selected
                    ? Color.White
                    : ColorTranslator.FromHtml("#0F766E");
            }
        }

        private void SetSelectedRating(int rating)
        {
            _selectedRating = Math.Clamp(rating, 1, 5);
            for (int i = 0; i < 5; i++)
            {
                bool filled = i < _selectedRating;
                _starButtons[i].Text = filled ? "★" : "☆";
                _starButtons[i].ForeColor = filled
                    ? ColorTranslator.FromHtml("#D97706")
                    : ColorTranslator.FromHtml("#94A3B8");
            }
            _lblRatingStarsPreview.Text = $"{_selectedRating}/5";
        }

        private static Guna2TextBox CreateFormTextBox(string placeholder, int maxLength)
        {
            return new Guna2TextBox
            {
                Dock = DockStyle.Top,
                Height = 36,
                BorderRadius = 7,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FocusedState = { BorderColor = ColorTranslator.FromHtml("#0F766E") },
                PlaceholderText = placeholder,
                MaxLength = maxLength,
                Font = new Font("Segoe UI", 9.5f)
            };
        }

        private static Panel WrapField(string labelText, Control inputControl, int height = 64)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Top,
                Height = height,
                Padding = new Padding(0, 0, 8, 4)
            };
            var label = new Label
            {
                Text = labelText,
                Dock = DockStyle.Top,
                Height = 20,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#334155")
            };
            panel.Controls.Add(inputControl);
            panel.Controls.Add(label);
            return panel;
        }

        private static void StyleGrid(Guna2DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#0F766E");
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#0F766E");
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ThemeStyle.HeaderStyle.BackColor = ColorTranslator.FromHtml("#0F766E");
            grid.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            grid.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grid.ThemeStyle.HeaderStyle.Height = 36;
            grid.ThemeStyle.RowsStyle.BackColor = Color.White;
            grid.ThemeStyle.RowsStyle.ForeColor = ColorTranslator.FromHtml("#1E293B");
            grid.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9.5f);
            grid.ThemeStyle.RowsStyle.SelectionBackColor = ColorTranslator.FromHtml("#CCFBF1");
            grid.ThemeStyle.RowsStyle.SelectionForeColor = ColorTranslator.FromHtml("#0F172A");
            grid.ThemeStyle.AlternatingRowsStyle.BackColor = ColorTranslator.FromHtml("#F8FAFC");
        }

        private void DgvDestinations_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string colName = _dgvDestinations.Columns[e.ColumnIndex].Name;
            string text = e.Value?.ToString() ?? string.Empty;

            switch (colName)
            {
                case "Destination":
                    e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                    e.CellStyle.ForeColor = ColorTranslator.FromHtml("#0F172A");
                    break;

                case "Location":
                    e.CellStyle.ForeColor = ColorTranslator.FromHtml("#475569");
                    break;

                case "EntryFee":
                    if (string.Equals(text, "Free", StringComparison.OrdinalIgnoreCase))
                    {
                        e.CellStyle.Font = new Font("Segoe UI", 9.2f, FontStyle.Bold);
                        e.CellStyle.ForeColor = ColorTranslator.FromHtml("#059669");
                        e.CellStyle.SelectionForeColor = ColorTranslator.FromHtml("#059669");
                    }
                    else
                    {
                        e.CellStyle.Font = new Font("Segoe UI", 9.2f, FontStyle.Bold);
                        e.CellStyle.ForeColor = ColorTranslator.FromHtml("#1E293B");
                        e.CellStyle.SelectionForeColor = ColorTranslator.FromHtml("#0F172A");
                    }
                    break;

                case "Rating":
                    if (string.Equals(text, "No reviews", StringComparison.OrdinalIgnoreCase))
                    {
                        e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Italic);
                        e.CellStyle.ForeColor = ColorTranslator.FromHtml("#94A3B8");
                    }
                    break;
            }
        }

        private void DgvDestinations_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string colName = _dgvDestinations.Columns[e.ColumnIndex].Name;
            if (colName != "Category" && colName != "Status" && colName != "Rating")
                return;

            string text = e.FormattedValue?.ToString() ?? string.Empty;
            bool isSelected = (e.State & DataGridViewElementStates.Selected) != 0;

            if (colName == "Rating")
            {
                if (string.Equals(text, "No reviews", StringComparison.OrdinalIgnoreCase))
                    return;

                e.PaintBackground(e.CellBounds, true);

                var item = _dgvDestinations.Rows[e.RowIndex].DataBoundItem as DestinationDisplayItem;
                double avg = item?.AverageRating ?? 0;
                Color scoreColor = avg >= 4.0
                    ? ColorTranslator.FromHtml("#D97706")
                    : avg >= 2.5
                        ? ColorTranslator.FromHtml("#EA580C")
                        : ColorTranslator.FromHtml("#DC2626");

                int parenIdx = text.IndexOf('(');
                string scorePart = parenIdx > 0 ? text[..parenIdx].TrimEnd() : text;
                string countPart = parenIdx > 0 ? " " + text[parenIdx..] : string.Empty;

                using var boldFont = new Font("Segoe UI", 9.2f, FontStyle.Bold);
                using var regularFont = new Font("Segoe UI", 8.8f, FontStyle.Regular);
                var scoreSize = TextRenderer.MeasureText(e.Graphics!, scorePart, boldFont, Size.Empty, TextFormatFlags.NoPadding);
                var countSize = string.IsNullOrEmpty(countPart)
                    ? Size.Empty
                    : TextRenderer.MeasureText(e.Graphics!, countPart, regularFont, Size.Empty, TextFormatFlags.NoPadding);
                int totalWidth = scoreSize.Width + (string.IsNullOrEmpty(countPart) ? 0 : 2 + countSize.Width);
                int y = e.CellBounds.Top + (e.CellBounds.Height - scoreSize.Height) / 2;
                int x = e.CellBounds.Left + Math.Max(4, (e.CellBounds.Width - totalWidth) / 2);

                TextRenderer.DrawText(e.Graphics!, scorePart, boldFont, new Point(x, y), scoreColor, TextFormatFlags.NoPadding);
                if (!string.IsNullOrEmpty(countPart))
                {
                    var countColor = isSelected ? ColorTranslator.FromHtml("#334155") : ColorTranslator.FromHtml("#64748B");
                    TextRenderer.DrawText(e.Graphics!, countPart, regularFont, new Point(x + scoreSize.Width + 2, y + 1), countColor, TextFormatFlags.NoPadding);
                }

                e.Handled = true;
                return;
            }

            e.PaintBackground(e.CellBounds, true);

            Color pillBack;
            Color pillFore;
            string pillText = text;

            if (colName == "Status")
            {
                bool isOpen = string.Equals(text, "Open Now", StringComparison.OrdinalIgnoreCase);
                pillBack = isOpen ? ColorTranslator.FromHtml("#DCFCE7") : ColorTranslator.FromHtml("#FEE2E2");
                pillFore = isOpen ? ColorTranslator.FromHtml("#15803D") : ColorTranslator.FromHtml("#B91C1C");
                pillText = isOpen ? "● Open Now" : "● Closed";
            }
            else
            {
                (pillBack, pillFore) = GetCategoryBadgeColors(text);
            }

            using var badgeFont = new Font("Segoe UI", 8.2f, FontStyle.Bold);
            var textSize = TextRenderer.MeasureText(e.Graphics!, pillText, badgeFont, Size.Empty, TextFormatFlags.NoPadding);
            int pillW = Math.Min(e.CellBounds.Width - 10, textSize.Width + 16);
            int pillH = 24;
            int pillX = e.CellBounds.Left + Math.Max(4, (e.CellBounds.Width - pillW) / 2);
            int pillY = e.CellBounds.Top + (e.CellBounds.Height - pillH) / 2;
            var pillRect = new Rectangle(pillX, pillY, pillW, pillH);

            e.Graphics!.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var path = CreateRoundedRectPath(pillRect, 12);
            using var brush = new SolidBrush(pillBack);
            e.Graphics.FillPath(brush, path);

            TextRenderer.DrawText(
                e.Graphics,
                pillText,
                badgeFont,
                pillRect,
                pillFore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            e.Handled = true;
        }

        private static (Color Back, Color Fore) GetCategoryBadgeColors(string category)
        {
            if (category.Contains("City", StringComparison.OrdinalIgnoreCase) ||
                category.Contains("Urban", StringComparison.OrdinalIgnoreCase))
                return (ColorTranslator.FromHtml("#DBEAFE"), ColorTranslator.FromHtml("#1D4ED8"));

            if (category.Contains("Park", StringComparison.OrdinalIgnoreCase))
                return (ColorTranslator.FromHtml("#DCFCE7"), ColorTranslator.FromHtml("#15803D"));

            if (category.Contains("Beach", StringComparison.OrdinalIgnoreCase) ||
                category.Contains("Island", StringComparison.OrdinalIgnoreCase))
                return (ColorTranslator.FromHtml("#CFFAFE"), ColorTranslator.FromHtml("#0E7490"));

            if (category.Contains("Heritage", StringComparison.OrdinalIgnoreCase) ||
                category.Contains("Historical", StringComparison.OrdinalIgnoreCase))
                return (ColorTranslator.FromHtml("#FEF3C7"), ColorTranslator.FromHtml("#B45309"));

            if (category.Contains("Waterfall", StringComparison.OrdinalIgnoreCase) ||
                category.Contains("River", StringComparison.OrdinalIgnoreCase))
                return (ColorTranslator.FromHtml("#E0E7FF"), ColorTranslator.FromHtml("#4338CA"));

            if (category.Contains("Mountain", StringComparison.OrdinalIgnoreCase) ||
                category.Contains("Highland", StringComparison.OrdinalIgnoreCase))
                return (ColorTranslator.FromHtml("#D1FAE5"), ColorTranslator.FromHtml("#047857"));

            return (ColorTranslator.FromHtml("#F1F5F9"), ColorTranslator.FromHtml("#475569"));
        }

        private static System.Drawing.Drawing2D.GraphicsPath CreateRoundedRectPath(Rectangle rect, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void ApplyRoleBasedAccess()
        {
            bool isAdmin = _currentUser.IsAdmin;

            _adminDetailHost.Visible = isAdmin;
            _visitorDetailCard.Visible = !isAdmin;

            _btnBrowsePhoto.Visible = isAdmin;
            _btnClearPhoto.Visible = isAdmin;
            _btnExportCsv.Visible = isAdmin;
            _btnExportPdf.Visible = isAdmin;
            _btnFlagFeedback.Visible = isAdmin;
            _btnHideFeedback.Visible = isAdmin;
            _btnReplyFeedback.Visible = isAdmin;
            if (_btnEditFeedback.Parent is Panel modBar && modBar.Parent is Panel modBarHost)
                CenterFeedbackActionButtons(modBarHost, modBar);
            if (_dgvFeedback.Columns["Status"] is not null)
                _dgvFeedback.Columns["Status"].Visible = isAdmin;
        }

        private void CenterFeedbackActionButtons(Panel host, Panel bar)
        {
            const int gap = 10;
            var buttons = new[]
            {
                _btnEditFeedback, _btnDeleteFeedback, _btnFlagFeedback, _btnHideFeedback, _btnReplyFeedback
            };

            int x = 0;
            int visibleCount = 0;
            foreach (var btn in buttons)
            {
                if (!btn.Visible)
                    continue;
                if (visibleCount > 0)
                    x += gap;
                btn.Location = new Point(x, 0);
                x += btn.Width;
                visibleCount++;
            }

            bar.Width = Math.Max(0, x);
            bar.Top = Math.Max(0, (host.ClientSize.Height - bar.Height) / 2);
            bar.Left = Math.Max(0, (host.ClientSize.Width - bar.Width) / 2);
        }

        private async Task LoadAllDataAsync()
        {
            if (_isLoading)
                return;

            SetBusy(true, "Loading destinations and visitor reviews...");
            try
            {
                var destinations = await _destinationRepo.GetAllActiveAsync();
                await _feedbackRepo.SeedSampleFeedbackIfEmptyAsync(destinations);
                var allFeedback = await _feedbackRepo.GetAllAsync();
                var visibleFeedback = _currentUser.IsAdmin
                    ? allFeedback
                    : allFeedback.Where(f => string.Equals(f.Status, "Visible", StringComparison.OrdinalIgnoreCase)).ToList();

                (_allDestinations, _currentMetrics) = RatingService.Combine(destinations, visibleFeedback);
                UpdateKpiCards();
                ApplyFilters();

                _lblStatusBanner.Text = $"Connected • {_allDestinations.Count} destinations, {allFeedback.Count} reviews";
            }
            catch (MySqlException ex)
            {
                _lblStatusBanner.Text = "MySQL offline";
                ShowGunaError("MySQL Error", $"MySQL error while loading destinations:\n{ex.Message}");
            }
            catch (Exception ex) when (ex is MongoException || ex is TimeoutException)
            {
                _lblStatusBanner.Text = "MongoDB offline — ratings unavailable";
                ShowGunaError("MongoDB Error", $"MongoDB error while loading visitor feedback:\n{ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void UpdateKpiCards()
        {
            _lblKpiDestinations.Text = _currentMetrics.TotalDestinations.ToString();
            _lblKpiFeedback.Text = _currentMetrics.TotalFeedbackCount.ToString();
            _lblKpiAvgRating.Text = $"{_currentMetrics.OverallAverageRating:F1} ★";
            _lblKpiTopRated.Text = _currentMetrics.TopRatedDestinationScore > 0
                ? $"{_currentMetrics.TopRatedDestinationName} ({_currentMetrics.TopRatedDestinationScore:F1} ★)"
                : "No ratings yet";
            _lblKpiTopSub.Text = $"{_currentMetrics.FreeDestinationsCount} free-entry destinations";
        }

        private Panel BuildPaginationBar()
        {
            var bar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                BackColor = ColorTranslator.FromHtml("#F8FAFC"),
                Padding = new Padding(8, 6, 8, 6)
            };
            bar.Paint += (_, e) =>
            {
                using var pen = new Pen(ColorTranslator.FromHtml("#E2E8F0"), 1);
                e.Graphics.DrawLine(pen, 0, 0, bar.Width, 0);
            };

            _btnPrevPage = new Guna2Button
            {
                Text = "Previous",
                Size = new Size(88, 30),
                BorderRadius = 6,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FillColor = Color.White,
                HoverState = { FillColor = ColorTranslator.FromHtml("#F1F5F9") },
                ForeColor = ColorTranslator.FromHtml("#0D7377"),
                DisabledState =
                {
                    FillColor = ColorTranslator.FromHtml("#F1F5F9"),
                    ForeColor = ColorTranslator.FromHtml("#94A3B8"),
                    BorderColor = ColorTranslator.FromHtml("#E2E8F0")
                },
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            _btnPrevPage.Click += (_, _) =>
            {
                if (_currentPage > 1)
                {
                    _currentPage--;
                    BindDestinationsPage();
                }
            };

            _btnNextPage = new Guna2Button
            {
                Text = "Next",
                Size = new Size(72, 30),
                BorderRadius = 6,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FillColor = Color.White,
                HoverState = { FillColor = ColorTranslator.FromHtml("#F1F5F9") },
                ForeColor = ColorTranslator.FromHtml("#0D7377"),
                DisabledState =
                {
                    FillColor = ColorTranslator.FromHtml("#F1F5F9"),
                    ForeColor = ColorTranslator.FromHtml("#94A3B8"),
                    BorderColor = ColorTranslator.FromHtml("#E2E8F0")
                },
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            _btnNextPage.Click += (_, _) =>
            {
                int totalPages = Math.Max(1, (int)Math.Ceiling(_filteredDestinations.Count / (double)_pageSize));
                if (_currentPage < totalPages)
                {
                    _currentPage++;
                    BindDestinationsPage();
                }
            };

            _cmbPageSize = new Guna2ComboBox
            {
                Size = new Size(92, 30),
                BorderRadius = 6,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = ColorTranslator.FromHtml("#334155")
            };
            _cmbPageSize.Items.AddRange(new object[] { "10 / page", "20 / page", "50 / page" });
            _cmbPageSize.SelectedIndex = 0;
            _cmbPageSize.SelectedIndexChanged += (_, _) =>
            {
                _pageSize = _cmbPageSize.SelectedIndex switch
                {
                    1 => 20,
                    2 => 50,
                    _ => 10
                };
                _currentPage = 1;
                BindDestinationsPage();
            };

            _lblPageInfo = new Label
            {
                Text = "Page 1 of 1 • Showing 0–0 of 0",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#334155"),
                BackColor = Color.Transparent
            };

            bar.Controls.AddRange(new Control[] { _btnPrevPage, _lblPageInfo, _btnNextPage, _cmbPageSize });
            bar.Resize += (_, _) =>
            {
                int y = Math.Max(4, (bar.Height - 30) / 2);
                _btnPrevPage.Location = new Point(8, y);

                int right = bar.Width - 8;
                _cmbPageSize.Location = new Point(right - _cmbPageSize.Width, y);
                right = _cmbPageSize.Left - 8;

                _btnNextPage.Location = new Point(right - _btnNextPage.Width, y);

                int infoLeft = _btnPrevPage.Right + 8;
                int infoWidth = Math.Max(60, _btnNextPage.Left - 8 - infoLeft);
                _lblPageInfo.SetBounds(infoLeft, y, infoWidth, 30);
            };

            return bar;
        }

        private void ApplyFilters()
        {
            string query = _txtSearch.Text.Trim();
            string selectedCategory = _cmbCategoryFilter.SelectedItem?.ToString() ?? "All Categories";
            double minRating = _cmbMinRatingFilter.SelectedIndex switch
            {
                1 => 4.0,
                2 => 3.0,
                3 => 2.0,
                4 => 1.0,
                _ => 0.0
            };

            decimal? maxBudget = _cmbBudgetFilter.SelectedIndex switch
            {
                1 => 0m,
                2 => 50m,
                3 => 100m,
                4 => 200m,
                _ => null
            };

            _filteredDestinations = _allDestinations.Where(d =>
            {
                bool matchesQuery = string.IsNullOrEmpty(query) ||
                    d.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    d.Location.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    d.Category.Contains(query, StringComparison.OrdinalIgnoreCase);

                bool matchesCategory = selectedCategory == "All Categories" ||
                    string.Equals(d.Category, selectedCategory, StringComparison.OrdinalIgnoreCase);

                bool matchesRating = minRating <= 0.0 || d.AverageRating >= minRating;

                bool matchesBudget = !maxBudget.HasValue || d.EntryFee <= maxBudget.Value;

                return matchesQuery && matchesCategory && matchesRating && matchesBudget;
            }).ToList();

            ApplySortToFilteredDestinations();
            _currentPage = 1;
            BindDestinationsPage();
        }

        private void DgvDestinations_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.ColumnIndex >= _dgvDestinations.Columns.Count)
                return;

            string colName = _dgvDestinations.Columns[e.ColumnIndex].Name;
            if (string.Equals(_sortColumnName, colName, StringComparison.Ordinal))
            {
                _sortAscending = !_sortAscending;
            }
            else
            {
                _sortColumnName = colName;
                _sortAscending = true;
            }

            ApplySortToFilteredDestinations();
            _currentPage = 1;
            BindDestinationsPage();
        }

        private void ApplySortToFilteredDestinations()
        {
            if (string.IsNullOrEmpty(_sortColumnName) || _filteredDestinations.Count <= 1)
                return;

            Func<DestinationDisplayItem, object> keySelector = _sortColumnName switch
            {
                "Destination" => d => d.Name,
                "Category" => d => d.Category,
                "Location" => d => d.Location,
                "EntryFee" => d => d.EntryFee,
                "Status" => d => d.IsOpenNow() ? 1 : 0,
                "Rating" => d => d.AverageRating,
                _ => d => d.Name
            };

            _filteredDestinations = _sortAscending
                ? _filteredDestinations.OrderBy(keySelector).ToList()
                : _filteredDestinations.OrderByDescending(keySelector).ToList();

            foreach (DataGridViewColumn col in _dgvDestinations.Columns)
            {
                col.HeaderCell.SortGlyphDirection = string.Equals(col.Name, _sortColumnName, StringComparison.Ordinal)
                    ? (_sortAscending ? SortOrder.Ascending : SortOrder.Descending)
                    : SortOrder.None;
            }
        }

        private void BindDestinationsPage()
        {
            int totalCount = _filteredDestinations.Count;
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)_pageSize));
            _currentPage = Math.Clamp(_currentPage, 1, totalPages);

            var pageItems = _filteredDestinations
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            int? previousId = GetSelectedDestination()?.DestinationId;

            _dgvDestinations.DataSource = null;
            _dgvDestinations.DataSource = pageItems;

            _btnPrevPage.Enabled = _currentPage > 1;
            _btnNextPage.Enabled = _currentPage < totalPages;

            int startItem = totalCount == 0 ? 0 : ((_currentPage - 1) * _pageSize) + 1;
            int endItem = totalCount == 0 ? 0 : Math.Min(_currentPage * _pageSize, totalCount);
            _lblPageInfo.Text = $"Page {_currentPage} of {totalPages} • Showing {startItem}–{endItem} of {totalCount}";

            if (pageItems.Count > 0)
            {
                _lblNoSearchFound.Visible = false;
                int rowIndex = previousId.HasValue
                    ? pageItems.FindIndex(d => d.DestinationId == previousId.Value)
                    : 0;
                if (rowIndex < 0) rowIndex = 0;
                _dgvDestinations.ClearSelection();
                _dgvDestinations.Rows[rowIndex].Selected = true;
            }
            else
            {
                _lblNoSearchFound.Visible = true;
                ClearDestinationEditor();
                _dgvFeedback.DataSource = null;
                _lblFeedbackDestHeader.Text = "No destinations match the current filters";
            }
        }

        private DestinationDisplayItem? GetSelectedDestination()
        {
            if (_dgvDestinations.SelectedRows.Count == 0)
                return null;
            return _dgvDestinations.SelectedRows[0].DataBoundItem as DestinationDisplayItem;
        }

        private async void DgvDestinations_SelectionChanged(object? sender, EventArgs e)
        {
            var selected = GetSelectedDestination();
            if (selected is null)
                return;

            if (_editingDestinationId != selected.DestinationId && !ConfirmDiscardUnsavedChanges())
                return;

            PopulateDestinationEditor(selected);
            await LoadFeedbackForDestinationAsync(selected);
        }

        private void PopulateDestinationEditor(DestinationDisplayItem item)
        {
            _suppressDirtyTracking = true;
            _errorProvider.Clear();
            _editingDestinationId = item.DestinationId;
            _selectedImagePath = item.ImagePath;

            bool isOpen = item.IsOpenNow();
            _lblDetailRatingBadge.Text = item.ReviewCount > 0
                ? $"{item.AverageRating:F1} ★ ({item.ReviewCount} reviews)"
                : "No reviews yet";
            LoadImageSafely(item.ImagePath);

            // Admin fields
            _txtDestName.Text = item.Name;
            _cmbDestCategory.SelectedItem = Categories.FirstOrDefault(
                c => c.Equals(item.Category, StringComparison.OrdinalIgnoreCase)) ?? Categories[0];
            _txtDestLocation.Text = item.Location;
            _numEntryFee.Value = Math.Clamp(item.EntryFee, _numEntryFee.Minimum, _numEntryFee.Maximum);
            ParseOperatingHours(item.OpeningHours);
            SetOperatingDays(item.OperatingDays);
            _txtDescription.Text = item.Description ?? string.Empty;

            // Visitor read-only card
            _lblViewName.Text = item.Name;
            _lblViewCategory.Text = item.Category.ToUpperInvariant();
            _lblViewStatusPill.Text = isOpen ? "Open Now" : "Closed";
            _lblViewStatusPill.BackColor = ColorTranslator.FromHtml(isOpen ? "#DCFCE7" : "#FEE2E2");
            _lblViewStatusPill.ForeColor = ColorTranslator.FromHtml(isOpen ? "#15803D" : "#B91C1C");

            _lblViewLocation.Text = item.Location;
            _lblViewFee.Text = item.EntryFeeDisplay;
            _lblViewFee.ForeColor = item.EntryFee == 0
                ? ColorTranslator.FromHtml("#0F766E")
                : ColorTranslator.FromHtml("#0F172A");
            _lblViewHours.Text = string.IsNullOrWhiteSpace(item.OpeningHours)
                ? "—"
                : item.OpeningHours.Replace("-", "–");
            UpdateViewDayPills(item.OperatingDays);
            _lblViewDescription.Text = string.IsNullOrWhiteSpace(item.Description)
                ? "No description provided."
                : item.Description;
            _hasUnsavedDestChanges = false;
            _suppressDirtyTracking = false;
        }

        private void UpdateViewDayPills(string? operatingDays)
        {
            var active = DestinationDisplayItem.ParseOperatingDays(operatingDays);
            DayOfWeek[] order =
            {
                DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
            };

            for (int i = 0; i < order.Length; i++)
            {
                bool isOpenDay = active.Contains(order[i]);
                _viewDayPills[i].BackColor = isOpenDay
                    ? ColorTranslator.FromHtml("#CCFBF1")
                    : ColorTranslator.FromHtml("#F1F5F9");
                _viewDayPills[i].ForeColor = isOpenDay
                    ? ColorTranslator.FromHtml("#0F766E")
                    : ColorTranslator.FromHtml("#94A3B8");
                _viewDayPills[i].Font = new Font("Segoe UI", 8f, isOpenDay ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void ParseOperatingHours(string hours)
        {
            var parts = hours.Split('-', StringSplitOptions.TrimEntries);
            if (parts.Length == 2 &&
                DateTime.TryParse(parts[0], CultureInfo.InvariantCulture, DateTimeStyles.None, out var open) &&
                DateTime.TryParse(parts[1], CultureInfo.InvariantCulture, DateTimeStyles.None, out var close))
            {
                _dtpOpenTime.Value = DateTime.Today.Add(open.TimeOfDay);
                _dtpCloseTime.Value = DateTime.Today.Add(close.TimeOfDay);
            }
            else
            {
                _dtpOpenTime.Value = DateTime.Today.AddHours(6);
                _dtpCloseTime.Value = DateTime.Today.AddHours(18);
            }
        }

        private void ClearDestinationEditor()
        {
            _suppressDirtyTracking = true;
            _errorProvider.Clear();
            _editingDestinationId = null;
            _txtDestName.Clear();
            _cmbDestCategory.SelectedIndex = 0;
            _txtDestLocation.Clear();
            _numEntryFee.Value = 0m;
            _dtpOpenTime.Value = DateTime.Today.AddHours(6);
            _dtpCloseTime.Value = DateTime.Today.AddHours(18);
            SetOperatingDays("Mon,Tue,Wed,Thu,Fri,Sat,Sun");
            _txtDescription.Clear();
            _selectedImagePath = null;
            _lblDetailRatingBadge.Text = "New Destination";
            DrawPlaceholderImage();
            _hasUnsavedDestChanges = false;
            _suppressDirtyTracking = false;
        }

        private void MarkDestinationDirty()
        {
            if (!_suppressDirtyTracking && _currentUser.IsAdmin)
                _hasUnsavedDestChanges = true;
        }

        private bool ConfirmDiscardUnsavedChanges()
        {
            if (!_hasUnsavedDestChanges || !_currentUser.IsAdmin)
                return true;

            if (ConfirmGunaDialog("Unsaved Changes",
                "You have unsaved changes in Destination Details. Discard them?"))
            {
                _hasUnsavedDestChanges = false;
                return true;
            }
            return false;
        }

        private string BuildGoogleMapsUrl()
        {
            string name = _currentUser.IsAdmin ? _txtDestName.Text.Trim() : _lblViewName.Text.Trim();
            string location = _currentUser.IsAdmin
                ? _txtDestLocation.Text.Trim()
                : GetSelectedDestination()?.Location ?? string.Empty;

            string query = $"{name} {location}".Trim();
            if (string.IsNullOrWhiteSpace(query) || query == "Select a destination")
                return string.Empty;

            return $"https://www.google.com/maps/search/?api=1&query={Uri.EscapeDataString(query)}";
        }

        private void BtnCopyMapsLink_Click(object? sender, EventArgs e)
        {
            string url = BuildGoogleMapsUrl();
            if (string.IsNullOrEmpty(url))
            {
                ToastForm.ShowToast("Google Maps", "Select or enter a destination and location first.", ToastType.Warning);
                return;
            }

            Clipboard.SetText(url);
            ToastForm.ShowToast("Link Copied", "Google Maps link copied to clipboard.", ToastType.Success);
        }

        private void BtnOpenMaps_Click(object? sender, EventArgs e)
        {
            string name = _currentUser.IsAdmin ? _txtDestName.Text.Trim() : _lblViewName.Text.Trim();
            string location = _currentUser.IsAdmin
                ? _txtDestLocation.Text.Trim()
                : GetSelectedDestination()?.Location ?? string.Empty;

            string query = $"{name} {location}".Trim();
            if (string.IsNullOrWhiteSpace(query) || query == "Select a destination")
            {
                ToastForm.ShowToast("Google Maps", "Select or enter a destination and location first.", ToastType.Warning);
                return;
            }

            string url = $"https://www.google.com/maps/search/?api=1&query={Uri.EscapeDataString(query)}";
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }

        private async Task LoadFeedbackForDestinationAsync(DestinationDisplayItem destination)
        {
            _lblFeedbackDestHeader.Text = $"Reviews for {destination.Name} ({destination.RatingDisplay})";
            try
            {
                var all = await _feedbackRepo.GetByDestinationIdAsync(destination.DestinationId);
                _currentDestinationFeedback = _currentUser.IsAdmin
                    ? all
                    : all.Where(f => string.Equals(f.Status, "Visible", StringComparison.OrdinalIgnoreCase)).ToList();

                int[] counts = new int[6];
                foreach (var f in _currentDestinationFeedback)
                    counts[Math.Clamp(f.Rating, 1, 5)]++;

                _lblRatingBreakdown.Text = _currentDestinationFeedback.Count > 0
                    ? $"5★:{counts[5]}  4★:{counts[4]}  3★:{counts[3]}  2★:{counts[2]}  1★:{counts[1]}"
                    : "No reviews yet";

                ApplyFeedbackFilters();
            }
            catch (Exception ex)
            {
                _currentDestinationFeedback = new List<VisitorFeedback>();
                _dgvFeedback.DataSource = null;
                _lblRatingBreakdown.Text = "Unavailable";
                _lblFeedbackDestHeader.Text = $"Unable to load reviews for {destination.Name}: {ex.Message}";
            }
        }

        private void ApplyFeedbackFilters()
        {
            int? starFilter = _cmbFeedbackRatingFilter.SelectedIndex switch
            {
                1 => 5,
                2 => 4,
                3 => 3,
                4 => 2,
                5 => 1,
                _ => null
            };

            IEnumerable<VisitorFeedback> query = _currentDestinationFeedback;
            if (starFilter.HasValue)
                query = query.Where(f => f.Rating == starFilter.Value);

            query = _cmbFeedbackSort.SelectedIndex switch
            {
                1 => query.OrderByDescending(f => f.Rating).ThenByDescending(f => f.CreatedAt),
                2 => query.OrderBy(f => f.Rating).ThenByDescending(f => f.CreatedAt),
                _ => query.OrderByDescending(f => f.CreatedAt)
            };

            _dgvFeedback.DataSource = null;
            _dgvFeedback.DataSource = query.ToList();
            _dgvFeedback.Invalidate();
            UpdateFeedbackActionButtons();
        }

        private void DgvFeedback_Paint(object? sender, PaintEventArgs e)
        {
            if (_dgvFeedback.Rows.Count > 0)
                return;

            int headerHeight = _dgvFeedback.ColumnHeadersVisible ? _dgvFeedback.ColumnHeadersHeight : 0;
            var bodyRect = new Rectangle(
                0,
                headerHeight,
                _dgvFeedback.ClientSize.Width,
                Math.Max(0, _dgvFeedback.ClientSize.Height - headerHeight));

            if (bodyRect.Height < 40 || bodyRect.Width < 100)
                return;

            bool noReviewsAtAll = _currentDestinationFeedback.Count == 0;
            string title = noReviewsAtAll
                ? "No reviews yet for this destination"
                : "No matching reviews found";
            string subtitle = noReviewsAtAll
                ? "Be the first to share your experience using the form below."
                : "Try selecting 'All Stars' to view all visitor feedback.";

            using var titleFont = new Font("Segoe UI", 11f, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            var titleSize = TextRenderer.MeasureText(e.Graphics, title, titleFont, bodyRect.Size, TextFormatFlags.WordBreak);
            var subSize = TextRenderer.MeasureText(e.Graphics, subtitle, subFont, bodyRect.Size, TextFormatFlags.WordBreak);
            int totalHeight = titleSize.Height + 6 + subSize.Height;
            int startY = bodyRect.Top + Math.Max(12, (bodyRect.Height - totalHeight) / 2);

            var titleRect = new Rectangle(bodyRect.Left + 16, startY, bodyRect.Width - 32, titleSize.Height + 4);
            var subRect = new Rectangle(bodyRect.Left + 16, startY + titleSize.Height + 6, bodyRect.Width - 32, subSize.Height + 4);

            TextRenderer.DrawText(e.Graphics, title, titleFont, titleRect, ColorTranslator.FromHtml("#475569"),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak);
            TextRenderer.DrawText(e.Graphics, subtitle, subFont, subRect, ColorTranslator.FromHtml("#94A3B8"),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak);
        }

        private async Task ModerateSelectedFeedbackAsync(string newStatus)
        {
            if (!_currentUser.IsAdmin || _dgvFeedback.SelectedRows.Count == 0 ||
                _dgvFeedback.SelectedRows[0].DataBoundItem is not VisitorFeedback feedback ||
                string.IsNullOrEmpty(feedback.Id))
                return;

            await _feedbackRepo.UpdateModerationAsync(feedback.Id, newStatus, feedback.AdminReply);
            var selected = GetSelectedDestination();
            if (selected is not null)
                await LoadFeedbackForDestinationAsync(selected);
            ToastForm.ShowToast("Moderation Updated", $"Review marked as {newStatus}.", ToastType.Info);
        }

        private async Task ToggleHideSelectedFeedbackAsync()
        {
            if (!_currentUser.IsAdmin || _dgvFeedback.SelectedRows.Count == 0 ||
                _dgvFeedback.SelectedRows[0].DataBoundItem is not VisitorFeedback feedback ||
                string.IsNullOrEmpty(feedback.Id))
                return;

            string nextStatus = string.Equals(feedback.Status, "Hidden", StringComparison.OrdinalIgnoreCase)
                ? "Visible"
                : "Hidden";
            await ModerateSelectedFeedbackAsync(nextStatus);
        }

        private async void BtnReplyFeedback_Click(object? sender, EventArgs e)
        {
            if (!_currentUser.IsAdmin || _dgvFeedback.SelectedRows.Count == 0 ||
                _dgvFeedback.SelectedRows[0].DataBoundItem is not VisitorFeedback feedback ||
                string.IsNullOrEmpty(feedback.Id))
                return;

            string? reply = PromptInput("Admin Reply", "Enter response to this visitor review:", feedback.AdminReply ?? string.Empty);
            if (reply is null)
                return;

            await _feedbackRepo.UpdateModerationAsync(feedback.Id, feedback.Status, reply);
            var selected = GetSelectedDestination();
            if (selected is not null)
                await LoadFeedbackForDestinationAsync(selected);
            ToastForm.ShowToast("Reply Saved", "Admin response updated.", ToastType.Success);
        }

        private static string? PromptInput(string title, string prompt, string defaultValue)
        {
            using var form = new Form
            {
                Text = title,
                Size = new Size(420, 180),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };
            var lbl = new Label { Text = prompt, Location = new Point(14, 14), AutoSize = true };
            var txt = new TextBox { Text = defaultValue, Location = new Point(14, 40), Width = 374 };
            var ok = new Button { Text = "Save", DialogResult = DialogResult.OK, Location = new Point(228, 86), Width = 75 };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(313, 86), Width = 75 };
            form.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
            form.AcceptButton = ok;
            form.CancelButton = cancel;
            return form.ShowDialog() == DialogResult.OK ? txt.Text : null;
        }

        private void UpdateFeedbackActionButtons()
        {
            if (_dgvFeedback.SelectedRows.Count == 0 ||
                _dgvFeedback.SelectedRows[0].DataBoundItem is not VisitorFeedback selected)
            {
                _btnEditFeedback.Enabled = false;
                _btnDeleteFeedback.Enabled = false;
                UpdateFeedbackDetailPreview(null);
                return;
            }

            bool isOwner = string.Equals(selected.VisitorUsername, _currentUser.Username, StringComparison.OrdinalIgnoreCase);
            _btnEditFeedback.Enabled = isOwner;
            _btnDeleteFeedback.Enabled = _currentUser.IsAdmin || isOwner;
            UpdateFeedbackDetailPreview(selected);
        }

        private void UpdateFeedbackDetailPreview(VisitorFeedback? selected)
        {
            if (selected is null)
            {
                _lblPreviewComment.Text = _dgvFeedback.Rows.Count == 0
                    ? "No feedback available to preview."
                    : "Select a review to preview full comment and admin reply.";
                _lblPreviewComment.ForeColor = ColorTranslator.FromHtml("#64748B");
                _lblPreviewReplyBadge.Visible = false;
                _lblPreviewReply.Visible = false;
                _lblPreviewReply.Text = string.Empty;
                _picPreviewPhoto.Image?.Dispose();
                _picPreviewPhoto.Image = null;
                _picPreviewPhoto.Visible = false;
                _previewPhotoPath = null;
                _previewPhotoVisitor = null;
                return;
            }

            _lblPreviewComment.Text = string.IsNullOrWhiteSpace(selected.Comment)
                ? "(No comment provided)"
                : selected.Comment;
            _lblPreviewComment.ForeColor = ColorTranslator.FromHtml("#0F172A");

            if (!string.IsNullOrWhiteSpace(selected.AdminReply))
            {
                _lblPreviewReplyBadge.Visible = true;
                _lblPreviewReply.Visible = true;
                _lblPreviewReply.Text = selected.AdminReply;
            }
            else
            {
                _lblPreviewReplyBadge.Visible = false;
                _lblPreviewReply.Visible = false;
                _lblPreviewReply.Text = string.Empty;
            }

            _picPreviewPhoto.Image?.Dispose();
            _picPreviewPhoto.Image = null;
            _previewPhotoPath = null;
            _previewPhotoVisitor = null;

            if (!string.IsNullOrWhiteSpace(selected.ImagePath) && File.Exists(selected.ImagePath))
            {
                try
                {
                    using var stream = new FileStream(selected.ImagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    using var img = Image.FromStream(stream);
                    _picPreviewPhoto.Image = new Bitmap(img);
                    _picPreviewPhoto.Visible = true;
                    _previewPhotoPath = selected.ImagePath;
                    _previewPhotoVisitor = selected.VisitorName;
                }
                catch
                {
                    _picPreviewPhoto.Visible = false;
                }
            }
            else
            {
                _picPreviewPhoto.Visible = false;
            }
        }

        private void DgvFeedback_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string colName = _dgvFeedback.Columns[e.ColumnIndex].Name;
            if (colName != "Comment" && colName != "AdminReply")
                return;

            if (_dgvFeedback.Rows[e.RowIndex].DataBoundItem is not VisitorFeedback feedback)
                return;

            string? text = colName == "Comment" ? feedback.Comment : feedback.AdminReply;
            if (!string.IsNullOrWhiteSpace(text))
                e.ToolTipText = text;
        }

        private void DgvFeedback_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || _dgvFeedback.Columns[e.ColumnIndex].Name != "Photo")
                return;

            if (_dgvFeedback.Rows[e.RowIndex].DataBoundItem is VisitorFeedback feedback &&
                !string.IsNullOrWhiteSpace(feedback.ImagePath) &&
                File.Exists(feedback.ImagePath))
            {
                return;
            }

            e.PaintBackground(e.CellBounds, true);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var brush = new SolidBrush(ColorTranslator.FromHtml("#64748B"));
            e.Graphics.DrawString("No photos", new Font("Segoe UI", 7.2f), brush, e.CellBounds, sf);
            e.Handled = true;
        }

        private void DgvFeedback_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || _dgvFeedback.Columns[e.ColumnIndex].Name != "Photo")
                return;

            if (_dgvFeedback.Rows[e.RowIndex].DataBoundItem is not VisitorFeedback feedback ||
                string.IsNullOrWhiteSpace(feedback.ImagePath) ||
                !File.Exists(feedback.ImagePath))
            {
                e.Value = GetNoPhotosThumbnail();
                return;
            }

            try
            {
                using var stream = new FileStream(feedback.ImagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var img = Image.FromStream(stream);
                e.Value = new Bitmap(img, new Size(44, 34));
            }
            catch
            {
                e.Value = GetNoPhotosThumbnail();
            }
        }

        private Image GetNoPhotosThumbnail()
        {
            if (_noPhotosThumb is not null)
                return _noPhotosThumb;

            var bmp = new Bitmap(52, 34);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.Transparent);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var brush = new SolidBrush(ColorTranslator.FromHtml("#64748B"));
            g.DrawString("No photos", new Font("Segoe UI", 7.2f), brush, new RectangleF(0, 0, 52, 34), sf);
            _noPhotosThumb = bmp;
            return _noPhotosThumb;
        }

        private void DgvFeedback_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || _dgvFeedback.Columns[e.ColumnIndex].Name != "Photo")
                return;

            if (_dgvFeedback.Rows[e.RowIndex].DataBoundItem is VisitorFeedback feedback &&
                !string.IsNullOrWhiteSpace(feedback.ImagePath) &&
                File.Exists(feedback.ImagePath))
            {
                ShowFeedbackPhotoPreview(feedback.ImagePath, feedback.VisitorName);
            }
        }

        private void ShowFeedbackPhotoPreview(string imagePath, string visitorName)
        {
            using var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var img = Image.FromStream(stream);
            using var preview = new Form
            {
                Text = $"Visitor Photo — {visitorName}",
                Size = new Size(720, 520),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.Black
            };
            preview.Controls.Add(new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = new Bitmap(img)
            });
            preview.ShowDialog(this);
        }

        private void BtnBrowsePhoto_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select Destination Photo",
                Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.webp"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                string ext = Path.GetExtension(dialog.FileName).ToLowerInvariant();
                if (!AllowedImageExtensions.Contains(ext))
                {
                    ToastForm.ShowToast("Invalid Image", "Please select a .jpg, .jpeg, .png, .bmp, or .webp file.", ToastType.Warning);
                    return;
                }

                Directory.CreateDirectory(DatabaseSettings.DestinationImagesFolder);
                string fileName = $"{Guid.NewGuid():N}{ext}";
                string targetPath = Path.Combine(DatabaseSettings.DestinationImagesFolder, fileName);
                File.Copy(dialog.FileName, targetPath, overwrite: true);

                _selectedImagePath = targetPath;
                LoadImageSafely(targetPath);
            }
            catch (Exception ex)
            {
                ShowGunaError("Image Error", $"Could not load selected image:\n{ex.Message}");
            }
        }

        private void LoadImageSafely(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
            {
                DrawPlaceholderImage();
                return;
            }

            string ext = Path.GetExtension(imagePath).ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(ext))
            {
                DrawPlaceholderImage();
                return;
            }

            try
            {
                using var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var img = Image.FromStream(stream);
                _picDestination.Image?.Dispose();
                _picDestination.Image = new Bitmap(img);
            }
            catch
            {
                DrawPlaceholderImage();
            }
        }

        private void DrawPlaceholderImage()
        {
            var bmp = new Bitmap(430, 230);
            using var g = Graphics.FromImage(bmp);
            g.Clear(ColorTranslator.FromHtml("#F1F5F9"));
            using var pen = new Pen(ColorTranslator.FromHtml("#CBD5E1"), 1);
            g.DrawRectangle(pen, 0, 0, 429, 229);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var brush = new SolidBrush(ColorTranslator.FromHtml("#64748B"));
            g.DrawString("No Photo Available", new Font("Segoe UI", 10f, FontStyle.Bold), brush,
                new RectangleF(0, 0, 430, 230), sf);

            _picDestination.Image?.Dispose();
            _picDestination.Image = bmp;
        }

        private bool ValidateDestinationInputs()
        {
            _errorProvider.Clear();
            bool valid = true;

            string name = _txtDestName.Text.Trim();
            if (name.Length < 2 || name.Length > 120 || IsLikelyGibberish(name))
            {
                _errorProvider.SetError(_txtDestName, "Enter a valid destination name (2–120 characters, no placeholder/gibberish).");
                valid = false;
            }

            string? category = _cmbDestCategory.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(category) || !Categories.Contains(category))
            {
                _errorProvider.SetError(_cmbDestCategory, "Select a valid category.");
                valid = false;
            }

            string location = _txtDestLocation.Text.Trim();
            if (location.Length < 2 || location.Length > 150 || IsLikelyGibberish(location))
            {
                _errorProvider.SetError(_txtDestLocation, "Enter a valid location (2–150 characters, no placeholder/gibberish).");
                valid = false;
            }

            if (_dtpCloseTime.Value.TimeOfDay <= _dtpOpenTime.Value.TimeOfDay)
            {
                _errorProvider.SetError(_dtpCloseTime, "Closing time must be later than opening time.");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(GetSelectedOperatingDays()))
            {
                _errorProvider.SetError(_operatingDaysPanel, "Select at least one operating day.");
                valid = false;
            }

            if (_numEntryFee.Value < 0m || _numEntryFee.Value > 999999.99m)
            {
                _errorProvider.SetError(_numEntryFee, "Entry fee must be between 0.00 and 999,999.99.");
                valid = false;
            }

            if (_txtDescription.Text.Length > 1000)
            {
                _errorProvider.SetError(_txtDescription, "Description cannot exceed 1,000 characters.");
                valid = false;
            }

            if (!string.IsNullOrWhiteSpace(_selectedImagePath))
            {
                string ext = Path.GetExtension(_selectedImagePath).ToLowerInvariant();
                if (!File.Exists(_selectedImagePath) || !AllowedImageExtensions.Contains(ext))
                {
                    _errorProvider.SetError(_picDestination, "Image file is missing or has an unsupported extension.");
                    valid = false;
                }
            }

            return valid;
        }

        private static bool IsLikelyGibberish(string text)
        {
            if (Regex.IsMatch(text, @"(.)\1{3,}", RegexOptions.IgnoreCase))
                return true;

            string lower = text.ToLowerInvariant();
            return (lower.Contains("asd") || lower.Contains("qwe") || lower.Contains("zxc")) && !text.Contains(' ');
        }

        private async void BtnSaveDest_Click(object? sender, EventArgs e)
        {
            if (!_currentUser.IsAdmin || !ValidateDestinationInputs())
                return;

            SetBusy(true, "Saving destination...");
            try
            {
                string name = _txtDestName.Text.Trim();
                string location = _txtDestLocation.Text.Trim();

                bool duplicate = await _destinationRepo.ExistsDuplicateActiveAsync(name, location, _editingDestinationId);
                if (duplicate)
                {
                    _errorProvider.SetError(_txtDestName, "An active destination with this name already exists in this location.");
                    ToastForm.ShowToast("Duplicate Destination", "An active destination with this name already exists here.", ToastType.Warning);
                    return;
                }

                string openingHours = $"{_dtpOpenTime.Value:hh:mm tt} - {_dtpCloseTime.Value:hh:mm tt}";

                var dest = new Destination
                {
                    DestinationId = _editingDestinationId ?? 0,
                    Name = name,
                    Category = _cmbDestCategory.SelectedItem!.ToString()!,
                    Location = location,
                    EntryFee = _numEntryFee.Value,
                    OpeningHours = openingHours,
                    OperatingDays = GetSelectedOperatingDays(),
                    Description = _txtDescription.Text.Trim(),
                    ImagePath = _selectedImagePath
                };

                bool isUpdate = _editingDestinationId.HasValue;
                if (isUpdate)
                    await _destinationRepo.UpdateAsync(dest);
                else
                    await _destinationRepo.InsertAsync(dest);

                await LoadAllDataAsync();
                ClearDestinationEditor();

                ToastForm.ShowToast(
                    isUpdate ? "Destination Updated" : "Destination Added",
                    $"'{dest.Name}' was {(isUpdate ? "updated" : "added")} successfully.",
                    ToastType.Success);
            }
            catch (Exception ex)
            {
                ShowGunaError("Save Error", $"Failed to save destination:\n{ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void BtnDeleteDest_Click(object? sender, EventArgs e)
        {
            if (!_currentUser.IsAdmin || !_editingDestinationId.HasValue)
                return;

            var selected = GetSelectedDestination();
            if (selected is null)
                return;

            if (!ConfirmGunaDialog("Confirm Delete",
                $"Delete '{selected.Name}' from the directory?\nAssociated visitor reviews will also be removed."))
                return;

            SetBusy(true, "Deleting destination...");
            try
            {
                await _destinationRepo.SoftDeleteAsync(selected.DestinationId);
                await _feedbackRepo.DeleteByDestinationIdAsync(selected.DestinationId);
                ClearDestinationEditor();
                await LoadAllDataAsync();
                ToastForm.ShowToast("Destination Deleted", $"'{selected.Name}' has been removed.", ToastType.Info);
            }
            catch (Exception ex)
            {
                ShowGunaError("Delete Error", $"Failed to delete destination:\n{ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void BtnEditFeedback_Click(object? sender, EventArgs e)
        {
            if (_dgvFeedback.SelectedRows.Count == 0 ||
                _dgvFeedback.SelectedRows[0].DataBoundItem is not VisitorFeedback feedback)
                return;

            _editingFeedbackId = feedback.Id;
            _txtVisitorName.Text = feedback.VisitorName;
            SetSelectedRating(feedback.Rating);
            _dtpVisitDate.Value = feedback.VisitDate.ToLocalTime().Date <= DateTime.Today
                ? feedback.VisitDate.ToLocalTime().Date
                : DateTime.Today;
            _cmbVisitType.SelectedItem = VisitTypes.FirstOrDefault(
                v => v.Equals(feedback.VisitType, StringComparison.OrdinalIgnoreCase)) ?? VisitTypes[0];
            _txtFeedbackTags.Text = feedback.Tags is { Count: > 0 } ? string.Join(", ", feedback.Tags) : string.Empty;
            _txtFeedbackComment.Text = feedback.Comment;
            _selectedFeedbackImagePath = feedback.ImagePath;
            LoadFeedbackThumbSafely(feedback.ImagePath);

            _btnSubmitFeedback.Text = "Update Feedback";
            _btnCancelFeedbackEdit.Visible = true;
        }

        private void ResetFeedbackForm()
        {
            _editingFeedbackId = null;
            _chkAnonymous.Checked = false;
            _txtVisitorName.ReadOnly = false;
            _txtVisitorName.Text = _currentUser.FullName;
            SetSelectedRating(5);
            _dtpVisitDate.Value = DateTime.Today;
            _cmbVisitType.SelectedIndex = 0;
            _txtFeedbackTags.Clear();
            _txtFeedbackComment.Clear();
            _selectedFeedbackImagePath = null;
            LoadFeedbackThumbSafely(null);
            _btnSubmitFeedback.Text = "Submit Feedback";
            _btnCancelFeedbackEdit.Visible = false;
        }

        private void BtnAttachFeedbackPhoto_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Attach Feedback Photo (Optional)",
                Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.webp"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                string ext = Path.GetExtension(dialog.FileName).ToLowerInvariant();
                if (!AllowedImageExtensions.Contains(ext))
                {
                    ToastForm.ShowToast("Invalid Image", "Please select a .jpg, .jpeg, .png, .bmp, or .webp file.", ToastType.Warning);
                    return;
                }

                Directory.CreateDirectory(DatabaseSettings.FeedbackImagesFolder);
                string fileName = $"{Guid.NewGuid():N}{ext}";
                string targetPath = Path.Combine(DatabaseSettings.FeedbackImagesFolder, fileName);
                File.Copy(dialog.FileName, targetPath, overwrite: true);

                _selectedFeedbackImagePath = targetPath;
                LoadFeedbackThumbSafely(targetPath);
            }
            catch (Exception ex)
            {
                ShowGunaError("Image Error", $"Could not attach image:\n{ex.Message}");
            }
        }

        private void LoadFeedbackThumbSafely(string? imagePath)
        {
            _picFeedbackThumb.Image?.Dispose();
            _picFeedbackThumb.Image = null;

            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
            {
                _btnClearFeedbackPhoto.Visible = false;
                return;
            }

            try
            {
                using var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var img = Image.FromStream(stream);
                _picFeedbackThumb.Image = new Bitmap(img);
                _btnClearFeedbackPhoto.Visible = true;
            }
            catch
            {
                _btnClearFeedbackPhoto.Visible = false;
            }
        }

        private bool ValidateFeedbackInputs(DestinationDisplayItem? destination)
        {
            _errorProvider.Clear();
            bool valid = true;

            if (destination is null)
            {
                ToastForm.ShowToast("No Destination", "Please select a destination first.", ToastType.Warning);
                return false;
            }

            string visitorName = _txtVisitorName.Text.Trim();
            if (visitorName.Length < 2 || visitorName.Length > 100)
            {
                _errorProvider.SetError(_txtVisitorName, "Visitor name is required (2–100 characters).");
                valid = false;
            }

            if (_dtpVisitDate.Value.Date > DateTime.Today)
            {
                _errorProvider.SetError(_dtpVisitDate, "Visit date cannot be in the future.");
                valid = false;
            }

            string? visitType = _cmbVisitType.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(visitType) || !VisitTypes.Contains(visitType))
            {
                _errorProvider.SetError(_cmbVisitType, "Select a valid visit type.");
                valid = false;
            }

            string comment = _txtFeedbackComment.Text.Trim();
            if (comment.Length < 5 || comment.Length > 1000)
            {
                _errorProvider.SetError(_txtFeedbackComment, "Comment is required (5–1,000 characters).");
                valid = false;
            }

            return valid;
        }

        private async void BtnSubmitFeedback_Click(object? sender, EventArgs e)
        {
            var selected = GetSelectedDestination();
            if (!ValidateFeedbackInputs(selected))
                return;

            var tags = Regex.Split(_txtFeedbackTags.Text, ",")
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            bool isUpdate = !string.IsNullOrEmpty(_editingFeedbackId);
            var feedback = new VisitorFeedback
            {
                Id = _editingFeedbackId,
                DestinationId = selected!.DestinationId,
                VisitorName = _txtVisitorName.Text.Trim(),
                VisitorUsername = _currentUser.Username,
                Rating = _selectedRating,
                VisitDate = DateTime.SpecifyKind(_dtpVisitDate.Value.Date, DateTimeKind.Utc),
                VisitType = _cmbVisitType.SelectedItem!.ToString()!,
                Comment = _txtFeedbackComment.Text.Trim(),
                Tags = tags,
                ImagePath = _selectedFeedbackImagePath,
                CreatedAt = DateTime.UtcNow
            };

            SetBusy(true, isUpdate ? "Updating feedback..." : "Submitting feedback...");
            try
            {
                if (isUpdate)
                    await _feedbackRepo.UpdateAsync(feedback);
                else
                    await _feedbackRepo.InsertAsync(feedback);

                ResetFeedbackForm();
                await LoadAllDataAsync();
                _rightTabs.SelectedIndex = 1;

                ToastForm.ShowToast(
                    isUpdate ? "Feedback Updated" : "Feedback Submitted",
                    $"Your review for '{selected.Name}' was {(isUpdate ? "updated" : "submitted")}.",
                    ToastType.Success);
            }
            catch (Exception ex)
            {
                ShowGunaError("MongoDB Error", $"Failed to save feedback:\n{ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void BtnDeleteFeedback_Click(object? sender, EventArgs e)
        {
            if (_dgvFeedback.SelectedRows.Count == 0 ||
                _dgvFeedback.SelectedRows[0].DataBoundItem is not VisitorFeedback feedback ||
                string.IsNullOrEmpty(feedback.Id))
                return;

            bool isOwner = string.Equals(feedback.VisitorUsername, _currentUser.Username, StringComparison.OrdinalIgnoreCase);
            if (!_currentUser.IsAdmin && !isOwner)
                return;

            if (!ConfirmGunaDialog("Confirm Delete Feedback",
                $"Are you sure you want to delete the feedback by '{feedback.VisitorName}'?"))
                return;

            SetBusy(true, "Deleting feedback...");
            try
            {
                await _feedbackRepo.DeleteByIdAsync(feedback.Id);
                if (_editingFeedbackId == feedback.Id)
                    ResetFeedbackForm();

                await LoadAllDataAsync();
                _rightTabs.SelectedIndex = 1;
                ToastForm.ShowToast("Feedback Deleted", "The selected feedback has been removed.", ToastType.Info);
            }
            catch (Exception ex)
            {
                ShowGunaError("MongoDB Error", $"Failed to delete feedback:\n{ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void BtnExportCsv_Click(object? sender, EventArgs e)
        {
            if (!_currentUser.IsAdmin)
                return;

            bool exportFiltered = ConfirmGunaDialog("Export Scope",
                "Export currently filtered destinations?\n(Click Yes for Filtered, No for All Destinations)");
            var rows = exportFiltered ? _filteredDestinations : _allDestinations;

            using var sfd = new SaveFileDialog
            {
                Title = "Export Destinations & Ratings to CSV",
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"TourismDirectory_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                await ExportService.ExportToCsvAsync(sfd.FileName, rows);
                ToastForm.ShowToast("CSV Exported", Path.GetFileName(sfd.FileName), ToastType.Success);
            }
            catch (Exception ex)
            {
                ShowGunaError("Export Error", $"CSV export failed:\n{ex.Message}");
            }
        }

        private void BtnExportPdf_Click(object? sender, EventArgs e)
        {
            if (!_currentUser.IsAdmin)
                return;

            if (!ConfirmGunaDialog("Export PDF",
                "Export the currently filtered destinations to PDF?"))
                return;

            var rows = _filteredDestinations;
            string filterSummary = $"{_cmbCategoryFilter.SelectedItem}, {_cmbMinRatingFilter.SelectedItem}, {_cmbBudgetFilter.SelectedItem}";

            using var sfd = new SaveFileDialog
            {
                Title = "Export Destinations & Ratings to PDF",
                Filter = "PDF Files (*.pdf)|*.pdf",
                FileName = $"TourismDirectory_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                ExportService.ExportToPdf(sfd.FileName, rows, _currentMetrics, filterSummary);
                ToastForm.ShowToast("PDF Exported", Path.GetFileName(sfd.FileName), ToastType.Success);
            }
            catch (Exception ex)
            {
                ShowGunaError("Export Error", $"PDF export failed:\n{ex.Message}");
            }
        }

        private bool ConfirmGunaDialog(string caption, string text)
        {
            var dialog = new Guna2MessageDialog
            {
                Parent = this,
                Caption = caption,
                Text = text,
                Buttons = MessageDialogButtons.YesNo,
                Icon = MessageDialogIcon.Question,
                Style = MessageDialogStyle.Light
            };
            return dialog.Show() == DialogResult.Yes;
        }

        private void ShowGunaError(string caption, string text)
        {
            var dialog = new Guna2MessageDialog
            {
                Parent = this,
                Caption = caption,
                Text = text,
                Buttons = MessageDialogButtons.OK,
                Icon = MessageDialogIcon.Error,
                Style = MessageDialogStyle.Light
            };
            dialog.Show();
        }

        private void SetBusy(bool busy, string? statusText = null)
        {
            _isLoading = busy;
            _btnRefresh.Enabled = !busy;
            _btnSaveDest.Enabled = !busy && _currentUser.IsAdmin;
            _btnDeleteDest.Enabled = !busy && _currentUser.IsAdmin;
            _btnSubmitFeedback.Enabled = !busy;
            _btnSubmitFeedback.Text = busy
                ? "Working..."
                : (string.IsNullOrEmpty(_editingFeedbackId) ? "Submit Feedback" : "Update Feedback");
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            if (!string.IsNullOrWhiteSpace(statusText))
                _lblStatusBanner.Text = statusText;
        }
    }
}
