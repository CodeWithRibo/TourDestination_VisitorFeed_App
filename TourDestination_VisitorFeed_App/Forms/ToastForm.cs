using Guna.UI2.WinForms;

namespace TourDestination_VisitorFeed_App.Forms
{
    public enum ToastType
    {
        Success,
        Info,
        Warning,
        Error
    }

    public sealed class ToastForm : Form
    {
        private readonly System.Windows.Forms.Timer _lifeTimer = new() { Interval = 2800 };

        private ToastForm(string title, string message, ToastType type)
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            Size = new Size(360, 84);
            BackColor = Color.White;

            Color accent = type switch
            {
                ToastType.Success => ColorTranslator.FromHtml("#0F766E"),
                ToastType.Info => ColorTranslator.FromHtml("#1E3A5F"),
                ToastType.Warning => ColorTranslator.FromHtml("#D97706"),
                ToastType.Error => ColorTranslator.FromHtml("#DC2626"),
                _ => ColorTranslator.FromHtml("#0F766E")
            };

            var card = new Guna2ShadowPanel
            {
                Dock = DockStyle.Fill,
                FillColor = Color.White,
                Radius = 10,
                ShadowColor = Color.FromArgb(45, 15, 23, 42),
                ShadowDepth = 12,
                ShadowShift = 3
            };

            var bar = new Panel
            {
                BackColor = accent,
                Size = new Size(5, 64),
                Location = new Point(10, 10)
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9.8f, FontStyle.Bold),
                ForeColor = accent,
                Location = new Point(24, 12),
                Size = new Size(320, 22),
                AutoEllipsis = true
            };

            var lblMessage = new Label
            {
                Text = message,
                Font = new Font("Segoe UI", 9f),
                ForeColor = ColorTranslator.FromHtml("#334155"),
                Location = new Point(24, 36),
                Size = new Size(320, 38),
                AutoEllipsis = true
            };

            card.Controls.AddRange(new Control[] { bar, lblTitle, lblMessage });
            Controls.Add(card);

            var area = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1280, 720);
            Location = new Point(area.Right - Width - 20, area.Bottom - Height - 20);

            _lifeTimer.Tick += (_, _) =>
            {
                _lifeTimer.Stop();
                Close();
            };
            Shown += (_, _) => _lifeTimer.Start();
        }

        public static void ShowToast(string title, string message, ToastType type = ToastType.Success)
        {
            var toast = new ToastForm(title, message, type);
            toast.Show();
        }
    }
}
