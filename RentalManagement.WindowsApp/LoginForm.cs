using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using RentalManagement.Core.Models;
using RentalManagement.Core.Services;

namespace RentalManagement.WindowsApp
{
    public class LoginForm : Form
    {
        // ── State ────────────────────────────────────────────────────────
        public AdminUser LoggedInAdmin { get; private set; }

        // ── Controls ─────────────────────────────────────────────────────
        private Panel    _panelLeft;
        private Panel    _panelRight;
        private Label    _lblBrand;
        private Label    _lblTagline;
        private Label    _lblTitle;
        private Label    _lblSubtitle;
        private Label    _lblUsername;
        private TextBox  _txtUsername;
        private Label    _lblPassword;
        private TextBox  _txtPassword;
        private CheckBox _chkShow;
        private Button   _btnLogin;
        private Label    _lblError;
        private Label    _lblHint;
        private PictureBox _picLock;

        // ── Colours ──────────────────────────────────────────────────────
        private static readonly Color BgDark      = Color.FromArgb(15,  23,  42);
        private static readonly Color BgPanel     = Color.FromArgb(30,  41,  59);
        private static readonly Color Accent      = Color.FromArgb(99, 102, 241);   // indigo-500
        private static readonly Color AccentHover = Color.FromArgb(79,  70, 229);
        private static readonly Color TextPrimary = Color.FromArgb(241, 245, 249);
        private static readonly Color TextMuted   = Color.FromArgb(148, 163, 184);
        private static readonly Color InputBg     = Color.FromArgb(51,  65,  85);
        private static readonly Color InputBorder = Color.FromArgb(71,  85, 105);
        private static readonly Color ErrorRed    = Color.FromArgb(248,  113, 113);
        private static readonly Color SuccessGreen= Color.FromArgb(52,  211, 153);

        public LoginForm()
        {
            InitUI();
        }

