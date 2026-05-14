using DevExpress.XtraEditors;
using LogoObjectUnityWF.Classes;
using LogoObjectUnityWF.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LogoObjectUnityWF.Forms
{
    public partial class LogoSettingsForm : Form
    {
        // ── Renkler ──────────────────────────────────────────────────────────────
        private static readonly Color C_SEP = Color.FromArgb(38, 42, 52);
        private static readonly Color C_SUCCESS = Color.FromArgb(34, 197, 94);
        private static readonly Color C_DANGER = Color.FromArgb(248, 113, 113);
        private static readonly Color C_WARN = Color.FromArgb(251, 191, 36);
        private static readonly Color C_NEUTRAL = Color.FromArgb(80, 85, 100);
        // ── Sürükleme ────────────────────────────────────────────────────────────
        private bool _dragging;
        private Point _dragStart;
        // ── SQL bağlantısı (form boyunca kullanılır) ─────────────────────────────
        private SqlSettingsModel _sqlSettings;
        public LogoSettingsForm()
        {
            InitializeComponent();
            this.Load += LogoSettingsForm_Load;
        }
        // ════════════════════════════════════════════════════════════════════════
        //  LOAD
        // ════════════════════════════════════════════════════════════════════════
        private void LogoSettingsForm_Load(object sender, EventArgs e)
        {
            // SQL ayarları yapılmış mı kontrol et
            _sqlSettings = SqlCRUD.LoadSqlSettings();
            if (!_sqlSettings.IsConfigured)
            {
                XtraMessageBox.Show(
                    "LOGO ayarlarına geçmeden önce SQL Server ayarlarını tamamlayınız.",
                    "SQL Bağlantısı Gerekli",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            // SQL bağlantısını test et
            try
            {
                using (SqlConnection conn = new SqlConnection(_sqlSettings.ToConnectionString(timeoutSec: 5)))
                    conn.Open();
            }
            catch
            {
                XtraMessageBox.Show(
                    "SQL Server bağlantısı kurulamadı.\nLütfen önce SQL ayarlarını kontrol ediniz.",
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                this.Close();
                return;
            }
            // FirmaDB otomatik doldur (SQL ayarlarındaki database)
            txtFirmaDB.Text = _sqlSettings.Database;
            // Kayıtlı LOGO ayarlarını yükle
            LoadSettings();
        }
        private void LoadSettings()
        {
            try
            {
                LogoSettingsModel model = SqlCRUD.LoadLogoSettings();
                txtSetupPath.Text = model.SetupPath;
                txtUsername.Text = model.Username;
                txtPassword.Text = model.Password;       // şifreli göster (PasswordChar aktif)
                txtFirmaNo.Text = model.FirmaNo;        // "045" gibi
                txtDonemNo.Text = model.DonemNo;        // "05" gibi
                // FirmaDB zaten SQL'den dolduruldu, model değeri varsa override et
                if (!string.IsNullOrWhiteSpace(model.FirmaDB))
                    txtFirmaDB.Text = model.FirmaDB;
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
        // ════════════════════════════════════════════════════════════════════════
        //  GÖZAT — Setup Path seçici
        // ════════════════════════════════════════════════════════════════════════
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = "LOGO kurulum klasörünü seçin";
                dlg.ShowNewFolderButton = false;
                if (!string.IsNullOrWhiteSpace(txtSetupPath.Text))
                    dlg.SelectedPath = txtSetupPath.Text;
                if (dlg.ShowDialog() == DialogResult.OK)
                    txtSetupPath.Text = dlg.SelectedPath;
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  USERNAME LEAVE — L_CAPIUSER kontrolü
        // ════════════════════════════════════════════════════════════════════════
        private void txtUsername_Leave(object sender, EventArgs e)
        {
            string uname = txtUsername.Text.Trim();
            if (string.IsNullOrWhiteSpace(uname)) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(_sqlSettings.ToConnectionString()))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM L_CAPIUSER WHERE BLOCKED=0 AND NAME=@name", conn))
                    {
                        cmd.Parameters.AddWithValue("@name", uname);
                        int count = (int)cmd.ExecuteScalar();
                        if (count == 0)
                        {
                            SetStatus($"'{uname}' kullanıcısı L_CAPIUSER'da bulunamadı veya bloklu.", false);
                            txtUsername.BackColor = Color.FromArgb(50, 30, 30);
                        }
                        else
                        {
                            SetStatus($"'{uname}' kullanıcısı doğrulandı.", true);
                            txtUsername.BackColor = Color.FromArgb(32, 36, 45);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Kullanıcı kontrolü yapılamadı: {ex.Message}", false);
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  FİRMANO LEAVE — pad & doğrula
        // ════════════════════════════════════════════════════════════════════════
        private void txtFirmaNo_Leave(object sender, EventArgs e)
        {
            string raw = txtFirmaNo.Text.Trim();
            if (string.IsNullOrWhiteSpace(raw)) return;
            if (!int.TryParse(raw, out int firmaInt) || firmaInt < 1 || firmaInt > 999)
            {
                SetStatus("Firma No 1-999 arasında olmalıdır.", false);
                txtFirmaNo.BackColor = Color.FromArgb(50, 30, 30);
                return;
            }
            // 3 haneye pad: 5→005, 45→045, 555→555
            string padded = firmaInt.ToString().PadLeft(3, '0');
            txtFirmaNo.Text = padded;
            txtFirmaNo.BackColor = Color.FromArgb(32, 36, 45);
            // L_CAPIPERIOD doğrula
            ValidateFirmaDonem();
        }
        // ════════════════════════════════════════════════════════════════════════
        //  DÖNEMNO LEAVE — pad & doğrula
        // ════════════════════════════════════════════════════════════════════════
        private void txtDonemNo_Leave(object sender, EventArgs e)
        {
            string raw = txtDonemNo.Text.Trim();
            if (string.IsNullOrWhiteSpace(raw)) return;
            if (!int.TryParse(raw, out int donemInt) || donemInt < 1 || donemInt > 99)
            {
                SetStatus("Dönem No 1-99 arasında olmalıdır.", false);
                txtDonemNo.BackColor = Color.FromArgb(50, 30, 30);
                return;
            }
            // 2 haneye pad: 5→05, 12→12
            string padded = donemInt.ToString().PadLeft(2, '0');
            txtDonemNo.Text = padded;
            txtDonemNo.BackColor = Color.FromArgb(32, 36, 45);
            ValidateFirmaDonem();
        }
        /// <summary>
        /// L_CAPIPERIOD tablosunda FIRMNR ve NR kontrolü.
        /// SQLite'da 045/05 şeklinde tutulur; SQL sorgusunda int olarak gönderilir.
        /// </summary>
        private void ValidateFirmaDonem()
        {
            string firmaStr = txtFirmaNo.Text.Trim();
            string donemStr = txtDonemNo.Text.Trim();
            if (string.IsNullOrWhiteSpace(firmaStr) || string.IsNullOrWhiteSpace(donemStr)) return;
            if (!int.TryParse(firmaStr, out int firmaInt)) return;
            if (!int.TryParse(donemStr, out int donemInt)) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(_sqlSettings.ToConnectionString()))
                {
                    conn.Open();
                    // SQL'de FIRMNR=45 (int), NR=5 (int) — pad'siz sorguluyoruz
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM L_CAPIPERIOD WHERE FIRMNR=@firma AND NR=@donem", conn))
                    {
                        cmd.Parameters.AddWithValue("@firma", firmaInt);
                        cmd.Parameters.AddWithValue("@donem", donemInt);
                        int count = (int)cmd.ExecuteScalar();
                        if (count == 0)
                        {
                            SetStatus(
                                $"Firma {firmaStr} / Dönem {donemStr} L_CAPIPERIOD'da bulunamadı.",
                                false);
                            txtFirmaNo.BackColor = Color.FromArgb(50, 30, 30);
                            txtDonemNo.BackColor = Color.FromArgb(50, 30, 30);
                        }
                        else
                        {
                            SetStatus(
                                $"Firma {firmaStr} / Dönem {donemStr} doğrulandı.",
                                true);
                            txtFirmaNo.BackColor = Color.FromArgb(32, 36, 45);
                            txtDonemNo.BackColor = Color.FromArgb(32, 36, 45);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Firma/Dönem kontrolü yapılamadı: {ex.Message}", false);
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  VALİDASYON
        // ════════════════════════════════════════════════════════════════════════
        private bool ValidateAll()
        {
            if (string.IsNullOrWhiteSpace(txtSetupPath.Text))
            { Warn(txtSetupPath, "Setup yolu seçilmedi."); return false; }
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            { Warn(txtUsername, "Kullanıcı adı boş olamaz."); return false; }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            { Warn(txtPassword, "Şifre boş olamaz."); return false; }
            if (string.IsNullOrWhiteSpace(txtFirmaNo.Text))
            { Warn(txtFirmaNo, "Firma No boş olamaz."); return false; }
            if (string.IsNullOrWhiteSpace(txtDonemNo.Text))
            { Warn(txtDonemNo, "Dönem No boş olamaz."); return false; }
            // Kullanıcı L_CAPIUSER'da var mı — son kontrol
            try
            {
                using (SqlConnection conn = new SqlConnection(_sqlSettings.ToConnectionString()))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM L_CAPIUSER WHERE BLOCKED=0 AND NAME=@name", conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtUsername.Text.Trim());
                        int count = (int)cmd.ExecuteScalar();
                        if (count == 0)
                        {
                            Warn(txtUsername,
                                $"'{txtUsername.Text.Trim()}' kullanıcısı L_CAPIUSER'da bulunamadı.");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Kullanıcı doğrulama hatası:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            // Firma/Dönem L_CAPIPERIOD'da var mı — son kontrol
            if (!int.TryParse(txtFirmaNo.Text, out int firmaInt))
            {
                Warn(txtFirmaNo, "Firma No geçerli bir sayı değil.");
                return false;
            }
            if (!int.TryParse(txtDonemNo.Text, out int donemInt))
            {
                Warn(txtDonemNo, "Dönem No geçerli bir sayı değil.");
                return false;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(_sqlSettings.ToConnectionString()))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM L_CAPIPERIOD WHERE FIRMNR=@firma AND NR=@donem", conn))
                    {
                        cmd.Parameters.AddWithValue("@firma", firmaInt);
                        cmd.Parameters.AddWithValue("@donem", donemInt);
                        int count = (int)cmd.ExecuteScalar();
                        if (count == 0)
                        {
                            XtraMessageBox.Show(
                                $"Firma {txtFirmaNo.Text} / Dönem {txtDonemNo.Text} L_CAPIPERIOD'da bulunamadı.",
                                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Firma/Dönem doğrulama hatası:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private void Warn(Control ctrl, string msg)
        {
            XtraMessageBox.Show(msg, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ctrl.Focus();
        }
        // ════════════════════════════════════════════════════════════════════════
        //  KAYDET
        // ════════════════════════════════════════════════════════════════════════
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateAll()) return;
            try
            {
                // FirmaNo: "045" → SQLite'da "045" olarak kaydedilir
                // DonemNo: "05"  → SQLite'da "05"  olarak kaydedilir
                // Tüm alanlar DatabaseManager.Encrypt ile şifrelenir (SaveLogoSettings içinde)
                SqlCRUD.SaveLogoSettings(
                    txtSetupPath.Text.Trim(),
                    txtUsername.Text.Trim(),
                    txtPassword.Text,
                    txtFirmaNo.Text.Trim(),   // zaten padlenmiş: "045"
                    txtDonemNo.Text.Trim(),   // zaten padlenmiş: "05"
                    txtFirmaDB.Text.Trim());
                SetStatus("LOGO ayarları başarıyla kaydedildi.", true);
                XtraMessageBox.Show("LOGO ayarları kaydedildi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                SetStatus($"Kayıt hatası: {ex.Message}", false);
                XtraMessageBox.Show($"Kayıt sırasında hata:\n{ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  İPTAL / ESC
        // ════════════════════════════════════════════════════════════════════════
        private void LogoSettingsForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) this.Close();
        }
        // ════════════════════════════════════════════════════════════════════════
        //  STATUS
        // ════════════════════════════════════════════════════════════════════════
        private void SetStatus(string message, bool? success)
        {
            lblStatusText.Text = message;
            Color fg, bg;
            if (success == true)
            {
                fg = C_SUCCESS;
                bg = Color.FromArgb(20, 34, 197, 94);
                pnlStatusDot.BackColor = C_SUCCESS;
            }
            else if (success == false)
            {
                fg = C_DANGER;
                bg = Color.FromArgb(20, 248, 113, 113);
                pnlStatusDot.BackColor = C_DANGER;
            }
            else
            {
                fg = C_WARN;
                bg = Color.FromArgb(20, 251, 191, 36);
                pnlStatusDot.BackColor = C_WARN;
            }
            lblStatusText.ForeColor = fg;
            pnlStatus.BackColor = bg;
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
            var screen = ((Control)sender).PointToScreen(e.Location);
            this.Location = new Point(screen.X - _dragStart.X, screen.Y - _dragStart.Y);
        }
        private void Drag_MouseUp(object sender, MouseEventArgs e) => _dragging = false;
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
            using (var path = RoundRect(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 6))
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
        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}