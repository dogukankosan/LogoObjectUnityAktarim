using DevExpress.XtraEditors;
using LogoObjectUnityWF.Classes;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LogoObjectUnityWF.Forms
{
    public partial class LicenseForm : Form
    {
        private static readonly Color C_SEP = Color.FromArgb(38, 42, 52);
        private static readonly Color C_DANGER = Color.FromArgb(248, 113, 113);
        private static readonly Color C_CARD = Color.FromArgb(22, 25, 31);
        private bool _dragging;
        private Point _dragStart;
        // Lisans geçerliyse true dönecek — Program.cs kontrol eder
        public bool LicenseValid { get; private set; } = false;
        public LicenseForm(string message, string hardwareId)
        {
            InitializeComponent();
            this.Load += (s, e) =>
            {
                lblDetailMsg.Text = message;
                txtHardwareId.Text = hardwareId;
            };
        }
        // ── Kopyala ──────────────────────────────────────────────────────────
        private void btnCopy_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(txtHardwareId.Text);
                btnCopy.Text = "✓ Kopyalandı";
                btnCopy.BackColor = Color.FromArgb(34, 120, 70);
                // 2 saniye sonra geri dön
                Timer timer = new Timer { Interval = 2000 };
                timer.Tick += (s, ev) =>
                {
                    btnCopy.Text = "Kopyala";
                    btnCopy.BackColor = Color.FromArgb(79, 110, 247);
                    timer.Stop();
                    timer.Dispose();
                };
                timer.Start();
            }
            catch { }
        }
        // ── Tekrar Dene ───────────────────────────────────────────────────────
        private void btnRetry_Click(object sender, EventArgs e)
        {
            btnRetry.Enabled = false;
            btnRetry.Text = "Kontrol ediliyor...";
            try
            {
                LicenseResult result = LicenseChecker.Check();
                if (result.Gecerli)
                {
                    LicenseValid = true;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    lblDetailMsg.Text = result.Mesaj;
                    XtraMessageBox.Show(result.Mesaj, "Lisans Geçersiz",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                btnRetry.Enabled = true;
                btnRetry.Text = "↻  Tekrar Dene";
            }
        }
        // ── Çıkış ────────────────────────────────────────────────────────────
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        // ── Sürükleme ─────────────────────────────────────────────────────────
        private void Drag_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            _dragging = true;
            Point screen = ((Control)sender).PointToScreen(e.Location);
            _dragStart = new Point(screen.X - this.Left, screen.Y - this.Top);
        }
        private void Drag_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_dragging) return;
            Point screen = ((Control)sender).PointToScreen(e.Location);
            this.Location = new Point(screen.X - _dragStart.X, screen.Y - _dragStart.Y);
        }
        private void Drag_MouseUp(object sender, MouseEventArgs e) => _dragging = false;
        // ── Paint ─────────────────────────────────────────────────────────────
        private void PnlTopbar_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            using (Pen pen = new Pen(C_SEP, 1))
                e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
        }
        private void PnlIcon_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            p.BackColor = Color.Transparent;
            using (SolidBrush br = new SolidBrush(C_DANGER))
                e.Graphics.FillEllipse(br, 0, 0, p.Width - 1, p.Height - 1);
        }
        private void PnlHwBox_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundRect(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 8))
            using (SolidBrush br = new SolidBrush(C_CARD))
            {
                e.Graphics.FillPath(br, path);
                using (Pen pen = new Pen(Color.FromArgb(50, 55, 65), 1))
                    e.Graphics.DrawPath(pen, path);
            }
            p.Region = new Region(RoundRect(new Rectangle(0, 0, p.Width, p.Height), 8));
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
    }
}