        // ─────────────────────────────────────────────────────────────────
        //  UI Construction
        // ─────────────────────────────────────────────────────────────────
        private void InitUI()
        {
            // ── Form ────────────────────────────────────────────────────
            Text            = "Rental Management System — Admin Login";
            Size            = new Size(900, 560);
            MinimumSize     = new Size(900, 560);
            MaximumSize     = new Size(900, 560);
            StartPosition   = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            BackColor       = BgDark;
            Font            = new Font("Segoe UI", 9.5f);

            // ── LEFT panel (branding) ───────────────────────────────────
            _panelLeft = new Panel
            {
                Location  = new Point(0, 0),
                Size      = new Size(380, 560),
                BackColor = BgPanel
            };
            _panelLeft.Paint += PanelLeft_Paint;

            _lblBrand = new Label
            {
                Text      = "🏠 PropManager",
                Font      = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = TextPrimary,
                AutoSize  = true,
                Location  = new Point(40, 60)
            };

            _lblTagline = new Label
            {
                Text      = "Your all-in-one rental\nmanagement platform.",
                Font      = new Font("Segoe UI", 12f),
                ForeColor = TextMuted,
                AutoSize  = true,
                Location  = new Point(40, 110)
            };

            // Admin cards
            AddAdminCard(_panelLeft, 40, 220, "admin-1", "Sheikh Noor Elahi",  "sheikh");
            AddAdminCard(_panelLeft, 40, 300, "admin-2", "Taimoor Azhar",      "taimoor");
            AddAdminCard(_panelLeft, 40, 380, "admin-3", "Shoaib Mustafa",     "shoaib");

            Label lblAdminsTitle = new Label
            {
                Text      = "ADMINISTRATORS",
                Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize  = true,
                Location  = new Point(40, 195)
            };

            _panelLeft.Controls.Add(_lblBrand);
            _panelLeft.Controls.Add(_lblTagline);
            _panelLeft.Controls.Add(lblAdminsTitle);

            // ── RIGHT panel (login form) ────────────────────────────────
            _panelRight = new Panel
            {
                Location  = new Point(380, 0),
                Size      = new Size(520, 560),
                BackColor = BgDark
            };

            _lblTitle = new Label
            {
                Text      = "Welcome back",
                Font      = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = TextPrimary,
                AutoSize  = true,
                Location  = new Point(60, 70)
            };

            _lblSubtitle = new Label
            {
                Text      = "Sign in to your administrator account",
                Font      = new Font("Segoe UI", 10f),
                ForeColor = TextMuted,
                AutoSize  = true,
                Location  = new Point(60, 112)
            };

            // Username
            _lblUsername = MakeLabel("Username", new Point(60, 165));
            _txtUsername  = MakeTextBox(new Point(60, 188), "sheikh, taimoor, or shoaib");

            // Password
            _lblPassword = MakeLabel("Password", new Point(60, 248));
            _txtPassword  = MakeTextBox(new Point(60, 271), "Enter your password");
            _txtPassword.PasswordChar = '●';
            _txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) AttemptLogin(); };
            _txtUsername.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) _txtPassword.Focus(); };

            // Show password checkbox
            _chkShow = new CheckBox
            {
                Text      = "Show password",
                ForeColor = TextMuted,
                BackColor = Color.Transparent,
                AutoSize  = true,
                Location  = new Point(60, 318),
                Cursor    = Cursors.Hand
            };
            _chkShow.CheckedChanged += (s, e) =>
                _txtPassword.PasswordChar = _chkShow.Checked ? '\0' : '●';

            // Error label
            _lblError = new Label
            {
                Text      = "",
                ForeColor = ErrorRed,
                Font      = new Font("Segoe UI", 9.5f),
                AutoSize  = true,
                Location  = new Point(60, 348)
            };

            // Login button
            _btnLogin = new Button
            {
                Text      = "Sign In",
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Accent,
                FlatStyle = FlatStyle.Flat,
                Size      = new Size(400, 46),
                Location  = new Point(60, 378),
                Cursor    = Cursors.Hand
            };
            _btnLogin.FlatAppearance.BorderSize     = 0;
            _btnLogin.FlatAppearance.MouseOverBackColor = AccentHover;
            _btnLogin.Click  += (s, e) => AttemptLogin();

            // Hint
            _lblHint = new Label
            {
                Text      = "Default password for all accounts:  Admin@123",
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoSize  = true,
                Location  = new Point(60, 438)
            };

            _panelRight.Controls.AddRange(new Control[]
            {
                _lblTitle, _lblSubtitle,
                _lblUsername, _txtUsername,
                _lblPassword, _txtPassword,
                _chkShow, _lblError, _btnLogin, _lblHint
            });

            Controls.Add(_panelLeft);
            Controls.Add(_panelRight);
        }

        // ── Helper: coloured left panel gradient ─────────────────────────
        private void PanelLeft_Paint(object sender, PaintEventArgs e)
        {
            using (var brush = new LinearGradientBrush(
                _panelLeft.ClientRectangle,
                Color.FromArgb(30, 41, 59),
                Color.FromArgb(15, 23, 42),
                LinearGradientMode.ForwardDiagonal))
            {
                e.Graphics.FillRectangle(brush, _panelLeft.ClientRectangle);
            }

            // Accent bar at top
            using (var bar = new LinearGradientBrush(
                new Rectangle(0, 0, _panelLeft.Width, 4),
                Accent, Color.FromArgb(139, 92, 246), LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(bar, 0, 0, _panelLeft.Width, 4);
            }
        }

        // ── Helper: admin card on left panel ────────────────────────────
        private void AddAdminCard(Panel parent, int x, int y, string id, string name, string uname)
        {
            var card = new Panel
            {
                Location  = new Point(x, y),
                Size      = new Size(300, 62),
                BackColor = Color.FromArgb(51, 65, 85),
                Cursor    = Cursors.Hand
            };
            // Rounded look via paint
            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(71, 85, 105), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            // Avatar circle
            var avatar = new Panel
            {
                Location  = new Point(12, 11),
                Size      = new Size(40, 40),
                BackColor = Accent
            };
            avatar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(new SolidBrush(Accent), 0, 0, 40, 40);
                string initials = GetInitials(name);
                var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(initials, new Font("Segoe UI", 11f, FontStyle.Bold), Brushes.White,
                    new RectangleF(0, 0, 40, 40), fmt);
            };

            var lblName = new Label
            {
                Text      = name,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = TextPrimary,
                AutoSize  = true,
                Location  = new Point(60, 8),
                BackColor = Color.Transparent
            };
            var lblRole = new Label
            {
                Text      = $"Administrator  ·  @{uname}",
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = TextMuted,
                AutoSize  = true,
                Location  = new Point(60, 30),
                BackColor = Color.Transparent
            };

            // Click → prefill username and fix its colour so login logic knows it's real text
            Action prefill = () =>
            {
                _txtUsername.Text      = uname;
                _txtUsername.ForeColor = TextPrimary;   // mark as real value, not placeholder
                _txtPassword.Focus();
            };
            card.Click    += (s, e) => prefill();
            avatar.Click  += (s, e) => prefill();
            lblName.Click += (s, e) => prefill();
            lblRole.Click += (s, e) => prefill();

            card.Controls.Add(avatar);
            card.Controls.Add(lblName);
            card.Controls.Add(lblRole);
            parent.Controls.Add(card);
        }

        private static string GetInitials(string fullName)
        {
            var parts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2) return $"{parts[0][0]}{parts[parts.Length - 1][0]}".ToUpper();
            if (parts.Length == 1) return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
            return "?";
        }

        private Label MakeLabel(string text, Point location)
        {
            return new Label
            {
                Text      = text,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = TextMuted,
                AutoSize  = true,
                Location  = location
            };
        }

        private TextBox MakeTextBox(Point location, string placeholder)
        {
            var tb = new TextBox
            {
                Location    = location,
                Size        = new Size(400, 36),
                BackColor   = InputBg,
                ForeColor   = Color.FromArgb(100, 116, 139),
                BorderStyle = BorderStyle.FixedSingle,
                Font        = new Font("Segoe UI", 11f)
            };
            // Placeholder simulation
            tb.Text = placeholder;
            tb.GotFocus += (s, e) =>
            {
                if (tb.Text == placeholder && tb.ForeColor == Color.FromArgb(100, 116, 139))
                {
                    tb.Text      = "";
                    tb.ForeColor = TextPrimary;
                }
            };
            tb.LostFocus += (s, e) =>
            {
                if (string.IsNullOrEmpty(tb.Text))
                {
                    tb.Text      = placeholder;
                    tb.ForeColor = Color.FromArgb(100, 116, 139);
                }
            };
            return tb;
        }

        // ─────────────────────────────────────────────────────────────────
        //  Login logic
        // ─────────────────────────────────────────────────────────────────
        // Placeholder strings — must match what MakeTextBox uses
        private const string UsernamePlaceholder = "sheikh, taimoor, or shoaib";
        private const string PasswordPlaceholder = "Enter your password";

        private void AttemptLogin()
        {
            _lblError.Text = "";

            // Get raw text and strip placeholder values
            string uname = _txtUsername.Text.Trim();
            string pwd   = _txtPassword.Text;

            if (uname == UsernamePlaceholder) uname = "";
            if (pwd   == PasswordPlaceholder) pwd   = "";

            if (string.IsNullOrEmpty(uname) || string.IsNullOrEmpty(pwd))
            {
                _lblError.Text = "⚠  Please enter both username and password.";
                return;
            }

            var admin = ServiceFactory.GetAdminService().Authenticate(uname, pwd);

            if (admin == null)
            {
                _lblError.Text = "✗  Invalid username or password. Please try again.";
                _txtPassword.Clear();
                _txtPassword.Focus();
                return;
            }

            // Success
            LoggedInAdmin  = admin;
            _lblError.ForeColor = SuccessGreen;
            _lblError.Text = $"✓  Welcome, {admin.FullName}!";
            _btnLogin.Enabled = false;

            var timer = new Timer { Interval = 700 };
            timer.Tick += (s, e) => { timer.Stop(); DialogResult = DialogResult.OK; Close(); };
            timer.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // If closed without successful login, exit the app
            if (DialogResult != DialogResult.OK)
                Application.Exit();
            base.OnFormClosing(e);
        }
    }
}
