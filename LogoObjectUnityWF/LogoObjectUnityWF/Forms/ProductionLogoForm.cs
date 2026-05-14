using DevExpress.XtraEditors;
using LogoObjectUnityWF.Classes;
using LogoObjectUnityWF.Models;
using OfficeOpenXml;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace LogoObjectUnityWF.Forms
{
    public partial class ProductionLogoForm : Form
    {
        // ── Renkler ──────────────────────────────────────────────────────────────
        private static readonly Color C_SEP = Color.FromArgb(38, 42, 52);
        private static readonly Color C_SUCCESS = Color.FromArgb(34, 197, 94);
        private static readonly Color C_DANGER = Color.FromArgb(248, 113, 113);
        private static readonly Color C_WARN = Color.FromArgb(251, 191, 36);
        private static readonly Color C_NEUTRAL = Color.FromArgb(80, 85, 100);
        private static readonly Color C_CARD = Color.FromArgb(22, 25, 31);
        // ── State ────────────────────────────────────────────────────────────────
        private DataTable _excelData;
        private bool _dragging;
        private Point _dragStart;
        // ── LOGO COM ─────────────────────────────────────────────────────────────
        private static readonly Guid UNITY_GUID =
            new Guid("72DB412A-6BF5-4920-A002-2AAC679951DF");
        public ProductionLogoForm()
        {
            InitializeComponent();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            this.Load += ProductionLogoForm_Load;
        }
        // ════════════════════════════════════════════════════════════════════════
        //  LOAD
        // ════════════════════════════════════════════════════════════════════════
        private void ProductionLogoForm_Load(object sender, EventArgs e)
        {
            // SQL ve LOGO ayarları kontrolü
            SqlSettingsModel sql = SqlCRUD.LoadSqlSettings();
            if (!sql.IsConfigured)
            {
                XtraMessageBox.Show(
                    "SQL Server ayarları yapılmamış.\nLütfen önce SQL ayarlarını tamamlayın.",
                    "Ayar Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            LogoSettingsModel logo = SqlCRUD.LoadLogoSettings();
            if (!logo.IsConfigured)
            {
                XtraMessageBox.Show(
                    "LOGO ayarları yapılmamış.\nLütfen önce LOGO ayarlarını tamamlayın.",
                    "Ayar Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            StyleGrid();
            SetStatus("Hazır — Excel dosyası yükleyin", true);
        }
        // ════════════════════════════════════════════════════════════════════════
        //  GRID STİL
        // ════════════════════════════════════════════════════════════════════════
        private void StyleGrid()
        {
            var g = gridData;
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
        // ════════════════════════════════════════════════════════════════════════
        //  ŞABLON İNDİR
        // ════════════════════════════════════════════════════════════════════════
        private void btnDownloadTemplate_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "Şablonu Kaydet";
                dlg.Filter = "Excel Dosyası (*.xlsx)|*.xlsx";
                dlg.FileName = "UretimFisi_Sablon.xlsx";
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    using (ExcelPackage pkg = new ExcelPackage())
                    {
                        ExcelWorksheet ws = pkg.Workbook.Worksheets.Add("Üretim Fişi");
                        // Başlıklar — Excel'deki kolon sırası sabit
                        string[] headers = { "Katalog No", "UBB", "Ürün Adı", "lot", "ADET", "ÜT", "SKT" };
                        for (int i = 0; i < headers.Length; i++)
                        {
                            ws.Cells[1, i + 1].Value = headers[i];
                            ws.Cells[1, i + 1].Style.Font.Bold = true;
                        }
                        // Örnek satır
                        ws.Cells[2, 1].Value = "350-1-014";
                        ws.Cells[2, 2].Value = "8682764805071";
                        ws.Cells[2, 3].Value = "Örnek Ürün Adı";
                        ws.Cells[2, 4].Value = "26010010";
                        ws.Cells[2, 5].Value = 50;
                        ws.Cells[2, 6].Value = "2026-01-09";
                        ws.Cells[2, 7].Value = "2030-12-14";
                        ws.Cells.AutoFitColumns();
                        pkg.SaveAs(new FileInfo(dlg.FileName));
                    }   
                    DialogResult openConfirm = XtraMessageBox.Show(
                        "Şablon indirildi. Şimdi açmak ister misiniz?",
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
                    XtraMessageBox.Show($"Şablon oluşturulamadı:\n{ex.Message}", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  EXCEL YÜKLE
        // ════════════════════════════════════════════════════════════════════════
        private void btnLoadExcel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Excel Dosyasını Seçin";
                dlg.Filter = "Excel Dosyası (*.xlsx;*.xls)|*.xlsx;*.xls";
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    _excelData = ReadExcel(dlg.FileName);

                    if (_excelData == null || _excelData.Rows.Count == 0)
                    {
                        SetStatus("Excel dosyası boş veya geçersiz format.", false);
                        return;
                    }
                    // ── Katalog No boş satır kontrolü ────────────────────────────────────────
                    foreach (DataRow row in _excelData.Rows)
                    {
                        if (string.IsNullOrWhiteSpace(row["Katalog No"].ToString()))
                        {
                            SetStatus("Boş malzeme kodu bulundu — Excel yüklenmedi.", false);
                            XtraMessageBox.Show(
                                "Excel dosyasında boş 'Katalog No' satırı var.\nLütfen tüm satırların malzeme kodunu doldurun.",
                                "Boş Malzeme Kodu",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                            _excelData = null;
                            return;
                        }
                    }
                    // ── Malzeme kodu LOGO kontrolü ────────────────────────────────
                    SetStatus("Malzeme kodları LOGO'da kontrol ediliyor...", null);
                    try
                    {
                        SqlSettingsModel sqlSettings = SqlCRUD.LoadSqlSettings();
                        LogoSettingsModel logoSettings = SqlCRUD.LoadLogoSettings();
                        if (sqlSettings.IsConfigured && logoSettings.IsConfigured)
                        {
                            string connStr = sqlSettings.ToConnectionString();
                            string prefix = logoSettings.FirmaNo.PadLeft(3, '0');
                            string firmaDB = logoSettings.FirmaDB;
                            StringBuilder hatalilar = new StringBuilder();
                            foreach (DataRow row in _excelData.Rows)
                            {
                                string kod = row["Katalog No"].ToString().Trim();
                                if (string.IsNullOrWhiteSpace(kod)) continue;
                                using (SqlConnection conn = new SqlConnection(connStr))
                                {
                                    conn.Open();
                                    using (SqlCommand cmd = new SqlCommand(
                                        $"SELECT COUNT(*) FROM {firmaDB}..LG_{prefix}_ITEMS " +
                                        $"WHERE CODE = @code AND ACTIVE = 0", conn))
                                    {
                                        cmd.Parameters.AddWithValue("@code", kod);
                                        int cnt = (int)cmd.ExecuteScalar();
                                        if (cnt == 0)
                                            hatalilar.AppendLine($"• {kod}");
                                    }
                                }
                            }

                            if (hatalilar.Length > 0)
                            {
                                SetStatus("Geçersiz malzeme kodları bulundu — Excel yüklenmedi.", false);
                                XtraMessageBox.Show(
                                    "Aşağıdaki malzeme kodları LOGO'da bulunamadı veya aktif değil:\n\n" +
                                    hatalilar.ToString() +
                                    "\nLütfen Excel dosyasını düzeltin ve tekrar yükleyin.",
                                    "Geçersiz Malzeme Kodu",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                                _excelData = null;
                                return;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        SetStatus($"Malzeme kontrol hatası: {ex.Message}", false);
                        XtraMessageBox.Show(
                            $"Malzeme kontrolü sırasında hata oluştu:\n{ex.Message}",
                            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        _excelData = null;
                        return;
                    }
                    // ── Miktar kontrolü ───────────────────────────────────────────────────────
                    StringBuilder miktarHatali = new StringBuilder();
                    foreach (DataRow row in _excelData.Rows)
                    {
                        string adetStr = row["ADET"].ToString().Trim();
                        string kod = row["Katalog No"].ToString().Trim();
                        if (string.IsNullOrWhiteSpace(adetStr))
                        {
                            miktarHatali.AppendLine($"• {kod} — Miktar boş");
                            continue;
                        }
                        decimal adet;
                        if (!decimal.TryParse(adetStr, out adet))
                        {
                            miktarHatali.AppendLine($"• {kod} — Miktar geçersiz: '{adetStr}'");
                            continue;
                        }
                        if (adet <= 0)
                            miktarHatali.AppendLine($"• {kod} — Miktar 0 veya negatif: {adet}");
                    }
                    if (miktarHatali.Length > 0)
                    {
                        SetStatus("Geçersiz miktar değerleri bulundu — Excel yüklenmedi.", false);
                        XtraMessageBox.Show(
                            "Aşağıdaki satırlarda miktar hatası var:\n\n" +
                            miktarHatali.ToString() +
                            "\nLütfen Excel dosyasını düzeltin ve tekrar yükleyin.",
                            "Geçersiz Miktar",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        _excelData = null;
                        return;
                    }
                    // ── Kontrol tamam — grid'e yükle ──────────────────────────────
                    gridData.DataSource = null;
                    gridData.DataSource = _excelData;
                    SetGridCol("Katalog No", 120);
                    SetGridCol("UBB", 130);
                    SetGridCol("Ürün Adı", 250);
                    SetGridCol("lot", 100);
                    SetGridCol("ADET", 70);
                    SetGridCol("ÜT", 100);
                    SetGridCol("SKT", 100);
                    lblRowCount.Text = $"Yüklü satır: {_excelData.Rows.Count}";
                    SetStatus($"{_excelData.Rows.Count} satır yüklendi — fiş tarihini seçip aktarımı başlatın.", true);
                }
                catch (Exception ex)
                {
                    SetStatus($"Excel okuma hatası: {ex.Message}", false);
                    XtraMessageBox.Show(
                        $"Excel dosyası okunamadı:\n{ex.Message}",
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private DataTable ReadExcel(string path)
        {
            var dt = new DataTable();
            using (ExcelPackage pkg = new ExcelPackage(new FileInfo(path)))
            {
                ExcelWorksheet ws = pkg.Workbook.Worksheets[0];
                if (ws.Dimension == null) return dt;
                int rows = ws.Dimension.Rows;
                int cols = ws.Dimension.Columns;
                // Boş başlıkları atla — sadece dolu kolonları al
                var kolonlar = new System.Collections.Generic.List<int>();
                for (int c = 1; c <= cols; c++)
                {
                    string header = ws.Cells[1, c].Text.Trim();
                    if (!string.IsNullOrWhiteSpace(header))
                    {
                        dt.Columns.Add(header);
                        kolonlar.Add(c);
                    }
                }
                for (int r = 2; r <= rows; r++)
                {
                    bool empty = true;
                    foreach (int c in kolonlar)
                        if (!string.IsNullOrWhiteSpace(ws.Cells[r, c].Text)) { empty = false; break; }
                    if (empty) continue;
                    var row = dt.NewRow();
                    for (int i = 0; i < kolonlar.Count; i++)
                        row[i] = ws.Cells[r, kolonlar[i]].Text.Trim();
                    dt.Rows.Add(row);
                }
            }
            return dt;
        }
        private void SetGridCol(string name, int width)
        {
            if (gridData.Columns.Contains(name))
                gridData.Columns[name].Width = width;
        }
        // ════════════════════════════════════════════════════════════════════════
        //  AKTARIM
        // ════════════════════════════════════════════════════════════════════════
        private void btnAktar_Click(object sender, EventArgs e)
        {
            if (_excelData == null || _excelData.Rows.Count == 0)
            {
                XtraMessageBox.Show("Önce Excel dosyası yükleyin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // ── Lisans kontrolü ──────────────────────────────────────────────────────
            SetStatus("Lisans doğrulanıyor...", null);
            LicenseResult licenseResult = LicenseChecker.Check();
            if (!licenseResult.Gecerli)
            {
                SetStatus($"Lisans geçersiz: {licenseResult.Mesaj}", false);
                XtraMessageBox.Show(
                    $"Lisans doğrulaması başarısız:\n{licenseResult.Mesaj}\n\nAktarım iptal edildi.",
                    "Lisans Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string fisTarihi = dtpFisTarihi.Value.ToString("dd.MM.yyyy");
            DialogResult confirm = XtraMessageBox.Show(
                $"{_excelData.Rows.Count} satır, fiş tarihi {fisTarihi} ile LOGO'ya aktarılacak.\nDevam edilsin mi?",
                "Aktarım Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
            btnAktar.Enabled = false;
            btnAktar.Text = "Aktarılıyor...";
            SetStatus("LOGO'ya bağlanılıyor...", null);
            pnlProgress.Visible = true;
            progressBar.Minimum = 0;
            progressBar.Maximum = _excelData.Rows.Count;
            progressBar.Value = 0;
            lblProgress.Text = "LOGO'ya bağlanılıyor...";
            Application.DoEvents();
            dynamic unityApp = null;
            try
            {
                // Ayarları çöz
                SqlSettingsModel sql = SqlCRUD.LoadSqlSettings();
                LogoSettingsModel logo = SqlCRUD.LoadLogoSettings();
                string firmaNo = logo.FirmaNo;
                string donemNo = logo.DonemNo;
                string firmaDB = logo.FirmaDB;
                // LOGO bağlantısı
                unityApp = Activator.CreateInstance(
                    Marshal.GetTypeFromCLSID(UNITY_GUID));
                bool loginOk = unityApp.LoginEx(
                    logo.Username,
                    logo.Password,
                    Convert.ToInt32(firmaNo),
                    "MARE.DLL;L10005;FSLDKFMLSEEEKMFVCMCK");
                if (!loginOk)
                {
                    string errMsg = unityApp.GetLastErrorString();
                    SetStatus($"LOGO bağlantı hatası: {errMsg}", false);
                    SqlCRUD.WriteLog("ERROR", "LOGO bağlantısı kurulamadı.", errMsg);
                    XtraMessageBox.Show($"LOGO'ya bağlanılamadı:\n{errMsg}", "Bağlantı Hatası",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                SetStatus("LOGO bağlantısı kuruldu, fiş oluşturuluyor...", null);
                string connStr = sql.ToConnectionString();
                // Fiş oluştur
                dynamic data = unityApp.NewDataObject(1);
                data.New();
                data.DataFields.FieldByName("GROUP").Value = 3;
                data.DataFields.FieldByName("TYPE").Value = 13;
                data.DataFields.FieldByName("NUMBER").Value = "~";
                data.DataFields.FieldByName("DOC_NUMBER").Value = "";
                data.DataFields.FieldByName("DATE").Value = fisTarihi;
                data.DataFields.FieldByName("TIME").Value = (int)byte.MaxValue;
                data.DataFields.FieldByName("AUXIL_CODE").Value = "";
                data.DataFields.FieldByName("AUTH_CODE").Value = "";
                int successCount = 0;
                foreach (DataRow row in _excelData.Rows)
                {
                    string malzemeKodu = row["Katalog No"].ToString();
                    string lotKodu = row["lot"].ToString();
                    string adet = row["ADET"].ToString();
                    string ut = row["ÜT"].ToString();
                    string skt = row["SKT"].ToString();
                    string utFormatted = FormatDate(ut);
                    string sktFormatted = FormatDate(skt);
                    LotEkle(connStr, firmaDB, firmaNo, donemNo, malzemeKodu, lotKodu);
                    string birim = GetBirimKodu(connStr, firmaDB, firmaNo, malzemeKodu);
                    var lines1 = data.DataFields.FieldByName("TRANSACTIONS").Lines;
                    lines1.AppendLine();
                    int idx = lines1.Count - 1;
                    lines1[idx].FieldByName("ITEM_CODE").Value = malzemeKodu;
                    lines1[idx].FieldByName("LINE_TYPE").Value = 0;
                    lines1[idx].FieldByName("QUANTITY").Value = adet;
                    lines1[idx].FieldByName("DESCRIPTION").Value = "";
                    lines1[idx].FieldByName("UNIT_CODE").Value = birim;
                    lines1[idx].FieldByName("COST_RATE").Value = 1;
                    var lines2 = lines1[idx].FieldByName("SL_DETAILS").Lines;
                    lines2.AppendLine();
                    int idx2 = lines2.Count - 1;
                    lines2[idx2].FieldByName("IOCODE").Value = 1;
                    lines2[idx2].FieldByName("SL_TYPE").Value = 1;
                    lines2[idx2].FieldByName("SL_CODE").Value = lotKodu;
                    lines2[idx2].FieldByName("MU_QUANTITY").Value = adet;
                    lines2[idx2].FieldByName("UNIT_CODE").Value = birim;
                    lines2[idx2].FieldByName("QUANTITY").Value = adet;
                    lines2[idx2].FieldByName("REM_QUANTITY").Value = adet;
                    lines2[idx2].FieldByName("LU_REM_QUANTITY").Value = adet;
                    lines2[idx2].FieldByName("DATE_EXPIRED").Value = sktFormatted;
                    lines2[idx2].FieldByName("LINEEXP").Value = utFormatted;
                    lines2[idx2].FieldByName("TIBBICIHAZURTDATE").Value = utFormatted;
                    successCount++;
                    progressBar.Value = successCount;
                    lblProgress.Text = $"İşleniyor: {successCount} / {_excelData.Rows.Count}  —  {malzemeKodu}";
                    Application.DoEvents();
                }
                // Fiş footer
                data.DataFields.FieldByName("DOC_DATE").Value = fisTarihi;
                data.DataFields.FieldByName("SHIP_DATE").Value = fisTarihi;
                data.DataFields.FieldByName("SHIP_TIME").Value = (int)byte.MaxValue;
                data.DataFields.FieldByName("DOC_TIME").Value = (int)byte.MaxValue;
                data.DataFields.FieldByName("EBOOK_DOCTYPE").Value = 99;
                if (data.Post())
                {
                    string msg = $"[FİŞ_AKTARIM] Fiş başarıyla aktarıldı. {successCount} kalem, fiş tarihi: {fisTarihi}";
                    SetStatus(msg, true);
                    SqlCRUD.WriteLog("INFO", msg);
                    XtraMessageBox.Show(msg, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string detail = "";
                    if (data.ErrorCode != 0)
                        detail = $"DB Hatası ({data.ErrorCode}): {data.ErrorDesc}{data.DBErrorDesc}";
                    else if (data.ValidateErrors.Count > 0)
                    {
                        for (int i = 0; i < data.ValidateErrors.Count; i++)
                            detail += $"({data.ValidateErrors[i].ID}) {data.ValidateErrors[i].Error}\n";
                    }
                    SetStatus($"Aktarım başarısız: {detail}", false);
                    SqlCRUD.WriteLog("ERROR", "[FİŞ_AKTARIM] Üretim fişi aktarım hatası.", detail);
                    XtraMessageBox.Show($"Aktarım başarısız:\n{detail}", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Kritik hata: {ex.Message}", false);
                SqlCRUD.WriteLog("ERROR", "Üretim fişi aktarım kritik hata.", ex.Message);
                XtraMessageBox.Show($"Kritik hata:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Her durumda LOGO bağlantısını kapat
                try { if (unityApp != null) unityApp.Disconnect(); } catch { }
                btnAktar.Enabled = true;
                btnAktar.Text = "▶  Aktarımı Başlat";
                pnlProgress.Visible = false;
                progressBar.Value = 0;
                lblProgress.Text = "";
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  YARDIMCI METODLAR
        // ════════════════════════════════════════════════════════════════════════
        /// <summary>
        /// "2026-01-09" veya "09.01.2026" → "09.01.2026"
        /// </summary>
        private string FormatDate(string raw)
        {
            if (DateTime.TryParse(raw, out DateTime dt))
                return dt.ToString("dd.MM.yyyy");
            return raw;
        }
        private string GetBirimKodu(string connStr, string firmaDB, string firmaNo, string malzemeKodu)
        {
            string firmaPrefix = firmaNo.PadLeft(3, '0');
            string sql = $@"
                SELECT TOP 1 UNTL.CODE 
                FROM {firmaDB}..LG_{firmaPrefix}_ITEMS ITM
                INNER JOIN {firmaDB}..LG_{firmaPrefix}_UNITSETL UNTL 
                    ON ITM.UNITSETREF = UNTL.UNITSETREF AND UNTL.MAINUNIT = 1
                WHERE ITM.CODE = @code";
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@code", malzemeKodu);
                        object result = cmd.ExecuteScalar();
                        return result?.ToString() ?? "Adet";
                    }
                }
            }
            catch { return "Adet"; }
        }
        private void LotEkle(string connStr, string firmaDB, string firmaNo,
                              string donemNo, string malzemeKodu, string lotKodu)
        {
            string firmaPrefix = firmaNo.PadLeft(3, '0');
            string donemPrefix = donemNo.PadLeft(2, '0');
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    // Malzeme ref al
                    string itemRef = null;
                    using (SqlCommand cmd = new SqlCommand(
                        $"SELECT TOP 1 LOGICALREF FROM {firmaDB}..LG_{firmaPrefix}_ITEMS WHERE CODE=@code",
                        conn))
                    {
                        cmd.Parameters.AddWithValue("@code", malzemeKodu);
                        var res = cmd.ExecuteScalar();
                        if (res == null) return;
                        itemRef = res.ToString();
                    }
                    // Lot var mı?
                    using (SqlCommand cmd = new SqlCommand(
                        $"SELECT COUNT(*) FROM {firmaDB}..LG_{firmaPrefix}_{donemPrefix}_SERILOTN " +
                        $"WHERE SLTYPE=1 AND CODE=@lot AND ITEMREF=@ref",
                        conn))
                    {
                        cmd.Parameters.AddWithValue("@lot", lotKodu);
                        cmd.Parameters.AddWithValue("@ref", itemRef);
                        int count = (int)cmd.ExecuteScalar();
                        if (count > 0) return;
                    }
                    // Lot ekle
                    string insertSql = $@"
                        INSERT INTO {firmaDB}..LG_{firmaPrefix}_{donemPrefix}_SERILOTN 
                        (ITEMREF, SLTYPE, CODE, NAME, STATE, SITEID, RECSTATUS, ORGLOGICREF,
                         WFSTATUS, ORGLOGOID,
                         CAPIBLOCK_CREATEDBY, CAPIBLOCK_CREADEDDATE, CAPIBLOCK_CREATEDHOUR,
                         CAPIBLOCK_CREATEDMIN, CAPIBLOCK_CREATEDSEC,
                         CAPIBLOCK_MODIFIEDBY, CAPIBLOCK_MODIFIEDDATE, CAPIBLOCK_MODIFIEDHOUR,
                         CAPIBLOCK_MODIFIEDMIN, CAPIBLOCK_MODIFIEDSEC,
                         VARIANTREF, GROUPLOTNO)
                        VALUES (@itemRef, 1, @lot, '', 0, 1, 1, 0, 0, '',
                                1, @now, 1, 1, 1, 0, NULL, 0, 0, 0, 0, 0)";
                    using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@itemRef", itemRef);
                        cmd.Parameters.AddWithValue("@lot", lotKodu);
                        cmd.Parameters.AddWithValue("@now", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmd.ExecuteNonQuery();
                    }
                    SqlCRUD.WriteLog("INFO", $"Lot eklendi: {malzemeKodu} - {lotKodu}");
                }
            }
            catch (Exception ex)
            {
                SqlCRUD.WriteLog("ERROR", $"Lot ekleme hatası: {malzemeKodu} - {lotKodu}", ex.Message);
            }
        }
        // ════════════════════════════════════════════════════════════════════════
        //  STATUS
        // ════════════════════════════════════════════════════════════════════════
        private void SetStatus(string message, bool? success)
        {
            lblStatusText.Text = message;
            Color fg, bg, dot;
            if (success == true)
            {
                fg = C_SUCCESS;
                bg = Color.FromArgb(20, 34, 197, 94);
                dot = C_SUCCESS;
            }
            else if (success == false)
            {
                fg = C_DANGER;
                bg = Color.FromArgb(20, 248, 113, 113);
                dot = C_DANGER;
            }
            else
            {
                fg = C_WARN;
                bg = Color.FromArgb(20, 251, 191, 36);
                dot = C_WARN;
            }
            lblStatusText.ForeColor = fg;
            pnlStatus.BackColor = bg;
            pnlStatusDot.Tag = dot;
            pnlStatusDot.Invalidate();
            pnlStatus.Invalidate();
        }
        // ════════════════════════════════════════════════════════════════════════
        //  ESC
        // ════════════════════════════════════════════════════════════════════════
        private void ProductionLogoForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && btnAktar.Enabled)
                this.Close();
        }
        private void ProductionLogoForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!btnAktar.Enabled)
            {
                e.Cancel = true;
                XtraMessageBox.Show(
                    "Aktarım devam ediyor.\nLütfen işlem tamamlanana kadar bekleyin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
        private void PnlTopbar_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            using (var pen = new Pen(C_SEP, 1))
                e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
        }
        private void PnlStatus_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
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
        private void PnlStatusDot_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            p.BackColor = Color.Transparent;
            Color dotColor = pnlStatusDot.Tag is Color c ? c : C_SUCCESS;
            using (SolidBrush br = new SolidBrush(dotColor))
                e.Graphics.FillEllipse(br, 0, 0, p.Width - 1, p.Height - 1);
        }
        private void PnlGrid_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            using (Pen pen = new Pen(C_SEP, 1))
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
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
            if (!btnAktar.Enabled)
            {
                XtraMessageBox.Show(
                    "Aktarım devam ediyor.\nLütfen işlem tamamlanana kadar bekleyin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            this.Close();
        }
    }
}