using System.Text.RegularExpressions;
using Guna.UI2.WinForms;
using TourDestination_VisitorFeed_App.Data.MySql;
using TourDestination_VisitorFeed_App.Services;

namespace TourDestination_VisitorFeed_App.Forms
{
    public sealed class RegisterForm : Form
    {
        private readonly UserRepository _userRepository = new();
        private readonly ErrorProvider _errorProvider = new();

        private Guna2TextBox _txtFirstName = null!;
        private Guna2TextBox _txtLastName = null!;
        private Guna2TextBox _txtUsername = null!;
        private Guna2TextBox _txtContactNumber = null!;
        private Guna2TextBox _txtPassword = null!;
        private Guna2TextBox _txtConfirmPassword = null!;
        private Guna2Button _btnRegister = null!;
        private Guna2Button _btnCancel = null!;
        private Label _lblStatus = null!;

        public string? RegisteredUsername { get; private set; }

        public RegisterForm()
        {
            InitializeUi();
            AppIconHelper.ApplyFormIcon(this);
        }

        private void InitializeUi()
        {
            Text = "Create Visitor Account — Tourist Destination Directory";
            ClientSize = new Size(460, 620);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = ColorTranslator.FromHtml("#F4F6F9");
            Font = new Font("Segoe UI", 9.5f);

            _errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            var card = new Guna2ShadowPanel
            {
                Size = new Size(396, 560),
                Location = new Point(32, 30),
                FillColor = Color.White,
                Radius = 14,
                ShadowColor = Color.FromArgb(40, 15, 23, 42),
                ShadowDepth = 16,
                ShadowShift = 4
            };
            Controls.Add(card);

            var lblTitle = new Label
            {
                Text = "Create Visitor Account",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0F172A"),
                Location = new Point(28, 24),
                AutoSize = true
            };

            var lblSub = new Label
            {
                Text = "Register to review destinations and manage your feedback.",
                Font = new Font("Segoe UI", 9f),
                ForeColor = ColorTranslator.FromHtml("#64748B"),
                Location = new Point(30, 56),
                AutoSize = true
            };

            _txtFirstName = CreateBox(30, 92, 160, "First Name", 50);
            _txtLastName = CreateBox(204, 92, 160, "Last Name", 50);
            _txtUsername = CreateBox(30, 152, 334, "Username (3–50 chars)", 50);
            _txtContactNumber = CreateBox(30, 212, 334, "Contact Number (e.g. 09171234567)", 30);
            _txtPassword = CreateBox(30, 272, 334, "Password (min 6 chars)", 100, isPassword: true);
            var chkShowPassword = new Guna2CheckBox
            {
                Text = "Show password",
                Location = new Point(30, 314),
                AutoSize = true,
                ForeColor = ColorTranslator.FromHtml("#64748B"),
                Font = new Font("Segoe UI", 8.5f),
                CheckedState =
                {
                    FillColor = ColorTranslator.FromHtml("#0F766E"),
                    BorderColor = ColorTranslator.FromHtml("#0F766E")
                }
            };
            chkShowPassword.CheckedChanged += (_, _) =>
                _txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;

            _txtConfirmPassword = CreateBox(30, 352, 334, "Confirm Password", 100, isPassword: true);
            var chkShowConfirmPassword = new Guna2CheckBox
            {
                Text = "Show confirmation",
                Location = new Point(30, 394),
                AutoSize = true,
                ForeColor = ColorTranslator.FromHtml("#64748B"),
                Font = new Font("Segoe UI", 8.5f),
                CheckedState =
                {
                    FillColor = ColorTranslator.FromHtml("#0F766E"),
                    BorderColor = ColorTranslator.FromHtml("#0F766E")
                }
            };
            chkShowConfirmPassword.CheckedChanged += (_, _) =>
                _txtConfirmPassword.UseSystemPasswordChar = !chkShowConfirmPassword.Checked;

            _lblStatus = new Label
            {
                Location = new Point(30, 422),
                Size = new Size(334, 34),
                ForeColor = ColorTranslator.FromHtml("#DC2626"),
                Font = new Font("Segoe UI", 8.8f)
            };

            _btnRegister = new Guna2Button
            {
                Text = "Create Account",
                Location = new Point(30, 464),
                Size = new Size(334, 42),
                BorderRadius = 8,
                FillColor = ColorTranslator.FromHtml("#0F766E"),
                HoverState = { FillColor = ColorTranslator.FromHtml("#115E59") },
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            _btnRegister.Click += BtnRegister_Click;

            _btnCancel = new Guna2Button
            {
                Text = "Back to Sign In",
                Location = new Point(30, 516),
                Size = new Size(334, 38),
                BorderRadius = 8,
                BorderThickness = 1,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FillColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#334155"),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnCancel.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            card.Controls.AddRange(new Control[]
            {
                lblTitle, lblSub,
                _txtFirstName, _txtLastName, _txtUsername,
                _txtContactNumber, _txtPassword, chkShowPassword,
                _txtConfirmPassword, chkShowConfirmPassword,
                _lblStatus, _btnRegister, _btnCancel
            });

            AcceptButton = _btnRegister;
        }

        private static Guna2TextBox CreateBox(int x, int y, int width, string placeholder, int maxLength, bool isPassword = false)
        {
            return new Guna2TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 40),
                BorderRadius = 8,
                BorderColor = ColorTranslator.FromHtml("#CBD5E1"),
                FocusedState = { BorderColor = ColorTranslator.FromHtml("#0F766E") },
                PlaceholderText = placeholder,
                MaxLength = maxLength,
                UseSystemPasswordChar = isPassword,
                Font = new Font("Segoe UI", 9.5f)
            };
        }

