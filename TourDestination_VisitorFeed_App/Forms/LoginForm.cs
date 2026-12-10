using Guna.UI2.WinForms;
using MySqlConnector;
using TourDestination_VisitorFeed_App.Data.MySql;
using TourDestination_VisitorFeed_App.Models;
using TourDestination_VisitorFeed_App.Services;

namespace TourDestination_VisitorFeed_App.Forms
{
    public sealed class LoginForm : Form
    {
        private readonly UserRepository _userRepository = new();
        private readonly ErrorProvider _errorProvider = new();

        private Guna2ShadowPanel _card = null!;
        private Guna2TextBox _txtUsername = null!;
        private Guna2TextBox _txtPassword = null!;
        private Guna2CheckBox _chkShowPassword = null!;
        private Guna2Button _btnLogin = null!;
        //private Guna2Button _btnFillAdmin = null!;
        //private Guna2Button _btnFillVisitor = null!;
        private Label _lblStatus = null!;

        public User? AuthenticatedUser { get; private set; }

        public LoginForm()
        {
            InitializeUi();
            AppIconHelper.ApplyFormIcon(this);
        }

        private void InitializeUi()
        {
            Text = "Sign In Tourist Destination Directory";
            ClientSize = new Size(460, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = ColorTranslator.FromHtml("#F4F6F9");
            Font = new Font("Segoe UI", 9.5f);

            _errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            _card = new Guna2ShadowPanel
            {
                Size = new Size(390, 490),
                Location = new Point(35, 32),
                FillColor = Color.White,
                Radius = 14,
                ShadowColor = Color.FromArgb(40, 15, 23, 42),
                ShadowDepth = 18,
                ShadowShift = 4
            };
            Controls.Add(_card);

            var logoImg = AppIconHelper.LoadLogoImage();
            if (logoImg is not null)
            {
                var picLogo = new PictureBox
                {
                    Image = logoImg,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Size = new Size(42, 42),
                    Location = new Point(316, 28)
                };
                _card.Controls.Add(picLogo);
            }

            var lblBadge = new Label
            {
                Text = "TOURISM DIRECTORY & FEEDBACK",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0F766E"),
                Location = new Point(30, 28),
                AutoSize = true
            };

            var lblTitle = new Label
            {
                Text = "Welcome Back",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0F172A"),
                Location = new Point(28, 48),
                AutoSize = true
            };

            var lblSubtitle = new Label
            {
                Text = "Sign in to explore destinations and visitor reviews.",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = ColorTranslator.FromHtml("#64748B"),
                Location = new Point(30, 84),
                AutoSize = true
            };

            var lblUser = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#334155"),
                Location = new Point(30, 126),
                AutoSize = true
            };

            _txtUsername = new Guna2TextBox
            {
                Location = new Point(30, 149),
                Size = new Size(325, 40),
                BorderRadius = 8,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FocusedState = { BorderColor = ColorTranslator.FromHtml("#0F766E") },
                PlaceholderText = "Enter username (3–50 characters)",
                Font = new Font("Segoe UI", 10f),
                MaxLength = 50
            };

            var lblPass = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#334155"),
                Location = new Point(30, 204),
                AutoSize = true
            };

            _txtPassword = new Guna2TextBox
            {
                Location = new Point(30, 227),
                Size = new Size(325, 40),
                BorderRadius = 8,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FocusedState = { BorderColor = ColorTranslator.FromHtml("#0F766E") },
                PlaceholderText = "Enter password",
                Font = new Font("Segoe UI", 10f),
                UseSystemPasswordChar = true
            };

            _chkShowPassword = new Guna2CheckBox
            {
                Text = "Show password",
                Location = new Point(30, 276),
                AutoSize = true,
                ForeColor = ColorTranslator.FromHtml("#475569"),
                CheckedState =
                {
                    FillColor = ColorTranslator.FromHtml("#0F766E"),
                    BorderColor = ColorTranslator.FromHtml("#0F766E")
                }
            };
            _chkShowPassword.CheckedChanged += (_, _) =>
            {
                _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;
            };

            _lblStatus = new Label
            {
                Location = new Point(30, 304),
                Size = new Size(325, 36),
                ForeColor = ColorTranslator.FromHtml("#DC2626"),
                Font = new Font("Segoe UI", 8.8f),
                Text = string.Empty
            };

