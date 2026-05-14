using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LogoObjectUnityWF.Classes;
using LogoObjectUnityWF.Models;

namespace LogoObjectUnityWF.Forms
{
    public partial class HomeForm : Form
    {
        // ── Renkler ──────────────────────────────────────────────────────────────
        private static readonly Color C_BG_DARK = Color.FromArgb(26, 29, 35);
        private static readonly Color C_SIDEBAR = Color.FromArgb(19, 21, 26);
        private static readonly Color C_ACCENT = Color.FromArgb(79, 110, 247);
        private static readonly Color C_SEP = Color.FromArgb(38, 42, 52);
        private static readonly Color C_SUCCESS = Color.FromArgb(34, 197, 94);
        private static readonly Color C_DANGER = Color.FromArgb(248, 113, 113);
        // ── Form sürükleme ───────────────────────────────────────────────────────
        private bool _dragging;
        private Point _dragStart;

        public HomeForm()
        {
            InitializeComponent();
            this.Load += HomeForm_Load;
        }
        private void ApplyRoleVisibility()
        {
            bool isAdmin = Session.Current?.IsAdmin == true;
            btnKullanicilar.Visible = isAdmin;
            btnSqlAyarlari.Visible = isAdmin;
            btnLogoAyarlari.Visible = isAdmin;
            lblNavAyarlar.Visible = isAdmin;
            lblNavKullanici.Visible = isAdmin;
        }
        private void LoadStats()
        {
            try
            {
                // Toplam aktarılan fiş sayısı
                // Toplam aktarılan fiş
                object toplam = SqlCRUD.GetScalar(
                    "SELECT COUNT(*) FROM AppLog WHERE Level='INFO' AND Message LIKE '%[FİŞ_AKTARIM]%';");
                // Bu hafta
                object hafta = SqlCRUD.GetScalar(
                    "SELECT COUNT(*) FROM AppLog WHERE Level='INFO' AND Message LIKE '%[FİŞ_AKTARIM]%' " +
                    "AND CreatedAt >= datetime('now', '-7 days', 'localtime');");
                // Bu ay
                object ay = SqlCRUD.GetScalar(
                    "SELECT COUNT(*) FROM AppLog WHERE Level='INFO' AND Message LIKE '%[FİŞ_AKTARIM]%' " +
                    "AND strftime('%Y-%m', CreatedAt) = strftime('%Y-%m', 'now', 'localtime');");

                // Hata
                object hata = SqlCRUD.GetScalar(
                    "SELECT COUNT(*) FROM AppLog WHERE Level='ERROR' AND Message LIKE '%[FİŞ_AKTARIM]%';");
                SetStats(
                    Convert.ToInt32(toplam ?? 0),
                    Convert.ToInt32(hafta ?? 0),
                    Convert.ToInt32(ay ?? 0),
                    Convert.ToInt32(hata ?? 0));
            }
            catch
            {
                SetStats(0, 0, 0, 0);
            }
            CheckLogoConnection();
        }
        private void HomeForm_Load(object sender, EventArgs e)
        {
            PositionTopbarRight();
            this.Resize += (s, ev) => PositionTopbarRight();
            pnlContent.Resize += (s, ev) => LayoutStatCards();
            LayoutStatCards();
            // Nav click eventleri
            btnAnaSayfa.Click += NavButton_Click;
            btnUretimFisleri.Click += NavButton_Click;
            btnKullanicilar.Click += NavButton_Click;
            btnSqlAyarlari.Click += NavButton_Click;
            btnLogoAyarlari.Click += NavButton_Click;
            SetActiveNavButton(btnAnaSayfa);
            // Session'dan kullanıcı bilgilerini yükle
            if (Session.Current != null)
            {
                SetUser(
                    string.IsNullOrWhiteSpace(Session.Current.FullName)
                        ? Session.Current.Username
                        : Session.Current.FullName,
                    Session.Current.IsAdmin ? "Yönetici" : "Kullanıcı");
            }
            // Admin değilse kullanıcı yönetimi ve ayar menülerini gizle
            ApplyRoleVisibility();
            // İstatistikleri yükle
            LoadStats();
            btnRefresh.Click += (s, ev) => LoadStats();
        }
        // ════════════════════════════════════════════════════════════════════════
        //  SÜRÜKLEME  —  pnlTopbar, lblTopbarTitle, lblTopbarSub, pnlLogoArea,
        //                lblAppName bu eventlere bağlı (Designer'da tanımlı)
        // ════════════════════════════════════════════════════════════════════════
        private void DragArea_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _dragging = true;
                _dragStart = e.Location;
                // Child kontrolden koordinatı form'a çevir
                if (sender is Control c)
                    _dragStart = c.PointToScreen(e.Location);
                _dragStart = new Point(_dragStart.X - this.Left, _dragStart.Y - this.Top);
            }
        }
        private void DragArea_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_dragging) return;
            Point screen = (sender is Control c)
                ? c.PointToScreen(e.Location)
                : MousePosition;
            this.Location = new Point(screen.X - _dragStart.X, screen.Y - _dragStart.Y);
        }
        private void DragArea_MouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }
        // ════════════════════════════════════════════════════════════════════════
        //  PENCERE BUTONLARI
        // ════════════════════════════════════════════════════════════════════════
        private void btn_Exit_Click(object sender, EventArgs e)
        {
            Session.Logout();
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }
        private void btn_Hide_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        // × butonu hover'da kırmızıya döner, forecolor da beyaza
        private void BtnExit_MouseEnter(object sender, EventArgs e)
        {
            btn_Exit.ForeColor = Color.White;
        }
        private void BtnExit_MouseLeave(object sender, EventArgs e)
        {
            btn_Exit.ForeColor = Color.FromArgb(130, 135, 150);
        }
        // ════════════════════════════════════════════════════════════════════════
        //  LAYOUT
        // ════════════════════════════════════════════════════════════════════════
        private void PositionTopbarRight()
        {
            // Sağdan sola: × | − | boşluk | ↻ | boşluk | durum
            int right = pnlTopbar.ClientSize.Width;
            int centerY = (pnlTopbar.ClientSize.Height - btn_Exit.Height) / 2;
            btn_Exit.Location = new Point(right - 40, 0);   // tam sağ, topbar yüksekliği kadar
            btn_Hide.Location = new Point(right - 80, 0);
            int refreshX = right - 80 - 8 - 30;               // −'den 8px boşluk
            btnRefresh.Location = new Point(refreshX, (pnlTopbar.ClientSize.Height - 30) / 2);
            // Durum metni + nokta
            lblStatusText.Location = new Point(refreshX - lblStatusText.Width - 14,
                                               (pnlTopbar.ClientSize.Height - lblStatusText.Height) / 2);
            pnlStatusDot.Location = new Point(lblStatusText.Left - 12,
                                               lblStatusText.Top + (lblStatusText.Height - 8) / 2);
        }
        private void LayoutStatCards()
        {
            int available = pnlContent.ClientSize.Width - pnlContent.Padding.Horizontal;
            int gap = 12;
            int cardW = Math.Max(140, (available - gap * 3) / 4);
            int cardH = 96;
            Panel[] cards = { pnlCardToplam, pnlCardHafta, pnlCardAy, pnlCardHata };
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].Location = new Point(i * (cardW + gap), 0);
                cards[i].Size = new Size(cardW, cardH);
            }
            pnlStatCards.Height = cardH;
        }
        // ════════════════════════════════════════════════════════════════════════
        //  PAINT HANDLERLARI
        // ════════════════════════════════════════════════════════════════════════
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
        private void PnlLogoIcon_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundRect(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 7))
            using (LinearGradientBrush br = new LinearGradientBrush(p.ClientRectangle,
                       Color.FromArgb(79, 110, 247), Color.FromArgb(124, 58, 237),
                       LinearGradientMode.ForwardDiagonal))
                e.Graphics.FillPath(br, path);
            using (SolidBrush br = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
            {
                int cx = p.Width / 2, cy = p.Height / 2;
                e.Graphics.FillEllipse(br, cx - 7, cy - 2, 4, 4);
                e.Graphics.FillEllipse(br, cx - 2, cy - 2, 4, 4);
                e.Graphics.FillEllipse(br, cx + 3, cy - 2, 4, 4);
            }
        }
        private void PnlLogoArea_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            using (Pen pen = new Pen(C_SEP, 1))
                e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
        }
        private void PnlSidebar_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            using (Pen pen = new Pen(C_SEP, 1))
                e.Graphics.DrawLine(pen, p.Width - 1, 0, p.Width - 1, p.Height);
        }
        private void PnlSidebarFooter_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            using (Pen pen = new Pen(C_SEP, 1))
                e.Graphics.DrawLine(pen, 0, 0, p.Width, 0);
        }
        private void PnlUserAvatar_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            p.BackColor = Color.Transparent;
            using (SolidBrush br = new SolidBrush(C_ACCENT))
                e.Graphics.FillEllipse(br, 0, 0, p.Width - 1, p.Height - 1);
        }
        private void PnlTopbar_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            using (Pen pen = new Pen(C_SEP, 1))
                e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
        }
        private void PnlStatusDot_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            p.BackColor = Color.Transparent;
            using (SolidBrush br = new SolidBrush(pnlStatusDot.Tag is Color c ? c : C_SUCCESS))
                e.Graphics.FillEllipse(br, 0, 0, p.Width - 1, p.Height - 1);
        }
        private void StatCard_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundRect(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 8))
            {
                e.Graphics.FillPath(new SolidBrush(p.BackColor), path);
                using (Pen pen = new Pen(Color.FromArgb(50, 55, 65), 1))
                    e.Graphics.DrawPath(pen, path);
            }
            p.Region = new Region(RoundRect(new Rectangle(0, 0, p.Width, p.Height), 8));
        }
        private void StatCardDanger_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundRect(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 8))
            {
                e.Graphics.FillPath(new SolidBrush(p.BackColor), path);
                using (Pen pen = new Pen(Color.FromArgb(120, 60, 60), 1))
                    e.Graphics.DrawPath(pen, path);
            }
            using (Pen pen = new Pen(C_DANGER, 3))
                e.Graphics.DrawLine(pen, 1, 8, 1, p.Height - 8);
            p.Region = new Region(RoundRect(new Rectangle(0, 0, p.Width, p.Height), 8));
        }
        // ════════════════════════════════════════════════════════════════════════
        //  NAV — Aktif buton
        // ════════════════════════════════════════════════════════════════════════
        private Button _activeNavBtn;
        private void NavButton_Click(object sender, EventArgs e)
        {
            SetActiveNavButton((Button)sender);
        }
        public void SetActiveNavButton(Button btn)
        {
            Button[] all = { btnAnaSayfa, btnUretimFisleri, btnKullanicilar,
                             btnSqlAyarlari, btnLogoAyarlari };
            foreach (Button b in all)
            {
                b.BackColor = Color.Transparent;
                b.ForeColor = Color.FromArgb(130, 135, 150);
                b.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            }
            btn.BackColor = Color.FromArgb(40, 55, 100);
            btn.ForeColor = Color.FromArgb(220, 225, 255);
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _activeNavBtn = btn;
        }
        public void SetStats(int toplam, int hafta, int ay, int hata)
        {
            lblToplamVal.Text = toplam.ToString();
            lblHaftaVal.Text = hafta.ToString();
            lblAyVal.Text = ay.ToString();
            lblHataVal.Text = hata.ToString();
            lblHataVal.ForeColor = hata > 0 ? C_DANGER : Color.FromArgb(100, 80, 80);
        }
        public void SetUser(string name, string role)
        {
            lblUserName.Text = name;
            lblUserRole.Text = role;
            string initials = "";
            if (!string.IsNullOrWhiteSpace(name))
            {
                string[] parts = name.Trim().Split(' ');
                if (parts.Length >= 2)
                    initials = $"{parts[0][0]}{parts[1][0]}".ToUpper();
                else
                    initials = name.Length >= 2
                        ? name.Substring(0, 2).ToUpper()
                        : name.ToUpper();
            }
            lblAvatarInitials.Text = initials;
            pnlUserAvatar.Invalidate();  // avatar dairesini yeniden çiz
            pnlSidebarFooter.Refresh();  // footer'ı yenile
        }
        public void SetConnectionStatus(bool connected)
        {
            lblStatusText.Text = connected ? "LOGO Bağlı" : "LOGO Bağlı Değil";
            lblStatusText.ForeColor = connected
                ? Color.FromArgb(80, 85, 100)
                : Color.FromArgb(248, 113, 113);
            pnlStatusDot.Tag = connected
                ? Color.FromArgb(34, 197, 94)
                : Color.FromArgb(248, 113, 113);
            pnlStatusDot.Invalidate();
        }
        private void btnSqlAyarlari_Click(object sender, EventArgs e)
        {
            using (SQLSettingsForm frm = new SQLSettingsForm())
            {
                frm.ShowDialog(this);
            }
        }
        private void btnLogoAyarlari_Click(object sender, EventArgs e)
        {
            if (Session.Current?.IsAdmin != true) return;
            using (LogoSettingsForm frm = new LogoSettingsForm())
                frm.ShowDialog(this);
            // Form kapanınca durumu yenile
            CheckLogoConnection();
        }
        private void CheckLogoConnection()
        {
            try
            {
                LogoSettingsModel logo = SqlCRUD.LoadLogoSettings();
                SetConnectionStatus(logo.IsConfigured);
            }
            catch
            {
                SetConnectionStatus(false);
            }
        }
        private void btnKullanicilar_Click(object sender, EventArgs e)
        {
            using (UserForm frm = new UserForm())
            {
                frm.ShowDialog(this);
            }
            // Form kapandıktan sonra session'daki kullanıcıyı DB'den taze çek
            if (Session.Current != null)
            {
                UserModel fresh = UserManager.GetById(Session.Current.Id);
                if (fresh != null)
                {
                    Session.Login(fresh); // session'ı güncelle
                    SetUser(
                        string.IsNullOrWhiteSpace(fresh.FullName)
                            ? fresh.Username
                            : fresh.FullName,
                        fresh.IsAdmin ? "Yönetici" : "Kullanıcı");
                }
            }
        }
        private void HomeForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Eğer session hâlâ aktifse (logout değil, direkt kapatma)
            // uygulamayı tamamen kapat
            Session.Logout();
            Application.Exit();
        }
        private void btnUretimFisleri_Click(object sender, EventArgs e)
        {
            using (ProductionLogoForm frm = new ProductionLogoForm())
                frm.ShowDialog(this);
            // Form kapanınca istatistikleri yenile
            LoadStats();
        }
        private void btn_Log_Click(object sender, EventArgs e)
        {
            using (LogForm frm = new LogForm())
                frm.ShowDialog(this);
            LoadStats();
        }
    }
}