using DevExpress.XtraEditors;
using LogoObjectUnityWF.Classes;
using LogoObjectUnityWF.Models;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LogoObjectUnityWF.Forms
{
    public partial class SQLSettingsForm : Form
    {
        // ── Renkler ──────────────────────────────────────────────────────────────
        private static readonly Color C_SEP = Color.FromArgb(38, 42, 52);
        private static readonly Color C_SUCCESS = Color.FromArgb(34, 197, 94);
        private static readonly Color C_DANGER = Color.FromArgb(248, 113, 113);
        private static readonly Color C_NEUTRAL = Color.FromArgb(80, 85, 100);
        // ── Sürükleme ────────────────────────────────────────────────────────────
        private bool _dragging;
        private Point _dragStart;
        public SQLSettingsForm()
        {
            InitializeComponent();
            this.Load += SQLSettingsForm_Load;
        }
        private void SQLSettingsForm_Load(object sender, EventArgs e)
        {
            LoadSettings();
        }
        // ════════════════════════════════════════════════════════════════════════
        //  LOAD / SAVE
        // ════════════════════════════════════════════════════════════════════════
        private void LoadSettings()
        {
            try
            {
                SqlSettingsModel model = SqlCRUD.LoadSqlSettings();
                txtServer.Text = model.Server;
                txtDatabase.Text = model.Database;
                txtUsername.Text = model.Username;
                txtPassword.Text = model.Password;
                if (model.IsConfigured)
                    SetStatus("Kayıtlı ayarlar yüklendi.", true);
                else
                    SetStatus("Henüz yapılandırılmamış.", false);
            }
            catch (Exception ex)
            {
                SetStatus($"Ayarlar yüklenemedi: {ex.Message}", false);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Validate()) return;
            SetStatus("Bağlantı test ediliyor...", null);
            btnSave.Enabled = false;
            btnSave.Text = "Kontrol ediliyor...";
            try
            {
                var model = new SqlSettingsModel
                {
                    Server = txtServer.Text.Trim(),
                    Database = txtDatabase.Text.Trim(),
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text
                };
                using (SqlConnection conn = new SqlConnection(model.ToConnectionString(timeoutSec: 10)))
                {
                    conn.Open();
                    // L_CAPIFIRM kontrolü — conn açıkken aynı using içinde
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM L_CAPIFIRM", conn))
                    {
                        int firmCount;
                        try { firmCount = (int)cmd.ExecuteScalar(); }
                        catch (SqlException)
                        {
                            SetStatus("L_CAPIFIRM tablosu bulunamadı.", false);
                            XtraMessageBox.Show(
                                "Seçilen veritabanında L_CAPIFIRM tablosu bulunamadı.\nLütfen geçerli bir LOGO veritabanı seçiniz.",
                                "Geçersiz Veritabanı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;   // finally btnSave'i düzeltir
                        }
                        if (firmCount == 0)
                        {
                            SetStatus("L_CAPIFIRM tablosu boş.", false);
                            XtraMessageBox.Show(
                                "L_CAPIFIRM tablosu boş.\nLütfen geçerli bir LOGO veritabanı seçiniz.",
                                "Geçersiz Veritabanı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
                // Her şey tamam — kaydet
                SqlCRUD.SaveSqlSettings(model.Server, model.Database, model.Username, model.Password);
                SetStatus($"Kaydedildi — {model.Server} / {model.Database}", true);
                XtraMessageBox.Show("SQL Server ayarları kaydedildi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                SetStatus($"Bağlantı hatası: {ex.Message}", false);
                XtraMessageBox.Show($"Bağlantı kurulamadı, ayarlar kaydedilmedi:\n{ex.Message}",
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                SetStatus($"Hata: {ex.Message}", false);
                XtraMessageBox.Show($"Beklenmeyen hata:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
                btnSave.Text = "Kaydet";
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  VALİDASYON
        // ════════════════════════════════════════════════════════════════════════
        private new bool Validate()
        {
            if (string.IsNullOrWhiteSpace(txtServer.Text))
            {
                Warn(txtServer, "Sunucu adı boş olamaz.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtDatabase.Text))
            {
                Warn(txtDatabase, "Veritabanı adı boş olamaz.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                Warn(txtUsername, "Kullanıcı adı boş olamaz.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                Warn(txtPassword, "Şifre boş olamaz.");
                return false;
            }
            return true;
        }
        private void Warn(TextBox txt, string msg)
        {
            XtraMessageBox.Show(msg, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txt.Focus();
        }
        // ════════════════════════════════════════════════════════════════════════
        //  STATUS BAR
        //  success: true=yeşil, false=kırmızı, null=sarı (bekliyor)
        // ════════════════════════════════════════════════════════════════════════
        private void SetStatus(string message, bool? success)
        {
            lblStatusText.Text = message;
            if (success == true)
            {
                lblStatusText.ForeColor = C_SUCCESS;
                pnlStatusDot.BackColor = C_SUCCESS;
                pnlStatus.BackColor = Color.FromArgb(20, 34, 197, 94);
            }
            else if (success == false)
            {
                lblStatusText.ForeColor = C_DANGER;
                pnlStatusDot.BackColor = C_DANGER;
                pnlStatus.BackColor = Color.FromArgb(20, 248, 113, 113);
            }
            else // null = bekliyor
            {
                lblStatusText.ForeColor = Color.FromArgb(251, 191, 36);
                pnlStatusDot.BackColor = Color.FromArgb(251, 191, 36);
                pnlStatus.BackColor = Color.FromArgb(20, 251, 191, 36);
            }
            pnlStatusDot.Invalidate();
            pnlStatus.Invalidate();
        }
        // ════════════════════════════════════════════════════════════════════════
        //  SÜRÜKLEME
        // ════════════════════════════════════════════════════════════════════════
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
        private void Drag_MouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }
        // ════════════════════════════════════════════════════════════════════════
        //  PAINT
        // ════════════════════════════════════════════════════════════════════════
        private void PnlTopbar_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            using (Pen pen = new Pen(C_SEP, 1))
                e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
        }
        private void PnlStatus_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = RoundRect(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 6))
            using (SolidBrush br = new SolidBrush(p.BackColor))
            {
                e.Graphics.FillPath(br, path);
                using (Pen pen = new Pen(Color.FromArgb(40, lblStatusText.ForeColor), 1))
                    e.Graphics.DrawPath(pen, path);
            }
            p.Region = new Region(RoundRect(new Rectangle(0, 0, p.Width, p.Height), 6));
        }
        private void PnlStatusDot_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            p.BackColor = Color.Transparent;
            using (SolidBrush br = new SolidBrush(pnlStatusDot.BackColor == Color.Transparent
                ? C_NEUTRAL : pnlStatusDot.BackColor))
                e.Graphics.FillEllipse(br, 0, 0, p.Width - 1, p.Height - 1);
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
        private void btn_Canceled_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void SQLSettingsForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode==Keys.Escape)
                this.Close();
        }
        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}