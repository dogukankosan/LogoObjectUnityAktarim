using DevExpress.XtraEditors;
using LogoObjectUnityWF.Classes;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace LogoObjectUnityWF.Forms
{
    public partial class LogForm : Form
    {
        // ── Renkler ──────────────────────────────────────────────────────────────
        private static readonly Color C_SEP = Color.FromArgb(38, 42, 52);
        private static readonly Color C_SUCCESS = Color.FromArgb(34, 197, 94);
        private static readonly Color C_DANGER = Color.FromArgb(248, 113, 113);
        private static readonly Color C_WARN = Color.FromArgb(251, 191, 36);
        private static readonly Color C_CARD = Color.FromArgb(22, 25, 31);
        // ── Sürükleme ────────────────────────────────────────────────────────────
        private bool _dragging;
        private Point _dragStart;
        // ── Tüm checkbox seç/kaldır takibi ──────────────────────────────────────
        private bool _allChecked = false;
        public LogForm()
        {
            InitializeComponent();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            this.Load += LogForm_Load;
        }
        // ════════════════════════════════════════════════════════════════════════
        //  LOAD
        // ════════════════════════════════════════════════════════════════════════
        private void LogForm_Load(object sender, EventArgs e)
        {
            StyleGrid();
            gridLog.CellFormatting += GridLog_CellFormatting;
            LoadLogs();
        }
        // ════════════════════════════════════════════════════════════════════════
        //  GRİD STİL
        // ════════════════════════════════════════════════════════════════════════
        private void StyleGrid()
        {
            var g = gridLog;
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
        private void GridLog_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (gridLog.Columns[e.ColumnIndex].Name != "colLevel") return;
            if (e.Value == null) return;
            switch (e.Value.ToString().ToUpper())
            {
                case "ERROR":
                    e.CellStyle.ForeColor = C_DANGER;
                    break;
                case "WARN":
                    e.CellStyle.ForeColor = C_WARN;
                    break;
                case "INFO":
                    e.CellStyle.ForeColor = C_SUCCESS;
                    break;
            }
            e.FormattingApplied = true;
        }
        // ════════════════════════════════════════════════════════════════════════
        //  VERİ YÜKLE
        // ════════════════════════════════════════════════════════════════════════
        private void LoadLogs(string levelFilter = null, DateTime? from = null, DateTime? to = null)
        {
            try
            {
                string sql = "SELECT Id, Level, Message, Detail, CreatedAt FROM AppLog WHERE 1=1";
                List<QueryParam> parms = new List<QueryParam>();
                if (!string.IsNullOrWhiteSpace(levelFilter) && levelFilter != "Tümü")
                {
                    sql += " AND Level = @lv";
                    parms.Add(new QueryParam("@lv", levelFilter.ToUpper()));
                }
                if (from.HasValue)
                {
                    sql += " AND CreatedAt >= @from";
                    parms.Add(new QueryParam("@from", from.Value.ToString("yyyy-MM-dd") + " 00:00:00"));
                }
                if (to.HasValue)
                {
                    sql += " AND CreatedAt <= @to";
                    parms.Add(new QueryParam("@to", to.Value.ToString("yyyy-MM-dd") + " 23:59:59"));
                }
                sql += " ORDER BY Id DESC LIMIT 2000;";
                DataTable dt = SqlCRUD.GetTable(sql, parms.ToArray());
                gridLog.DataSource = null;
                // DataGridView'e DataTable bağlamak yerine satır satır ekle (checkbox için)
                gridLog.Rows.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    int idx = gridLog.Rows.Add();
                    gridLog.Rows[idx].Cells["colCheck"].Value = false;
                    gridLog.Rows[idx].Cells["colId"].Value = row["Id"];
                    gridLog.Rows[idx].Cells["colLevel"].Value = row["Level"];
                    gridLog.Rows[idx].Cells["colMessage"].Value = row["Message"];
                    gridLog.Rows[idx].Cells["colDetail"].Value = row["Detail"] == DBNull.Value ? "" : row["Detail"];
                    gridLog.Rows[idx].Cells["colCreatedAt"].Value = row["CreatedAt"];
                }
                lblRowCount.Text = $"Kayıt: {gridLog.Rows.Count}";
                _allChecked = false;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Log yüklenemedi:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  FİLTRELE
        // ════════════════════════════════════════════════════════════════════════
        private void btnFilter_Click(object sender, EventArgs e)
        {
            string level = cmbLevel.SelectedItem?.ToString();
            LoadLogs(level, dtpFrom.Value.Date, dtpTo.Value.Date);
        }
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            cmbLevel.SelectedIndex = 0;
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
            LoadLogs();
        }
        // ════════════════════════════════════════════════════════════════════════
        //  CHECKBOX BAŞLIĞA TIKLAYINCA TÜMÜNÜ SEÇ / KALDIR
        // ════════════════════════════════════════════════════════════════════════
        private void gridLog_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (gridLog.Columns[e.ColumnIndex].Name != "colCheck") return;
            _allChecked = !_allChecked;
            foreach (DataGridViewRow row in gridLog.Rows)
                row.Cells["colCheck"].Value = _allChecked;
            gridLog.RefreshEdit();
        }
        // ════════════════════════════════════════════════════════════════════════
        //  SEÇİLENLERİ SİL
        // ════════════════════════════════════════════════════════════════════════
        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            List<int> ids = new List<int>();
            foreach (DataGridViewRow row in gridLog.Rows)
            {
                if (row.Cells["colCheck"].Value is bool b && b)
                {
                    if (int.TryParse(row.Cells["colId"].Value?.ToString(), out int id))
                        ids.Add(id);
                }
            }
            if (ids.Count == 0)
            {
                XtraMessageBox.Show("Silinecek kayıt seçilmedi.\nCheckbox ile satırları işaretleyin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult confirm = XtraMessageBox.Show(
                $"{ids.Count} kayıt silinecek. Emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
            try
            {
                int deleted = 0;
                foreach (int id in ids)
                {
                    SqlCRUD.Delete("AppLog", new QueryParam("@Id", id));
                    deleted++;
                }
                XtraMessageBox.Show($"{deleted} kayıt silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnFilter_Click(null, null);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Silme hatası:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  TÜMÜNÜ SİL
        // ════════════════════════════════════════════════════════════════════════
        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            DialogResult confirm = XtraMessageBox.Show(
                "Ekrandaki TÜM filtrelenmiş log kayıtları silinecek!\nEmin misiniz?",
                "Dikkat", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;
            try
            {
                // Mevcut filtreye göre sil
                string sql = "DELETE FROM AppLog WHERE 1=1";
                List<QueryParam> parms = new List<QueryParam>();
                string level = cmbLevel.SelectedItem?.ToString();
                if (!string.IsNullOrWhiteSpace(level) && level != "Tümü")
                {
                    sql += " AND Level = @lv";
                    parms.Add(new QueryParam("@lv", level.ToUpper()));
                }
                sql += " AND CreatedAt >= @from AND CreatedAt <= @to;";
                parms.Add(new QueryParam("@from", dtpFrom.Value.ToString("yyyy-MM-dd") + " 00:00:00"));
                parms.Add(new QueryParam("@to", dtpTo.Value.ToString("yyyy-MM-dd") + " 23:59:59"));
                int affected = SqlCRUD.Execute(sql, parms.ToArray());
                XtraMessageBox.Show($"{affected} kayıt silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnFilter_Click(null, null);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Silme hatası:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  EXCEL'E AL
        // ════════════════════════════════════════════════════════════════════════
        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (gridLog.Rows.Count == 0)
            {
                XtraMessageBox.Show("Dışa aktarılacak kayıt yok.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "Excel Olarak Kaydet";
                dlg.Filter = "Excel Dosyası (*.xlsx)|*.xlsx";
                dlg.FileName = $"AppLog_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    using (ExcelPackage pkg = new ExcelPackage())
                    {
                        ExcelWorksheet ws = pkg.Workbook.Worksheets.Add("Loglar");
                        // Başlıklar
                        string[] headers = { "ID", "Seviye", "Mesaj", "Detay", "Tarih" };
                        for (int c = 0; c < headers.Length; c++)
                        {
                            ws.Cells[1, c + 1].Value = headers[c];
                            ws.Cells[1, c + 1].Style.Font.Bold = true;
                        }
                        // Satırlar
                        int rowIdx = 2;
                        foreach (DataGridViewRow row in gridLog.Rows)
                        {
                            ws.Cells[rowIdx, 1].Value = row.Cells["colId"].Value;
                            ws.Cells[rowIdx, 2].Value = row.Cells["colLevel"].Value;
                            ws.Cells[rowIdx, 3].Value = row.Cells["colMessage"].Value;
                            ws.Cells[rowIdx, 4].Value = row.Cells["colDetail"].Value;
                            ws.Cells[rowIdx, 5].Value = row.Cells["colCreatedAt"].Value;
                            // Level rengini Excel'e de yansıt
                            string lvl = row.Cells["colLevel"].Value?.ToString()?.ToUpper();
                            if (lvl == "ERROR")
                                ws.Cells[rowIdx, 2].Style.Font.Color.SetColor(Color.FromArgb(248, 113, 113));
                            else if (lvl == "WARN")
                                ws.Cells[rowIdx, 2].Style.Font.Color.SetColor(Color.FromArgb(251, 191, 36));
                            else if (lvl == "INFO")
                                ws.Cells[rowIdx, 2].Style.Font.Color.SetColor(Color.FromArgb(34, 197, 94));
                            rowIdx++;
                        }
                        ws.Cells.AutoFitColumns();
                        pkg.SaveAs(new FileInfo(dlg.FileName));
                    }
                    DialogResult openConfirm = XtraMessageBox.Show(
                         $"{gridLog.Rows.Count} kayıt Excel'e aktarıldı. Şimdi açmak ister misiniz?",
                         "Bilgi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (openConfirm == DialogResult.Yes)
                    {
                        try
                        {
                           Process.Start(dlg.FileName);
                        }
                        catch
                        {
                            XtraMessageBox.Show("Dosya açılamadı. Lütfen manuel olarak açın.",
                                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show($"Excel oluşturulamadı:\n{ex.Message}", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  ESC
        // ════════════════════════════════════════════════════════════════════════
        private void LogForm_KeyDown(object sender, KeyEventArgs e)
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
        private void PnlTopbar_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            using (var pen = new Pen(C_SEP, 1))
                e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
        }
        private void PnlFilter_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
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