            _btnLogin = new Guna2Button
            {
                Text = "Sign In",
                Location = new Point(30, 344),
                Size = new Size(325, 42),
                BorderRadius = 8,
                FillColor = ColorTranslator.FromHtml("#0F766E"),
                HoverState = { FillColor = ColorTranslator.FromHtml("#115E59") },
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            _btnLogin.Click += BtnLogin_Click;

            var lblQuickFill = new Label
            {
                Text = "Demo Accounts (auto-seeded on startup):",
                Location = new Point(30, 402),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#64748B")
            };

            //_btnFillAdmin = new Guna2Button
            //{
            //    Text = "Admin (admin)",
            //    Location = new Point(30, 426),
            //    Size = new Size(156, 34),
            //    BorderRadius = 6,
            //    BorderThickness = 1,
            //    BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
            //    FillColor = ColorTranslator.FromHtml("#F8FAFC"),
            //    ForeColor = ColorTranslator.FromHtml("#0F172A"),
            //    Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
            //    Cursor = Cursors.Hand
            //};
            //_btnFillAdmin.Click += (_, _) =>
            //{
            //    _txtUsername.Text = "admin";
            //    _txtPassword.Text = "Admin@123";
            //    _errorProvider.Clear();
            //    _lblStatus.Text = string.Empty;
            //};

            //_btnFillVisitor = new Guna2Button
            //{
            //    Text = "Visitor (visitor)",
            //    Location = new Point(199, 426),
            //    Size = new Size(156, 34),
            //    BorderRadius = 6,
            //    BorderThickness = 1,
            //    BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
            //    FillColor = ColorTranslator.FromHtml("#F8FAFC"),
            //    ForeColor = ColorTranslator.FromHtml("#0F172A"),
            //    Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
            //    Cursor = Cursors.Hand
            //};
            //_btnFillVisitor.Click += (_, _) =>
            //{
            //    _txtUsername.Text = "visitor";
            //    _txtPassword.Text = "Visitor@123";
            //    _errorProvider.Clear();
            //    _lblStatus.Text = string.Empty;
            //};

            var btnRegisterLink = new Guna2Button
            {
                Text = "Create Visitor Account",
                Location = new Point(30, 412),
                Size = new Size(325, 36),
                BorderRadius = 8,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#0F766E"),
                FillColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#0F766E"),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRegisterLink.Click += (_, _) =>
            {
                using var reg = new RegisterForm();
                if (reg.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(reg.RegisteredUsername))
                {
                    _txtUsername.Text = reg.RegisteredUsername;
                    _txtPassword.Clear();
                    _txtPassword.Focus();
                }
            };

            _card.Controls.AddRange(new Control[]
            {
                lblBadge, lblTitle, lblSubtitle,
                lblUser, _txtUsername,
                lblPass, _txtPassword,
                _chkShowPassword, _lblStatus, _btnLogin,
                //lblQuickFill, _btnFillAdmin, _btnFillVisitor,
                btnRegisterLink
            });

            AcceptButton = _btnLogin;
        }

        private bool ValidateInputs()
        {
            _errorProvider.Clear();
            _lblStatus.Text = string.Empty;
            bool valid = true;

            string username = _txtUsername.Text.Trim();
            if (string.IsNullOrWhiteSpace(username) || username.Length < 3 || username.Length > 50)
            {
                _errorProvider.SetError(_txtUsername, "Username must be between 3 and 50 characters.");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(_txtPassword.Text))
            {
                _errorProvider.SetError(_txtPassword, "Password is required.");
                valid = false;
            }

            if (!valid)
                _lblStatus.Text = "Please fix the highlighted fields before signing in.";

            return valid;
        }

        private async void BtnLogin_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            SetLoading(true);
            try
            {
                await DatabaseInitializer.InitializeMySqlAsync();
                var user = await _userRepository.AuthenticateAsync(_txtUsername.Text.Trim(), _txtPassword.Text);
                if (user is null)
                {
                    _lblStatus.Text = "Invalid username or password.";
                    _txtPassword.Focus();
                    return;
                }

                AuthenticatedUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (MySqlException ex)
            {
                _lblStatus.Text = "MySQL connection failed. Check that MySQL is running.";
                MessageBox.Show(
                    $"Could not connect to MySQL (`TourismDirectoryDB`).\n\nDetails: {ex.Message}",
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                _lblStatus.Text = "An unexpected error occurred during sign-in.";
                MessageBox.Show(
                    $"Sign-in error:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetLoading(false);
            }
        }

        private void SetLoading(bool loading)
        {
            _btnLogin.Enabled = !loading;
            //_btnFillAdmin.Enabled = !loading;
            //_btnFillVisitor.Enabled = !loading;
            _btnLogin.Text = loading ? "Signing in..." : "Sign In";
            Cursor = loading ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
