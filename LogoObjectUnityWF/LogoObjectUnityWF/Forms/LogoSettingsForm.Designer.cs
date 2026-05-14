namespace LogoObjectUnityWF.Forms
{
    partial class LogoSettingsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogoSettingsForm));
            this.pnlTopbar = new System.Windows.Forms.Panel();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.pnlStatusDot = new System.Windows.Forms.Panel();
            this.lblStatusText = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlDiv3 = new System.Windows.Forms.Panel();
            this.txtFirmaDB = new System.Windows.Forms.TextBox();
            this.lblFirmaDB = new System.Windows.Forms.Label();
            this.txtDonemNo = new System.Windows.Forms.TextBox();
            this.lblDonemNo = new System.Windows.Forms.Label();
            this.txtFirmaNo = new System.Windows.Forms.TextBox();
            this.lblFirmaNo = new System.Windows.Forms.Label();
            this.lblSecFirma = new System.Windows.Forms.Label();
            this.pnlDiv2 = new System.Windows.Forms.Panel();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblSecKimlik = new System.Windows.Forms.Label();
            this.pnlDiv1 = new System.Windows.Forms.Panel();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.txtSetupPath = new System.Windows.Forms.TextBox();
            this.lblSetupPath = new System.Windows.Forms.Label();
            this.lblSecSetup = new System.Windows.Forms.Label();
            this.btn_Close = new DevExpress.XtraEditors.SimpleButton();
            this.pnlTopbar.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlFooter.SuspendLayout();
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
            this.pnlTopbar.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.pnlTopbar.Size = new System.Drawing.Size(560, 56);
            this.pnlTopbar.TabIndex = 0;
            this.pnlTopbar.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlTopbar_Paint);
            this.pnlTopbar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Drag_MouseDown);
            this.pnlTopbar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Drag_MouseMove);
            this.pnlTopbar.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Drag_MouseUp);
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.lblSubTitle.Location = new System.Drawing.Point(21, 32);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(233, 13);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "LOGO bağlantı ve firma bilgilerini yapılandır";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(106, 19);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "LOGO Ayarları";
            this.lblTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Drag_MouseDown);
            this.lblTitle.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Drag_MouseMove);
            this.lblTitle.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Drag_MouseUp);
            // 
            // pnlStatus
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.pnlStatus.Controls.Add(this.pnlStatusDot);
            this.pnlStatus.Controls.Add(this.lblStatusText);
            this.pnlStatus.Location = new System.Drawing.Point(24, 24);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(512, 30);
            this.pnlStatus.TabIndex = 0;
            this.pnlStatus.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlStatus_Paint);
            // 
            // pnlStatusDot
            // 
            this.pnlStatusDot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.pnlStatusDot.Location = new System.Drawing.Point(12, 11);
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
            this.lblStatusText.Location = new System.Drawing.Point(28, 8);
            this.lblStatusText.Name = "lblStatusText";
            this.lblStatusText.Size = new System.Drawing.Size(111, 15);
            this.lblStatusText.TabIndex = 1;
            this.lblStatusText.Text = "Ayarlar yükleniyor...";
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(35)))));
            this.pnlBody.Controls.Add(this.pnlFooter);
            this.pnlBody.Controls.Add(this.pnlDiv3);
            this.pnlBody.Controls.Add(this.txtFirmaDB);
            this.pnlBody.Controls.Add(this.lblFirmaDB);
            this.pnlBody.Controls.Add(this.txtDonemNo);
            this.pnlBody.Controls.Add(this.lblDonemNo);
            this.pnlBody.Controls.Add(this.txtFirmaNo);
            this.pnlBody.Controls.Add(this.lblFirmaNo);
            this.pnlBody.Controls.Add(this.lblSecFirma);
            this.pnlBody.Controls.Add(this.pnlDiv2);
            this.pnlBody.Controls.Add(this.txtPassword);
            this.pnlBody.Controls.Add(this.lblPassword);
            this.pnlBody.Controls.Add(this.txtUsername);
            this.pnlBody.Controls.Add(this.lblUsername);
            this.pnlBody.Controls.Add(this.lblSecKimlik);
            this.pnlBody.Controls.Add(this.pnlDiv1);
            this.pnlBody.Controls.Add(this.btnBrowse);
            this.pnlBody.Controls.Add(this.txtSetupPath);
            this.pnlBody.Controls.Add(this.lblSetupPath);
            this.pnlBody.Controls.Add(this.lblSecSetup);
            this.pnlBody.Controls.Add(this.pnlStatus);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 56);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(24);
            this.pnlBody.Size = new System.Drawing.Size(560, 434);
            this.pnlBody.TabIndex = 1;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.Transparent;
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Location = new System.Drawing.Point(24, 338);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(512, 44);
            this.pnlFooter.TabIndex = 20;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(110)))), ((int)(((byte)(247)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(0, 6);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Kaydet";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // pnlDiv3
            // 
            this.pnlDiv3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            this.pnlDiv3.Location = new System.Drawing.Point(24, 326);
            this.pnlDiv3.Name = "pnlDiv3";
            this.pnlDiv3.Size = new System.Drawing.Size(512, 1);
            this.pnlDiv3.TabIndex = 19;
            // 
            // txtFirmaDB
            // 
            this.txtFirmaDB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.txtFirmaDB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFirmaDB.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFirmaDB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(135)))), ((int)(((byte)(150)))));
            this.txtFirmaDB.Location = new System.Drawing.Point(356, 286);
            this.txtFirmaDB.Name = "txtFirmaDB";
            this.txtFirmaDB.ReadOnly = true;
            this.txtFirmaDB.Size = new System.Drawing.Size(180, 23);
            this.txtFirmaDB.TabIndex = 18;
            // 
            // lblFirmaDB
            // 
            this.lblFirmaDB.AutoSize = true;
            this.lblFirmaDB.BackColor = System.Drawing.Color.Transparent;
            this.lblFirmaDB.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblFirmaDB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.lblFirmaDB.Location = new System.Drawing.Point(356, 268);
            this.lblFirmaDB.Name = "lblFirmaDB";
            this.lblFirmaDB.Size = new System.Drawing.Size(135, 13);
            this.lblFirmaDB.TabIndex = 17;
            this.lblFirmaDB.Text = "Firma DB (SQL Veritabanı)";
            // 
            // txtDonemNo
            // 
            this.txtDonemNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.txtDonemNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDonemNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDonemNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(195)))), ((int)(((byte)(210)))));
            this.txtDonemNo.Location = new System.Drawing.Point(190, 286);
            this.txtDonemNo.MaxLength = 2;
            this.txtDonemNo.Name = "txtDonemNo";
            this.txtDonemNo.Size = new System.Drawing.Size(150, 23);
            this.txtDonemNo.TabIndex = 16;
            this.txtDonemNo.Leave += new System.EventHandler(this.txtDonemNo_Leave);
            // 
            // lblDonemNo
            // 
            this.lblDonemNo.AutoSize = true;
            this.lblDonemNo.BackColor = System.Drawing.Color.Transparent;
            this.lblDonemNo.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDonemNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.lblDonemNo.Location = new System.Drawing.Point(190, 268);
            this.lblDonemNo.Name = "lblDonemNo";
            this.lblDonemNo.Size = new System.Drawing.Size(99, 13);
            this.lblDonemNo.TabIndex = 15;
            this.lblDonemNo.Text = "Dönem No (01-99)";
            // 
            // txtFirmaNo
            // 
            this.txtFirmaNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.txtFirmaNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFirmaNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFirmaNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(195)))), ((int)(((byte)(210)))));
            this.txtFirmaNo.Location = new System.Drawing.Point(24, 286);
            this.txtFirmaNo.MaxLength = 3;
            this.txtFirmaNo.Name = "txtFirmaNo";
            this.txtFirmaNo.Size = new System.Drawing.Size(150, 23);
            this.txtFirmaNo.TabIndex = 14;
            this.txtFirmaNo.Leave += new System.EventHandler(this.txtFirmaNo_Leave);
            // 
            // lblFirmaNo
            // 
            this.lblFirmaNo.AutoSize = true;
            this.lblFirmaNo.BackColor = System.Drawing.Color.Transparent;
            this.lblFirmaNo.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblFirmaNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.lblFirmaNo.Location = new System.Drawing.Point(24, 268);
            this.lblFirmaNo.Name = "lblFirmaNo";
            this.lblFirmaNo.Size = new System.Drawing.Size(102, 13);
            this.lblFirmaNo.TabIndex = 13;
            this.lblFirmaNo.Text = "Firma No (001-999)";
            // 
            // lblSecFirma
            // 
            this.lblSecFirma.AutoSize = true;
            this.lblSecFirma.BackColor = System.Drawing.Color.Transparent;
            this.lblSecFirma.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblSecFirma.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(70)))), ((int)(((byte)(85)))));
            this.lblSecFirma.Location = new System.Drawing.Point(24, 248);
            this.lblSecFirma.Name = "lblSecFirma";
            this.lblSecFirma.Size = new System.Drawing.Size(85, 12);
            this.lblSecFirma.TabIndex = 12;
            this.lblSecFirma.Text = "FİRMA / DÖNEM";
            // 
            // pnlDiv2
            // 
            this.pnlDiv2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            this.pnlDiv2.Location = new System.Drawing.Point(24, 234);
            this.pnlDiv2.Name = "pnlDiv2";
            this.pnlDiv2.Size = new System.Drawing.Size(512, 1);
            this.pnlDiv2.TabIndex = 11;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(195)))), ((int)(((byte)(210)))));
            this.txtPassword.Location = new System.Drawing.Point(276, 196);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new System.Drawing.Size(260, 23);
            this.txtPassword.TabIndex = 10;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.lblPassword.Location = new System.Drawing.Point(276, 178);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(30, 13);
            this.lblPassword.TabIndex = 9;
            this.lblPassword.Text = "Şifre";
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(195)))), ((int)(((byte)(210)))));
            this.txtUsername.Location = new System.Drawing.Point(24, 196);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(240, 23);
            this.txtUsername.TabIndex = 8;
            this.txtUsername.Leave += new System.EventHandler(this.txtUsername_Leave);
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.BackColor = System.Drawing.Color.Transparent;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.lblUsername.Location = new System.Drawing.Point(24, 178);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(70, 13);
            this.lblUsername.TabIndex = 7;
            this.lblUsername.Text = "Kullanıcı Adı";
            // 
            // lblSecKimlik
            // 
            this.lblSecKimlik.AutoSize = true;
            this.lblSecKimlik.BackColor = System.Drawing.Color.Transparent;
            this.lblSecKimlik.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblSecKimlik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(70)))), ((int)(((byte)(85)))));
            this.lblSecKimlik.Location = new System.Drawing.Point(24, 158);
            this.lblSecKimlik.Name = "lblSecKimlik";
            this.lblSecKimlik.Size = new System.Drawing.Size(137, 12);
            this.lblSecKimlik.TabIndex = 6;
            this.lblSecKimlik.Text = "LOGO KİMLİK DOĞRULAMA";
            // 
            // pnlDiv1
            // 
            this.pnlDiv1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            this.pnlDiv1.Location = new System.Drawing.Point(24, 144);
            this.pnlDiv1.Name = "pnlDiv1";
            this.pnlDiv1.Size = new System.Drawing.Size(512, 1);
            this.pnlDiv1.TabIndex = 5;
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            this.btnBrowse.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(60)))), ((int)(((byte)(72)))));
            this.btnBrowse.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(53)))), ((int)(((byte)(65)))));
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnBrowse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(155)))), ((int)(((byte)(170)))));
            this.btnBrowse.Location = new System.Drawing.Point(432, 106);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(104, 23);
            this.btnBrowse.TabIndex = 4;
            this.btnBrowse.Text = "Gözat...";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // txtSetupPath
            // 
            this.txtSetupPath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.txtSetupPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSetupPath.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSetupPath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(195)))), ((int)(((byte)(210)))));
            this.txtSetupPath.Location = new System.Drawing.Point(24, 106);
            this.txtSetupPath.Name = "txtSetupPath";
            this.txtSetupPath.ReadOnly = true;
            this.txtSetupPath.Size = new System.Drawing.Size(400, 23);
            this.txtSetupPath.TabIndex = 3;
            // 
            // lblSetupPath
            // 
            this.lblSetupPath.AutoSize = true;
            this.lblSetupPath.BackColor = System.Drawing.Color.Transparent;
            this.lblSetupPath.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSetupPath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.lblSetupPath.Location = new System.Drawing.Point(24, 88);
            this.lblSetupPath.Name = "lblSetupPath";
            this.lblSetupPath.Size = new System.Drawing.Size(112, 13);
            this.lblSetupPath.TabIndex = 2;
            this.lblSetupPath.Text = "LOGO Setup Klasörü";
            // 
            // lblSecSetup
            // 
            this.lblSecSetup.AutoSize = true;
            this.lblSecSetup.BackColor = System.Drawing.Color.Transparent;
            this.lblSecSetup.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblSecSetup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(70)))), ((int)(((byte)(85)))));
            this.lblSecSetup.Location = new System.Drawing.Point(24, 68);
            this.lblSecSetup.Name = "lblSecSetup";
            this.lblSecSetup.Size = new System.Drawing.Size(83, 12);
            this.lblSecSetup.TabIndex = 1;
            this.lblSecSetup.Text = "KURULUM YOLU";
            // 
            // btn_Close
            // 
            this.btn_Close.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Close.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.btn_Close.Location = new System.Drawing.Point(507, 8);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this.btn_Close.Size = new System.Drawing.Size(41, 37);
            this.btn_Close.TabIndex = 2;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // LogoSettingsForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(560, 490);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlTopbar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximumSize = new System.Drawing.Size(560, 490);
            this.MinimumSize = new System.Drawing.Size(560, 490);
            this.Name = "LogoSettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "LOGO Ayarları";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LogoSettingsForm_KeyDown);
            this.pnlTopbar.ResumeLayout(false);
            this.pnlTopbar.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopbar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Panel pnlStatusDot;
        private System.Windows.Forms.Label lblStatusText;
        private System.Windows.Forms.Label lblSecSetup;
        private System.Windows.Forms.Label lblSetupPath;
        private System.Windows.Forms.TextBox txtSetupPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Panel pnlDiv1;
        private System.Windows.Forms.Label lblSecKimlik;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Panel pnlDiv2;
        private System.Windows.Forms.Label lblSecFirma;
        private System.Windows.Forms.Label lblFirmaNo;
        private System.Windows.Forms.TextBox txtFirmaNo;
        private System.Windows.Forms.Label lblDonemNo;
        private System.Windows.Forms.TextBox txtDonemNo;
        private System.Windows.Forms.Label lblFirmaDB;
        private System.Windows.Forms.TextBox txtFirmaDB;
        private System.Windows.Forms.Panel pnlDiv3;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnSave;
        private DevExpress.XtraEditors.SimpleButton btn_Close;
    }
}