        private bool ValidateInputs()
        {
            _errorProvider.Clear();
            _lblStatus.Text = string.Empty;
            bool valid = true;

            if (string.IsNullOrWhiteSpace(_txtFirstName.Text) || _txtFirstName.Text.Trim().Length < 2)
            {
                _errorProvider.SetError(_txtFirstName, "First name is required (min 2 chars).");
                valid = false;
            }
            if (string.IsNullOrWhiteSpace(_txtLastName.Text) || _txtLastName.Text.Trim().Length < 2)
            {
                _errorProvider.SetError(_txtLastName, "Last name is required (min 2 chars).");
                valid = false;
            }
            string username = _txtUsername.Text.Trim();
            if (username.Length < 3 || username.Length > 50 || !Regex.IsMatch(username, "^[a-zA-Z0-9_.-]+$"))
            {
                _errorProvider.SetError(_txtUsername, "Username must be 3–50 chars (letters, numbers, _, ., -).");
                valid = false;
            }
            string contact = _txtContactNumber.Text.Trim();
            if (contact.Length < 7 || !Regex.IsMatch(contact, @"^[0-9+\-\s()]{7,25}$"))
            {
                _errorProvider.SetError(_txtContactNumber, "Enter a valid contact number.");
                valid = false;
            }
            if (_txtPassword.Text.Length < 6)
            {
                _errorProvider.SetError(_txtPassword, "Password must be at least 6 characters.");
                valid = false;
            }
            if (_txtConfirmPassword.Text != _txtPassword.Text)
            {
                _errorProvider.SetError(_txtConfirmPassword, "Passwords do not match.");
                valid = false;
            }

            if (!valid)
                _lblStatus.Text = "Please fix the highlighted fields.";

            return valid;
        }

        private async void BtnRegister_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            _btnRegister.Enabled = false;
            _btnRegister.Text = "Creating account...";
            try
            {
                await DatabaseInitializer.InitializeMySqlAsync();
                if (await _userRepository.UsernameExistsAsync(_txtUsername.Text))
                {
                    _errorProvider.SetError(_txtUsername, "Username is already taken.");
                    _lblStatus.Text = "That username is already registered.";
                    return;
                }

                var user = await _userRepository.RegisterVisitorAsync(
                    _txtFirstName.Text,
                    _txtLastName.Text,
                    _txtUsername.Text,
                    _txtContactNumber.Text,
                    _txtPassword.Text);

                RegisteredUsername = user.Username;
                ToastForm.ShowToast("Account Created", $"Welcome, {user.FullName}! You can now sign in.", ToastType.Success);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _lblStatus.Text = "Registration failed.";
                MessageBox.Show($"Could not create account:\n{ex.Message}", "Registration Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnRegister.Enabled = true;
                _btnRegister.Text = "Create Account";
            }
        }
    }
}
