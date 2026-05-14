using DevExpress.XtraEditors;
using LogoObjectUnityWF.Classes;
using LogoObjectUnityWF.Models;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LogoObjectUnityWF.Forms
{
    public partial class UserForm : Form
    {
        // ── Renkler ──────────────────────────────────────────────────────────────
        private static readonly Color C_SEP = Color.FromArgb(38, 42, 52);
        private static readonly Color C_ACCENT = Color.FromArgb(79, 110, 247);
        private static readonly Color C_SUCCESS = Color.FromArgb(34, 197, 94);
        private static readonly Color C_DANGER = Color.FromArgb(248, 113, 113);
        private static readonly Color C_INPUT = Color.FromArgb(32, 36, 45);
        private static readonly Color C_CARD = Color.FromArgb(22, 25, 31);
        // ── State ────────────────────────────────────────────────────────────────
        private int _editingId = 0;   // 0 = yeni kayıt, >0 = düzenleme
        private bool _dragging;
        private Point _dragStart;
        public UserForm()
        {
            InitializeComponent();
            this.Load += UserForm_Load;
        }
        private void GridUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            if (gridUsers.Columns[e.ColumnIndex].Name == "IsActive")
            {
                bool active = e.Value.ToString() == "1" || e.Value.ToString().ToLower() == "true";
                e.Value = active ? "Aktif" : "Pasif";
                e.CellStyle.ForeColor = active ? C_SUCCESS : C_DANGER;
                e.FormattingApplied = true;
            }
            if (gridUsers.Columns[e.ColumnIndex].Name == "Role")
            {
                e.CellStyle.ForeColor = e.Value.ToString() == "admin"
                    ? Color.FromArgb(130, 160, 255)
                    : Color.FromArgb(190, 195, 210);
                e.FormattingApplied = true;
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  LOAD
        // ════════════════════════════════════════════════════════════════════════
        private void UserForm_Load(object sender, EventArgs e)
        {
            StyleGrid();
            gridUsers.CellFormatting += GridUsers_CellFormatting; // ← buraya taşı
            cmbRole.SelectedIndex = 0;
            chkIsActive.Checked = true;
            LoadGrid();
        }
        // ════════════════════════════════════════════════════════════════════════
        //  GRİD
        // ════════════════════════════════════════════════════════════════════════
        private void StyleGrid()
        {
            DataGridView g = gridUsers;
            g.DefaultCellStyle.BackColor = C_CARD;
            g.DefaultCellStyle.ForeColor = Color.FromArgb(190, 195, 210);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(40, 55, 100);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(220, 225, 255);
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            g.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            g.GridColor = Color.FromArgb(35, 38, 48);
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(19, 21, 26);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(100, 105, 120);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(19, 21, 26);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(25, 28, 35);
        }
        private void LoadGrid()
        {
            DataTable dt = UserManager.GetAll();
            gridUsers.DataSource = null;
            gridUsers.Columns.Clear();
            gridUsers.DataSource = dt;
            // Sütun başlıklarını Türkçeleştir ve ayarla
            SetCol("Id", "ID", 50, false);
            SetCol("Username", "Kullanıcı Adı", 130, true);
            SetCol("FullName", "Ad Soyad", 150, true);
            SetCol("Role", "Rol", 80, true);
            SetCol("Theme", "Tema", 70, false);
            SetCol("IsActive", "Aktif", 60, true);
            SetCol("CreatedAt", "Oluşturuldu", 130, true);
            SetCol("UpdatedAt", "Güncellendi", 130, false);
            // IsActive sütununa renk uygula
        }
        private void SetCol(string name, string header, int width, bool visible)
        {
            if (!gridUsers.Columns.Contains(name)) return;
            gridUsers.Columns[name].HeaderText = header;
            gridUsers.Columns[name].Width = width;
            gridUsers.Columns[name].Visible = visible;
        }
        // ── Satıra tıklanınca forma yükle ────────────────────────────────────────
        private void gridUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = gridUsers.Rows[e.RowIndex];
            _editingId = Convert.ToInt32(row.Cells["Id"].Value);
            txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? "";
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
            txtPassword.Text = "";   // şifre gösterilmez, değiştirilmek istenirse girilir
            cmbRole.SelectedItem = row.Cells["Role"].Value?.ToString() ?? "user";
            chkIsActive.Checked = row.Cells["IsActive"].Value?.ToString() == "1";
            lblFormTitle.Text = "KULLANICI DÜZENLE";
            lblPassword.Text = "Şifre (boş bırakılırsa değişmez)";
        }
        // ════════════════════════════════════════════════════════════════════════
        //  KAYDET
        // ════════════════════════════════════════════════════════════════════════
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            try
            {
                if (_editingId == 0)
                {
                    // Yeni kayıt
                    UserModel model = new UserModel
                    {
                        Username = txtUsername.Text.Trim(),
                        FullName = txtFullName.Text.Trim(),
                        Password = txtPassword.Text,
                        Role = cmbRole.SelectedItem?.ToString() ?? "user",
                        Theme = "dark",   // default
                        IsActive = chkIsActive.Checked
                    };
                    UserManager.CreateUser(model);
                    ShowMsg("Kullanıcı oluşturuldu.", true);
                }
                else
                {
                    // Güncelleme
                    UserModel model = new UserModel
                    {
                        Id = _editingId,
                        Username = txtUsername.Text.Trim(),
                        FullName = txtFullName.Text.Trim(),
                        Password = txtPassword.Text,   // boşsa UpdateUser görmezden gelir
                        Role = cmbRole.SelectedItem?.ToString() ?? "user",
                        Theme = "dark",
                        IsActive = chkIsActive.Checked
                    };
                    UserManager.UpdateUser(model);
                    // Şifre girilmişse ayrıca güncelle
                    if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                        UserManager.ChangePassword(_editingId, txtPassword.Text);
                    ShowMsg("Kullanıcı güncellendi.", true);
                }
                ClearForm();
                LoadGrid();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  AKTİF / PASİF TOGGLE
        // ════════════════════════════════════════════════════════════════════════
        private void btnToggleActive_Click(object sender, EventArgs e)
        {
           if (gridUsers.CurrentRow == null) return;
            int selectedId = Convert.ToInt32(gridUsers.CurrentRow.Cells["Id"].Value);
            bool isActive = gridUsers.CurrentRow.Cells["IsActive"].Value?.ToString() == "1";
            try
            {
                UserManager.SetActive(selectedId, !isActive);
                LoadGrid();
                ClearForm();
                ShowMsg(isActive ? "Kullanıcı pasife alındı." : "Kullanıcı aktife alındı.", true);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "İzin Verilmiyor",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  SİL
        // ════════════════════════════════════════════════════════════════════════
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null) return;
            int selectedId = Convert.ToInt32(gridUsers.CurrentRow.Cells["Id"].Value);
            string selectedName = gridUsers.CurrentRow.Cells["Username"].Value?.ToString();
            DialogResult confirm = XtraMessageBox.Show(
                $"'{selectedName}' kullanıcısını silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
            try
            {
                UserManager.DeleteUser(selectedId);
                LoadGrid();
                ClearForm();
                ShowMsg("Kullanıcı silindi.", true);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  TEMİZLE
        // ════════════════════════════════════════════════════════════════════════
        private void btnClear_Click(object sender, EventArgs e) => ClearForm();
        private void ClearForm()
        {
            _editingId = 0;
            txtUsername.Text = "";
            txtFullName.Text = "";
            txtPassword.Text = "";
            cmbRole.SelectedIndex = 0;
            chkIsActive.Checked = true;
            lblFormTitle.Text = "YENİ KULLANICI";
            lblPassword.Text = "Şifre *";
            ResetInputColors();
        }
        private void ResetInputColors()
        {
            txtUsername.BackColor = C_INPUT;
            txtPassword.BackColor = C_INPUT;
        }
        // ════════════════════════════════════════════════════════════════════════
        //  VALİDASYON
        // ════════════════════════════════════════════════════════════════════════
        private bool ValidateForm()
        {
            ResetInputColors();
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || txtUsername.Text.Trim().Length < 3)
            {
                Warn(txtUsername, "Kullanıcı adı en az 3 karakter olmalıdır.");
                return false;
            }
            // Yeni kayıtta şifre zorunlu
            if (_editingId == 0 && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                Warn(txtPassword, "Şifre boş olamaz.");
                return false;
            }
            // Şifre girilmişse uzunluk kontrolü
            if (!string.IsNullOrWhiteSpace(txtPassword.Text) && txtPassword.Text.Length < 3)
            {
                Warn(txtPassword, "Şifre en az 3 karakter olmalıdır.");
                return false;
            }
            if (cmbRole.SelectedItem == null)
            {
                XtraMessageBox.Show("Rol seçilmedi.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return false;
            }
            return true;
        }
        private void Warn(Control ctrl, string msg)
        {
            ctrl.BackColor = Color.FromArgb(50, 30, 30);
            XtraMessageBox.Show(msg, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ctrl.Focus();
        }
        private void ShowMsg(string msg, bool success)
        {
            // Basit geçici feedback — üretimde StatusBar kullanılabilir
            XtraMessageBox.Show(msg, success ? "Bilgi" : "Hata",
                MessageBoxButtons.OK,
                success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }
        // ════════════════════════════════════════════════════════════════════════
        //  ESC
        // ════════════════════════════════════════════════════════════════════════
        private void UserForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) this.Close();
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
        private void PnlCard_Paint(object sender, PaintEventArgs e)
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
        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}