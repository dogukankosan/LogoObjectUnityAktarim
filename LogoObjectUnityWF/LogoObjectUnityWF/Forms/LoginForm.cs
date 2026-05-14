using LogoObjectUnityWF.Classes;
using LogoObjectUnityWF.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LogoObjectUnityWF.Forms
{
    public partial class LoginForm : Form
    {
        // ── Renkler ──────────────────────────────────────────────────────────────
        private static readonly Color C_ACCENT = Color.FromArgb(79, 110, 247);
        private static readonly Color C_SEP = Color.FromArgb(38, 42, 52);
        private static readonly Color C_DANGER = Color.FromArgb(248, 113, 113);
        private static readonly Color C_INPUT = Color.FromArgb(32, 36, 45);
        private static readonly Color C_CARD = Color.FromArgb(22, 25, 31);
        // ── Sürükleme ────────────────────────────────────────────────────────────
        private bool _dragging;
        private Point _dragStart;
        // ── Şifre göster/gizle ───────────────────────────────────────────────────
        private bool _passVisible = false;
        public LoginForm()
        {
            InitializeComponent();
            this.Load += LoginForm_Load;
        }
        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }
        // ════════════════════════════════════════════════════════════════════════
        //  GİRİŞ
        // ════════════════════════════════════════════════════════════════════════
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            DoLogin();
        }
        private void LoginForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) DoLogin();
        }
        private void DoLogin()
        {
            HideError();
            ResetInputColors();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("Kullanıcı adı boş olamaz.");
                txtUsername.BackColor = Color.FromArgb(50, 30, 30);
                txtUsername.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Şifre boş olamaz.");
                txtPassword.BackColor = Color.FromArgb(50, 30, 30);
                txtPassword.Focus();
                return;
            }
            btnLogin.Enabled = false;
            btnLogin.Text = "Giriş yapılıyor...";
            try
            {
                LoginResult result = UserManager.Login(username, password);
                if (!result.Success)
                {
                    ShowError(result.Message);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }
                // Session'a kaydet
                Session.Login(result.User);
                HomeForm home = new HomeForm();
                home.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                ShowError($"Beklenmeyen hata: {ex.Message}");
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Giriş Yap";
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  ŞIFRE GÖSTER / GİZLE
        // ════════════════════════════════════════════════════════════════════════
        private void BtnShowPass_Click(object sender, EventArgs e)
        {
            _passVisible = !_passVisible;
            txtPassword.PasswordChar = _passVisible ? '\0' : '●';
            btnShowPass.ForeColor = _passVisible
                ? C_ACCENT
                : Color.FromArgb(80, 85, 100);
        }
        // ════════════════════════════════════════════════════════════════════════
        //  ERROR LABEL
        // ════════════════════════════════════════════════════════════════════════
        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.Visible = true;
        }
        private void HideError()
        {
            lblError.Text = "";
            lblError.Visible = false;
        }
        private void ResetInputColors()
        {
            txtUsername.BackColor = C_INPUT;
            txtPassword.BackColor = C_INPUT;
        }
        // ════════════════════════════════════════════════════════════════════════
        //  KAPAT
        // ════════════════════════════════════════════════════════════════════════
        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void BtnExit_MouseEnter(object sender, EventArgs e)
        {
            btn_Exit.ForeColor = Color.White;
        }
        private void BtnExit_MouseLeave(object sender, EventArgs e)
        {
            btn_Exit.ForeColor = Color.FromArgb(80, 85, 100);
        }
        // ════════════════════════════════════════════════════════════════════════
        //  SÜRÜKLEME
        // ════════════════════════════════════════════════════════════════════════
        private void Drag_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            _dragging = true;
            var screen = ((Control)sender).PointToScreen(e.Location);
            _dragStart = new Point(screen.X - this.Left, screen.Y - this.Top);
        }
        private void Drag_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_dragging) return;
            var screen = ((Control)sender).PointToScreen(e.Location);
            this.Location = new Point(screen.X - _dragStart.X, screen.Y - _dragStart.Y);
        }
        private void Drag_MouseUp(object sender, MouseEventArgs e) => _dragging = false;
        // ════════════════════════════════════════════════════════════════════════
        //  PAINT
        // ════════════════════════════════════════════════════════════════════════
        private void PnlLeft_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            // Sağ kenar separator
            using (Pen pen = new Pen(C_SEP, 1))
                e.Graphics.DrawLine(pen, p.Width - 1, 0, p.Width - 1, p.Height);
            // Alt sol köşede dekoratif gradient daire
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(-60, p.Height - 160, 200, 200);
                using (PathGradientBrush br = new PathGradientBrush(path))
                {
                    br.CenterColor = Color.FromArgb(30, 79, 110, 247);
                    br.SurroundColors = new[] { Color.Transparent };
                    e.Graphics.FillPath(br, path);
                }
            }
        }
        private void PnlLogoIcon_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundRect(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 10))
            using (LinearGradientBrush br = new LinearGradientBrush(p.ClientRectangle,
                       Color.FromArgb(79, 110, 247), Color.FromArgb(124, 58, 237),
                       LinearGradientMode.ForwardDiagonal))
                e.Graphics.FillPath(br, path);
            using (SolidBrush br = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
            {
                int cx = p.Width / 2, cy = p.Height / 2;
                e.Graphics.FillEllipse(br, cx - 10, cy - 3, 6, 6);
                e.Graphics.FillEllipse(br, cx - 3, cy - 3, 6, 6);
                e.Graphics.FillEllipse(br, cx + 4, cy - 3, 6, 6);
            }
        }
        private void PnlCard_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundRect(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 12))
            {
                using (SolidBrush br = new SolidBrush(C_CARD))
                    e.Graphics.FillPath(br, path);
                using (Pen pen = new Pen(Color.FromArgb(50, 55, 65), 1))
                    e.Graphics.DrawPath(pen, path);
            }
            p.Region = new Region(RoundRect(new Rectangle(0, 0, p.Width, p.Height), 12));
        }
        private static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(r.Right - radius * 2, r.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(r.Right - radius * 2, r.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(r.X, r.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }
        private void btn_Hide_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void btn_Close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}