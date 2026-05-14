namespace LogoObjectUnityWF.Forms
{
    partial class ProductionLogoForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductionLogoForm));
            this.pnlTopbar = new System.Windows.Forms.Panel();
            this.btn_Close = new DevExpress.XtraEditors.SimpleButton();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.gridData = new System.Windows.Forms.DataGridView();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.pnlStatusDot = new System.Windows.Forms.Panel();
            this.lblStatusText = new System.Windows.Forms.Label();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnLoadExcel = new System.Windows.Forms.Button();
            this.btnDownloadTemplate = new System.Windows.Forms.Button();
            this.pnlToolbarDiv = new System.Windows.Forms.Panel();
            this.lblFisTarihi = new System.Windows.Forms.Label();
            this.dtpFisTarihi = new System.Windows.Forms.DateTimePicker();
            this.pnlToolbarDiv2 = new System.Windows.Forms.Panel();
            this.btnAktar = new System.Windows.Forms.Button();
            this.lblRowCount = new System.Windows.Forms.Label();
            this.pnlProgress = new System.Windows.Forms.Panel();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblProgress = new System.Windows.Forms.Label();

            this.pnlProgress.SuspendLayout();
            this.pnlTopbar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).BeginInit();
            this.pnlStatus.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopbar
            // 
            this.pnlTopbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(21)))), ((int)(((byte)(26)))));
            this.pnlTopbar.Controls.Add(this.btn_Close);
            this.pnlTopbar.Controls.Add(this.lblSubTitle);
            this.pnlTopbar.Controls.Add(this.lblTitle);
            this.pnlTopbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopbar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopbar.Name = "pnlTopbar";
            this.pnlTopbar.Size = new System.Drawing.Size(1100, 56);
            this.pnlTopbar.TabIndex = 0;
            this.pnlTopbar.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlTopbar_Paint);
            this.pnlTopbar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Drag_MouseDown);
            this.pnlTopbar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Drag_MouseMove);
            this.pnlTopbar.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Drag_MouseUp);
            // 
            // btn_Close
            // 
            this.btn_Close.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Close.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btn_Close.ImageOptions.Image")));
            this.btn_Close.Location = new System.Drawing.Point(1045, 3);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this.btn_Close.Size = new System.Drawing.Size(38, 44);
            this.btn_Close.TabIndex = 2;
            this.btn_Close.Text = "simpleButton1";
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.lblSubTitle.Location = new System.Drawing.Point(21, 32);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(229, 13);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "Excel dosyasını yükleyin ve LOGO\'ya aktarın";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(138, 19);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Üretim Fişi Aktarım";
            this.lblTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Drag_MouseDown);
            this.lblTitle.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Drag_MouseMove);
            this.lblTitle.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Drag_MouseUp);

            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(35)))));
            this.pnlMain.Controls.Add(this.pnlGrid);
            this.pnlMain.Controls.Add(this.pnlProgress);  // ← ekle
            this.pnlMain.Controls.Add(this.pnlStatus);
            this.pnlMain.Controls.Add(this.pnlToolbar);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 56);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(16);
            this.pnlMain.Size = new System.Drawing.Size(1100, 604);
            this.pnlMain.TabIndex = 1;
            // 
            // pnlGrid
            // 
            this.pnlGrid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            this.pnlGrid.Controls.Add(this.gridData);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(16, 96);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(1);
            this.pnlGrid.Size = new System.Drawing.Size(1068, 492);
            this.pnlGrid.TabIndex = 2;
            this.pnlGrid.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlGrid_Paint);
            // 
            // gridData
            // 
            this.gridData.AllowUserToAddRows = false;
            this.gridData.AllowUserToDeleteRows = false;
            this.gridData.AllowUserToResizeRows = false;
            this.gridData.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            this.gridData.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridData.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridData.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridData.ColumnHeadersHeight = 36;
            this.gridData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridData.EnableHeadersVisualStyles = false;
            this.gridData.Location = new System.Drawing.Point(1, 1);
            this.gridData.MultiSelect = false;
            this.gridData.Name = "gridData";
            this.gridData.ReadOnly = true;
            this.gridData.RowHeadersVisible = false;
            this.gridData.RowTemplate.Height = 30;
            this.gridData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridData.Size = new System.Drawing.Size(1066, 490);
            this.gridData.TabIndex = 0;
            // 
            // pnlStatus
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.pnlStatus.Controls.Add(this.pnlStatusDot);
            this.pnlStatus.Controls.Add(this.lblStatusText);
            this.pnlStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStatus.Location = new System.Drawing.Point(16, 64);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(1068, 32);
            this.pnlStatus.TabIndex = 1;
            this.pnlStatus.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlStatus_Paint);


            // ── pnlProgress ──────────────────────────────────────────────────────────

            this.pnlProgress.BackColor = System.Drawing.Color.FromArgb(22, 25, 31);
            this.pnlProgress.Controls.Add(this.progressBar);
            this.pnlProgress.Controls.Add(this.lblProgress);
            this.pnlProgress.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlProgress.Height = 36;
            this.pnlProgress.Name = "pnlProgress";
            this.pnlProgress.Visible = false;
            this.pnlProgress.TabIndex = 3;
            this.pnlProgress.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);

            this.progressBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progressBar.Name = "progressBar";
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar.TabIndex = 0;
            this.progressBar.ForeColor = System.Drawing.Color.FromArgb(79, 110, 247);

            this.lblProgress.AutoSize = false;
            this.lblProgress.BackColor = System.Drawing.Color.Transparent;
            this.lblProgress.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblProgress.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblProgress.ForeColor = System.Drawing.Color.FromArgb(100, 105, 120);
            this.lblProgress.Height = 14;
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.TabIndex = 1;
            this.lblProgress.Text = "";
            this.lblProgress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // pnlStatusDot
            // 
            this.pnlStatusDot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.pnlStatusDot.Location = new System.Drawing.Point(12, 12);
            this.pnlStatusDot.Name = "pnlStatusDot";
            this.pnlStatusDot.Size = new System.Drawing.Size(8, 8);
            this.pnlStatusDot.TabIndex = 0;
            this.pnlStatusDot.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlStatusDot_Paint);
            // 
            // lblStatusText
            // 
            this.lblStatusText.AutoSize = true;
            this.lblStatusText.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStatusText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.lblStatusText.Location = new System.Drawing.Point(28, 9);
            this.lblStatusText.Name = "lblStatusText";
            this.lblStatusText.Size = new System.Drawing.Size(168, 15);
            this.lblStatusText.TabIndex = 1;
            this.lblStatusText.Text = "Hazır — Excel dosyası yükleyin";
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.Transparent;
            this.pnlToolbar.Controls.Add(this.btnLoadExcel);
            this.pnlToolbar.Controls.Add(this.btnDownloadTemplate);
            this.pnlToolbar.Controls.Add(this.pnlToolbarDiv);
            this.pnlToolbar.Controls.Add(this.lblFisTarihi);
            this.pnlToolbar.Controls.Add(this.dtpFisTarihi);
            this.pnlToolbar.Controls.Add(this.pnlToolbarDiv2);
            this.pnlToolbar.Controls.Add(this.btnAktar);
            this.pnlToolbar.Controls.Add(this.lblRowCount);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(16, 16);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1068, 48);
            this.pnlToolbar.TabIndex = 0;
            // 
            // btnLoadExcel
            // 
            this.btnLoadExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            this.btnLoadExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadExcel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(60)))), ((int)(((byte)(72)))));
            this.btnLoadExcel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(53)))), ((int)(((byte)(65)))));
            this.btnLoadExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLoadExcel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(155)))), ((int)(((byte)(170)))));
            this.btnLoadExcel.Location = new System.Drawing.Point(0, 9);
            this.btnLoadExcel.Name = "btnLoadExcel";
            this.btnLoadExcel.Size = new System.Drawing.Size(140, 32);
            this.btnLoadExcel.TabIndex = 0;
            this.btnLoadExcel.Text = "📂  Excel Yükle";
            this.btnLoadExcel.UseVisualStyleBackColor = false;
            this.btnLoadExcel.Click += new System.EventHandler(this.btnLoadExcel_Click);
            // 
            // btnDownloadTemplate
            // 
            this.btnDownloadTemplate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            this.btnDownloadTemplate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDownloadTemplate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(60)))), ((int)(((byte)(72)))));
            this.btnDownloadTemplate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(53)))), ((int)(((byte)(65)))));
            this.btnDownloadTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDownloadTemplate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDownloadTemplate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(135)))), ((int)(((byte)(150)))));
            this.btnDownloadTemplate.Location = new System.Drawing.Point(148, 9);
            this.btnDownloadTemplate.Name = "btnDownloadTemplate";
            this.btnDownloadTemplate.Size = new System.Drawing.Size(140, 32);
            this.btnDownloadTemplate.TabIndex = 1;
            this.btnDownloadTemplate.Text = "⬇  Şablon İndir";
            this.btnDownloadTemplate.UseVisualStyleBackColor = false;
            this.btnDownloadTemplate.Click += new System.EventHandler(this.btnDownloadTemplate_Click);
            // 
            // pnlToolbarDiv
            // 
            this.pnlToolbarDiv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            this.pnlToolbarDiv.Location = new System.Drawing.Point(298, 12);
            this.pnlToolbarDiv.Name = "pnlToolbarDiv";
            this.pnlToolbarDiv.Size = new System.Drawing.Size(1, 24);
            this.pnlToolbarDiv.TabIndex = 2;
            // 
            // lblFisTarihi
            // 
            this.lblFisTarihi.AutoSize = true;
            this.lblFisTarihi.BackColor = System.Drawing.Color.Transparent;
            this.lblFisTarihi.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFisTarihi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.lblFisTarihi.Location = new System.Drawing.Point(310, 16);
            this.lblFisTarihi.Name = "lblFisTarihi";
            this.lblFisTarihi.Size = new System.Drawing.Size(55, 15);
            this.lblFisTarihi.TabIndex = 3;
            this.lblFisTarihi.Text = "Fiş Tarihi:";
            // 
            // dtpFisTarihi
            // 
            this.dtpFisTarihi.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(195)))), ((int)(((byte)(210)))));
            this.dtpFisTarihi.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.dtpFisTarihi.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(21)))), ((int)(((byte)(26)))));
            this.dtpFisTarihi.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpFisTarihi.CustomFormat = "dd.MM.yyyy";
            this.dtpFisTarihi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFisTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFisTarihi.Location = new System.Drawing.Point(380, 11);
            this.dtpFisTarihi.Name = "dtpFisTarihi";
            this.dtpFisTarihi.Size = new System.Drawing.Size(130, 23);
            this.dtpFisTarihi.TabIndex = 4;
            this.dtpFisTarihi.Value = new System.DateTime(2026, 5, 13, 0, 0, 0, 0);
            // 
            // pnlToolbarDiv2
            // 
            this.pnlToolbarDiv2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            this.pnlToolbarDiv2.Location = new System.Drawing.Point(520, 12);
            this.pnlToolbarDiv2.Name = "pnlToolbarDiv2";
            this.pnlToolbarDiv2.Size = new System.Drawing.Size(1, 24);
            this.pnlToolbarDiv2.TabIndex = 5;
            // 
            // btnAktar
            // 
            this.btnAktar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(110)))), ((int)(((byte)(247)))));
            this.btnAktar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAktar.FlatAppearance.BorderSize = 0;
            this.btnAktar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.btnAktar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAktar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAktar.ForeColor = System.Drawing.Color.White;
            this.btnAktar.Location = new System.Drawing.Point(532, 9);
            this.btnAktar.Name = "btnAktar";
            this.btnAktar.Size = new System.Drawing.Size(150, 32);
            this.btnAktar.TabIndex = 6;
            this.btnAktar.Text = "▶  Aktarımı Başlat";
            this.btnAktar.UseVisualStyleBackColor = false;
            this.btnAktar.Click += new System.EventHandler(this.btnAktar_Click);
            // 
            // lblRowCount
            // 
            this.lblRowCount.AutoSize = true;
            this.lblRowCount.BackColor = System.Drawing.Color.Transparent;
            this.lblRowCount.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRowCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(70)))), ((int)(((byte)(85)))));
            this.lblRowCount.Location = new System.Drawing.Point(694, 16);
            this.lblRowCount.Name = "lblRowCount";
            this.lblRowCount.Size = new System.Drawing.Size(74, 15);
            this.lblRowCount.TabIndex = 7;
            this.lblRowCount.Text = "Yüklü satır: 0";
            // 
            // ProductionLogoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(1100, 660);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTopbar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "ProductionLogoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Üretim Fişi Aktarım";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ProductionLogoForm_KeyDown);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ProductionLogoForm_FormClosing);

            this.pnlTopbar.ResumeLayout(false);
            this.pnlTopbar.PerformLayout();
            this.pnlProgress.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).EndInit();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlProgress;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblProgress; 
        private System.Windows.Forms.Panel pnlTopbar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Button btnLoadExcel;
        private System.Windows.Forms.Button btnDownloadTemplate;
        private System.Windows.Forms.Panel pnlToolbarDiv;
        private System.Windows.Forms.Label lblFisTarihi;
        private System.Windows.Forms.DateTimePicker dtpFisTarihi;
        private System.Windows.Forms.Panel pnlToolbarDiv2;
        private System.Windows.Forms.Button btnAktar;
        private System.Windows.Forms.Label lblRowCount;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Panel pnlStatusDot;
        private System.Windows.Forms.Label lblStatusText;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView gridData;
        private DevExpress.XtraEditors.SimpleButton btn_Close;
    }
}
