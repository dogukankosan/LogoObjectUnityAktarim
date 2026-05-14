namespace LogoObjectUnityWF.Forms
{
    partial class HomeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomeForm));
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlNavSection = new System.Windows.Forms.Panel();
            this.btn_Log = new System.Windows.Forms.Button();
            this.btnUretimFisleri = new System.Windows.Forms.Button();
            this.btnAnaSayfa = new System.Windows.Forms.Button();
            this.lblNavGenel = new System.Windows.Forms.Label();
            this.btnKullanicilar = new System.Windows.Forms.Button();
            this.lblNavKullanici = new System.Windows.Forms.Label();
            this.btnLogoAyarlari = new System.Windows.Forms.Button();
            this.btnSqlAyarlari = new System.Windows.Forms.Button();
            this.lblNavAyarlar = new System.Windows.Forms.Label();
            this.pnlLogoArea = new System.Windows.Forms.Panel();
            this.pnlLogoIcon = new System.Windows.Forms.Panel();
            this.lblAppName = new System.Windows.Forms.Label();
            this.lblAppVersion = new System.Windows.Forms.Label();
            this.pnlSidebarFooter = new System.Windows.Forms.Panel();
            this.pnlUserAvatar = new System.Windows.Forms.Panel();
            this.lblAvatarInitials = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlStatCards = new System.Windows.Forms.Panel();
            this.pnlCardHata = new System.Windows.Forms.Panel();
            this.lblHataLabel = new System.Windows.Forms.Label();
            this.lblHataVal = new System.Windows.Forms.Label();
            this.lblHataSub = new System.Windows.Forms.Label();
            this.pnlCardAy = new System.Windows.Forms.Panel();
            this.lblAyLabel = new System.Windows.Forms.Label();
            this.lblAyVal = new System.Windows.Forms.Label();
            this.lblAySub = new System.Windows.Forms.Label();
            this.pnlCardHafta = new System.Windows.Forms.Panel();
            this.lblHaftaLabel = new System.Windows.Forms.Label();
            this.lblHaftaVal = new System.Windows.Forms.Label();
            this.lblHaftaSub = new System.Windows.Forms.Label();
            this.pnlCardToplam = new System.Windows.Forms.Panel();
            this.lblToplamLabel = new System.Windows.Forms.Label();
            this.lblToplamVal = new System.Windows.Forms.Label();
            this.lblToplamSub = new System.Windows.Forms.Label();
            this.pnlTopbar = new System.Windows.Forms.Panel();
            this.btn_Exit = new System.Windows.Forms.Button();
            this.btn_Hide = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblStatusText = new System.Windows.Forms.Label();
            this.pnlStatusDot = new System.Windows.Forms.Panel();
            this.lblTopbarSub = new System.Windows.Forms.Label();
            this.lblTopbarTitle = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlNavSection.SuspendLayout();
            this.pnlLogoArea.SuspendLayout();
            this.pnlSidebarFooter.SuspendLayout();
            this.pnlUserAvatar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlStatCards.SuspendLayout();
            this.pnlCardHata.SuspendLayout();
            this.pnlCardAy.SuspendLayout();
            this.pnlCardHafta.SuspendLayout();
            this.pnlCardToplam.SuspendLayout();
            this.pnlTopbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(21)))), ((int)(((byte)(26)))));
            this.pnlSidebar.Controls.Add(this.pnlNavSection);
            this.pnlSidebar.Controls.Add(this.pnlLogoArea);
            this.pnlSidebar.Controls.Add(this.pnlSidebarFooter);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 620);
            this.pnlSidebar.TabIndex = 1;
            this.pnlSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlSidebar_Paint);
            // 
            // pnlNavSection
            // 
            this.pnlNavSection.AutoScroll = true;
            this.pnlNavSection.BackColor = System.Drawing.Color.Transparent;
            this.pnlNavSection.Controls.Add(this.btn_Log);
            this.pnlNavSection.Controls.Add(this.btnUretimFisleri);
            this.pnlNavSection.Controls.Add(this.btnAnaSayfa);
            this.pnlNavSection.Controls.Add(this.lblNavGenel);
            this.pnlNavSection.Controls.Add(this.btnKullanicilar);
            this.pnlNavSection.Controls.Add(this.lblNavKullanici);
            this.pnlNavSection.Controls.Add(this.btnLogoAyarlari);
            this.pnlNavSection.Controls.Add(this.btnSqlAyarlari);
            this.pnlNavSection.Controls.Add(this.lblNavAyarlar);
            this.pnlNavSection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNavSection.Location = new System.Drawing.Point(0, 68);
            this.pnlNavSection.Name = "pnlNavSection";
            this.pnlNavSection.Padding = new System.Windows.Forms.Padding(8, 8, 8, 0);
            this.pnlNavSection.Size = new System.Drawing.Size(220, 496);
            this.pnlNavSection.TabIndex = 0;
            // 
            // btn_Log
            // 
            this.btn_Log.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_Log.FlatAppearance.BorderSize = 0;
            this.btn_Log.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.btn_Log.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Log.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Log.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(135)))), ((int)(((byte)(150)))));
            this.btn_Log.Location = new System.Drawing.Point(8, 274);
            this.btn_Log.Name = "btn_Log";
            this.btn_Log.Size = new System.Drawing.Size(204, 36);
            this.btn_Log.TabIndex = 8;
            this.btn_Log.Tag = "";
            this.btn_Log.Text = "    Loglar";
            this.btn_Log.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Log.UseVisualStyleBackColor = false;
            this.btn_Log.Click += new System.EventHandler(this.btn_Log_Click);
            // 
            // btnUretimFisleri
            // 
            this.btnUretimFisleri.BackColor = System.Drawing.Color.Transparent;
            this.btnUretimFisleri.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnUretimFisleri.FlatAppearance.BorderSize = 0;
            this.btnUretimFisleri.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.btnUretimFisleri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUretimFisleri.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUretimFisleri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(135)))), ((int)(((byte)(150)))));
            this.btnUretimFisleri.Location = new System.Drawing.Point(8, 238);
            this.btnUretimFisleri.Name = "btnUretimFisleri";
            this.btnUretimFisleri.Size = new System.Drawing.Size(204, 36);
            this.btnUretimFisleri.TabIndex = 2;
            this.btnUretimFisleri.Text = "    Üretim Fişleri";
            this.btnUretimFisleri.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUretimFisleri.UseVisualStyleBackColor = false;
            this.btnUretimFisleri.Click += new System.EventHandler(this.btnUretimFisleri_Click);
            // 
            // btnAnaSayfa
            // 
            this.btnAnaSayfa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(100)))));
            this.btnAnaSayfa.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAnaSayfa.FlatAppearance.BorderSize = 0;
            this.btnAnaSayfa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.btnAnaSayfa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnaSayfa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAnaSayfa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(255)))));
            this.btnAnaSayfa.Location = new System.Drawing.Point(8, 202);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Size = new System.Drawing.Size(204, 36);
            this.btnAnaSayfa.TabIndex = 1;
            this.btnAnaSayfa.Tag = "active";
            this.btnAnaSayfa.Text = "    Ana Sayfa";
            this.btnAnaSayfa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAnaSayfa.UseVisualStyleBackColor = false;
            // 
            // lblNavGenel
            // 
            this.lblNavGenel.BackColor = System.Drawing.Color.Transparent;
            this.lblNavGenel.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNavGenel.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblNavGenel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(70)))), ((int)(((byte)(85)))));
            this.lblNavGenel.Location = new System.Drawing.Point(8, 176);
            this.lblNavGenel.Name = "lblNavGenel";
            this.lblNavGenel.Padding = new System.Windows.Forms.Padding(4, 8, 0, 0);
            this.lblNavGenel.Size = new System.Drawing.Size(204, 26);
            this.lblNavGenel.TabIndex = 0;
            this.lblNavGenel.Text = "GENEL";
            // 
            // btnKullanicilar
            // 
            this.btnKullanicilar.BackColor = System.Drawing.Color.Transparent;
            this.btnKullanicilar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnKullanicilar.FlatAppearance.BorderSize = 0;
            this.btnKullanicilar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.btnKullanicilar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKullanicilar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnKullanicilar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(135)))), ((int)(((byte)(150)))));
            this.btnKullanicilar.Location = new System.Drawing.Point(8, 140);
            this.btnKullanicilar.Name = "btnKullanicilar";
            this.btnKullanicilar.Size = new System.Drawing.Size(204, 36);
            this.btnKullanicilar.TabIndex = 4;
            this.btnKullanicilar.Text = "    Kullanıcılar";
            this.btnKullanicilar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKullanicilar.UseVisualStyleBackColor = false;
            this.btnKullanicilar.Click += new System.EventHandler(this.btnKullanicilar_Click);
            // 
            // lblNavKullanici
            // 
            this.lblNavKullanici.BackColor = System.Drawing.Color.Transparent;
            this.lblNavKullanici.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNavKullanici.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblNavKullanici.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(70)))), ((int)(((byte)(85)))));
            this.lblNavKullanici.Location = new System.Drawing.Point(8, 110);
            this.lblNavKullanici.Name = "lblNavKullanici";
            this.lblNavKullanici.Padding = new System.Windows.Forms.Padding(4, 10, 0, 0);
            this.lblNavKullanici.Size = new System.Drawing.Size(204, 30);
            this.lblNavKullanici.TabIndex = 3;
            this.lblNavKullanici.Text = "KULLANICI";
            // 
            // btnLogoAyarlari
            // 
            this.btnLogoAyarlari.BackColor = System.Drawing.Color.Transparent;
            this.btnLogoAyarlari.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLogoAyarlari.FlatAppearance.BorderSize = 0;
            this.btnLogoAyarlari.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.btnLogoAyarlari.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogoAyarlari.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLogoAyarlari.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(135)))), ((int)(((byte)(150)))));
            this.btnLogoAyarlari.Location = new System.Drawing.Point(8, 74);
            this.btnLogoAyarlari.Name = "btnLogoAyarlari";
            this.btnLogoAyarlari.Size = new System.Drawing.Size(204, 36);
            this.btnLogoAyarlari.TabIndex = 7;
            this.btnLogoAyarlari.Text = "    LOGO Ayarları";
            this.btnLogoAyarlari.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogoAyarlari.UseVisualStyleBackColor = false;
            this.btnLogoAyarlari.Click += new System.EventHandler(this.btnLogoAyarlari_Click);
            // 
            // btnSqlAyarlari
            // 
            this.btnSqlAyarlari.BackColor = System.Drawing.Color.Transparent;
            this.btnSqlAyarlari.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSqlAyarlari.FlatAppearance.BorderSize = 0;
            this.btnSqlAyarlari.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.btnSqlAyarlari.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSqlAyarlari.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSqlAyarlari.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(135)))), ((int)(((byte)(150)))));
            this.btnSqlAyarlari.Location = new System.Drawing.Point(8, 38);
            this.btnSqlAyarlari.Name = "btnSqlAyarlari";
            this.btnSqlAyarlari.Size = new System.Drawing.Size(204, 36);
            this.btnSqlAyarlari.TabIndex = 6;
            this.btnSqlAyarlari.Text = "    SQL Ayarları";
            this.btnSqlAyarlari.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSqlAyarlari.UseVisualStyleBackColor = false;
            this.btnSqlAyarlari.Click += new System.EventHandler(this.btnSqlAyarlari_Click);
            // 
            // lblNavAyarlar
            // 
            this.lblNavAyarlar.BackColor = System.Drawing.Color.Transparent;
            this.lblNavAyarlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNavAyarlar.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.lblNavAyarlar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(70)))), ((int)(((byte)(85)))));
            this.lblNavAyarlar.Location = new System.Drawing.Point(8, 8);
            this.lblNavAyarlar.Name = "lblNavAyarlar";
            this.lblNavAyarlar.Padding = new System.Windows.Forms.Padding(4, 10, 0, 0);
            this.lblNavAyarlar.Size = new System.Drawing.Size(204, 30);
            this.lblNavAyarlar.TabIndex = 5;
            this.lblNavAyarlar.Text = "AYARLAR";
            // 
            // pnlLogoArea
            // 
            this.pnlLogoArea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(21)))), ((int)(((byte)(26)))));
            this.pnlLogoArea.Controls.Add(this.pnlLogoIcon);
            this.pnlLogoArea.Controls.Add(this.lblAppName);
            this.pnlLogoArea.Controls.Add(this.lblAppVersion);
            this.pnlLogoArea.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogoArea.Location = new System.Drawing.Point(0, 0);
            this.pnlLogoArea.Name = "pnlLogoArea";
            this.pnlLogoArea.Padding = new System.Windows.Forms.Padding(14, 16, 14, 12);
            this.pnlLogoArea.Size = new System.Drawing.Size(220, 68);
            this.pnlLogoArea.TabIndex = 1;
            this.pnlLogoArea.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlLogoArea_Paint);
            this.pnlLogoArea.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseDown);
            this.pnlLogoArea.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseMove);
            this.pnlLogoArea.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseUp);
            // 
            // pnlLogoIcon
            // 
            this.pnlLogoIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(110)))), ((int)(((byte)(247)))));
            this.pnlLogoIcon.Location = new System.Drawing.Point(14, 18);
            this.pnlLogoIcon.Name = "pnlLogoIcon";
            this.pnlLogoIcon.Size = new System.Drawing.Size(32, 32);
            this.pnlLogoIcon.TabIndex = 0;
            this.pnlLogoIcon.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlLogoIcon_Paint);
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.BackColor = System.Drawing.Color.Transparent;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lblAppName.Location = new System.Drawing.Point(54, 18);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(97, 17);
            this.lblAppName.TabIndex = 1;
            this.lblAppName.Text = "LOGO Aktarım";
            this.lblAppName.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseDown);
            this.lblAppName.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseMove);
            this.lblAppName.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseUp);
            // 
            // lblAppVersion
            // 
            this.lblAppVersion.AutoSize = true;
            this.lblAppVersion.BackColor = System.Drawing.Color.Transparent;
            this.lblAppVersion.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblAppVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(95)))), ((int)(((byte)(110)))));
            this.lblAppVersion.Location = new System.Drawing.Point(55, 36);
            this.lblAppVersion.Name = "lblAppVersion";
            this.lblAppVersion.Size = new System.Drawing.Size(29, 12);
            this.lblAppVersion.TabIndex = 2;
            this.lblAppVersion.Text = "v1.0.0";
            // 
            // pnlSidebarFooter
            // 
            this.pnlSidebarFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(21)))), ((int)(((byte)(26)))));
            this.pnlSidebarFooter.Controls.Add(this.pnlUserAvatar);
            this.pnlSidebarFooter.Controls.Add(this.lblUserName);
            this.pnlSidebarFooter.Controls.Add(this.lblUserRole);
            this.pnlSidebarFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarFooter.Location = new System.Drawing.Point(0, 564);
            this.pnlSidebarFooter.Name = "pnlSidebarFooter";
            this.pnlSidebarFooter.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnlSidebarFooter.Size = new System.Drawing.Size(220, 56);
            this.pnlSidebarFooter.TabIndex = 2;
            this.pnlSidebarFooter.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlSidebarFooter_Paint);
            // 
            // pnlUserAvatar
            // 
            this.pnlUserAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(110)))), ((int)(((byte)(247)))));
            this.pnlUserAvatar.Controls.Add(this.lblAvatarInitials);
            this.pnlUserAvatar.Location = new System.Drawing.Point(12, 13);
            this.pnlUserAvatar.Name = "pnlUserAvatar";
            this.pnlUserAvatar.Size = new System.Drawing.Size(30, 30);
            this.pnlUserAvatar.TabIndex = 0;
            this.pnlUserAvatar.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlUserAvatar_Paint);
            // 
            // lblAvatarInitials
            // 
            this.lblAvatarInitials.BackColor = System.Drawing.Color.Transparent;
            this.lblAvatarInitials.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAvatarInitials.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAvatarInitials.ForeColor = System.Drawing.Color.White;
            this.lblAvatarInitials.Location = new System.Drawing.Point(0, 0);
            this.lblAvatarInitials.Name = "lblAvatarInitials";
            this.lblAvatarInitials.Size = new System.Drawing.Size(30, 30);
            this.lblAvatarInitials.TabIndex = 0;
            this.lblAvatarInitials.Text = "AD";
            this.lblAvatarInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.BackColor = System.Drawing.Color.Transparent;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(185)))), ((int)(((byte)(200)))));
            this.lblUserName.Location = new System.Drawing.Point(50, 13);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(43, 15);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "Admin";
            // 
            // lblUserRole
            // 
            this.lblUserRole.AutoSize = true;
            this.lblUserRole.BackColor = System.Drawing.Color.Transparent;
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.lblUserRole.Location = new System.Drawing.Point(51, 30);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(39, 12);
            this.lblUserRole.TabIndex = 2;
            this.lblUserRole.Text = "Yönetici";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(35)))));
            this.pnlMain.Controls.Add(this.pnlContent);
            this.pnlMain.Controls.Add(this.pnlTopbar);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(220, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(780, 620);
            this.pnlMain.TabIndex = 0;
            // 
            // pnlContent
            // 
            this.pnlContent.AutoScroll = true;
            this.pnlContent.BackColor = System.Drawing.Color.Transparent;
            this.pnlContent.Controls.Add(this.pnlStatCards);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 48);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(20);
            this.pnlContent.Size = new System.Drawing.Size(780, 572);
            this.pnlContent.TabIndex = 0;
            // 
            // pnlStatCards
            // 
            this.pnlStatCards.BackColor = System.Drawing.Color.Transparent;
            this.pnlStatCards.Controls.Add(this.pnlCardHata);
            this.pnlStatCards.Controls.Add(this.pnlCardAy);
            this.pnlStatCards.Controls.Add(this.pnlCardHafta);
            this.pnlStatCards.Controls.Add(this.pnlCardToplam);
            this.pnlStatCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStatCards.Location = new System.Drawing.Point(20, 20);
            this.pnlStatCards.Name = "pnlStatCards";
            this.pnlStatCards.Size = new System.Drawing.Size(740, 110);
            this.pnlStatCards.TabIndex = 0;
            // 
            // pnlCardHata
            // 
            this.pnlCardHata.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.pnlCardHata.Controls.Add(this.lblHataLabel);
            this.pnlCardHata.Controls.Add(this.lblHataVal);
            this.pnlCardHata.Controls.Add(this.lblHataSub);
            this.pnlCardHata.Location = new System.Drawing.Point(546, 0);
            this.pnlCardHata.Name = "pnlCardHata";
            this.pnlCardHata.Size = new System.Drawing.Size(170, 96);
            this.pnlCardHata.TabIndex = 0;
            this.pnlCardHata.Paint += new System.Windows.Forms.PaintEventHandler(this.StatCardDanger_Paint);
            // 
            // lblHataLabel
            // 
            this.lblHataLabel.AutoSize = true;
            this.lblHataLabel.BackColor = System.Drawing.Color.Transparent;
            this.lblHataLabel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHataLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblHataLabel.Location = new System.Drawing.Point(14, 12);
            this.lblHataLabel.Name = "lblHataLabel";
            this.lblHataLabel.Size = new System.Drawing.Size(31, 12);
            this.lblHataLabel.TabIndex = 0;
            this.lblHataLabel.Text = "HATA";
            // 
            // lblHataVal
            // 
            this.lblHataVal.AutoSize = true;
            this.lblHataVal.BackColor = System.Drawing.Color.Transparent;
            this.lblHataVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblHataVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.lblHataVal.Location = new System.Drawing.Point(12, 28);
            this.lblHataVal.Name = "lblHataVal";
            this.lblHataVal.Size = new System.Drawing.Size(35, 41);
            this.lblHataVal.TabIndex = 1;
            this.lblHataVal.Text = "0";
            // 
            // lblHataSub
            // 
            this.lblHataSub.AutoSize = true;
            this.lblHataSub.BackColor = System.Drawing.Color.Transparent;
            this.lblHataSub.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblHataSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblHataSub.Location = new System.Drawing.Point(14, 72);
            this.lblHataSub.Name = "lblHataSub";
            this.lblHataSub.Size = new System.Drawing.Size(66, 12);
            this.lblHataSub.TabIndex = 2;
            this.lblHataSub.Text = "Aktarım hatası";
            // 
            // pnlCardAy
            // 
            this.pnlCardAy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(34)))), ((int)(((byte)(42)))));
            this.pnlCardAy.Controls.Add(this.lblAyLabel);
            this.pnlCardAy.Controls.Add(this.lblAyVal);
            this.pnlCardAy.Controls.Add(this.lblAySub);
            this.pnlCardAy.Location = new System.Drawing.Point(364, 0);
            this.pnlCardAy.Name = "pnlCardAy";
            this.pnlCardAy.Size = new System.Drawing.Size(170, 96);
            this.pnlCardAy.TabIndex = 1;
            this.pnlCardAy.Paint += new System.Windows.Forms.PaintEventHandler(this.StatCard_Paint);
            // 
            // lblAyLabel
            // 
            this.lblAyLabel.AutoSize = true;
            this.lblAyLabel.BackColor = System.Drawing.Color.Transparent;
            this.lblAyLabel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAyLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.lblAyLabel.Location = new System.Drawing.Point(14, 12);
            this.lblAyLabel.Name = "lblAyLabel";
            this.lblAyLabel.Size = new System.Drawing.Size(33, 12);
            this.lblAyLabel.TabIndex = 0;
            this.lblAyLabel.Text = "BU AY";
            // 
            // lblAyVal
            // 
            this.lblAyVal.AutoSize = true;
            this.lblAyVal.BackColor = System.Drawing.Color.Transparent;
            this.lblAyVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblAyVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.lblAyVal.Location = new System.Drawing.Point(12, 28);
            this.lblAyVal.Name = "lblAyVal";
            this.lblAyVal.Size = new System.Drawing.Size(35, 41);
            this.lblAyVal.TabIndex = 1;
            this.lblAyVal.Text = "5";
            // 
            // lblAySub
            // 
            this.lblAySub.AutoSize = true;
            this.lblAySub.BackColor = System.Drawing.Color.Transparent;
            this.lblAySub.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblAySub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(70)))), ((int)(((byte)(85)))));
            this.lblAySub.Location = new System.Drawing.Point(14, 72);
            this.lblAySub.Name = "lblAySub";
            this.lblAySub.Size = new System.Drawing.Size(48, 12);
            this.lblAySub.TabIndex = 2;
            this.lblAySub.Text = "Üretim fişi";
            // 
            // pnlCardHafta
            // 
            this.pnlCardHafta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(34)))), ((int)(((byte)(42)))));
            this.pnlCardHafta.Controls.Add(this.lblHaftaLabel);
            this.pnlCardHafta.Controls.Add(this.lblHaftaVal);
            this.pnlCardHafta.Controls.Add(this.lblHaftaSub);
            this.pnlCardHafta.Location = new System.Drawing.Point(182, 0);
            this.pnlCardHafta.Name = "pnlCardHafta";
            this.pnlCardHafta.Size = new System.Drawing.Size(170, 96);
            this.pnlCardHafta.TabIndex = 2;
            this.pnlCardHafta.Paint += new System.Windows.Forms.PaintEventHandler(this.StatCard_Paint);
            // 
            // lblHaftaLabel
            // 
            this.lblHaftaLabel.AutoSize = true;
            this.lblHaftaLabel.BackColor = System.Drawing.Color.Transparent;
            this.lblHaftaLabel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHaftaLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.lblHaftaLabel.Location = new System.Drawing.Point(14, 12);
            this.lblHaftaLabel.Name = "lblHaftaLabel";
            this.lblHaftaLabel.Size = new System.Drawing.Size(53, 12);
            this.lblHaftaLabel.TabIndex = 0;
            this.lblHaftaLabel.Text = "BU HAFTA";
            // 
            // lblHaftaVal
            // 
            this.lblHaftaVal.AutoSize = true;
            this.lblHaftaVal.BackColor = System.Drawing.Color.Transparent;
            this.lblHaftaVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblHaftaVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.lblHaftaVal.Location = new System.Drawing.Point(12, 28);
            this.lblHaftaVal.Name = "lblHaftaVal";
            this.lblHaftaVal.Size = new System.Drawing.Size(35, 41);
            this.lblHaftaVal.TabIndex = 1;
            this.lblHaftaVal.Text = "3";
            // 
            // lblHaftaSub
            // 
            this.lblHaftaSub.AutoSize = true;
            this.lblHaftaSub.BackColor = System.Drawing.Color.Transparent;
            this.lblHaftaSub.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblHaftaSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(70)))), ((int)(((byte)(85)))));
            this.lblHaftaSub.Location = new System.Drawing.Point(14, 72);
            this.lblHaftaSub.Name = "lblHaftaSub";
            this.lblHaftaSub.Size = new System.Drawing.Size(48, 12);
            this.lblHaftaSub.TabIndex = 2;
            this.lblHaftaSub.Text = "Üretim fişi";
            // 
            // pnlCardToplam
            // 
            this.pnlCardToplam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(34)))), ((int)(((byte)(42)))));
            this.pnlCardToplam.Controls.Add(this.lblToplamLabel);
            this.pnlCardToplam.Controls.Add(this.lblToplamVal);
            this.pnlCardToplam.Controls.Add(this.lblToplamSub);
            this.pnlCardToplam.Location = new System.Drawing.Point(0, 0);
            this.pnlCardToplam.Name = "pnlCardToplam";
            this.pnlCardToplam.Size = new System.Drawing.Size(170, 96);
            this.pnlCardToplam.TabIndex = 3;
            this.pnlCardToplam.Paint += new System.Windows.Forms.PaintEventHandler(this.StatCard_Paint);
            // 
            // lblToplamLabel
            // 
            this.lblToplamLabel.AutoSize = true;
            this.lblToplamLabel.BackColor = System.Drawing.Color.Transparent;
            this.lblToplamLabel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblToplamLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.lblToplamLabel.Location = new System.Drawing.Point(14, 12);
            this.lblToplamLabel.Name = "lblToplamLabel";
            this.lblToplamLabel.Size = new System.Drawing.Size(105, 12);
            this.lblToplamLabel.TabIndex = 0;
            this.lblToplamLabel.Text = "TOPLAM AKTARILAN";
            // 
            // lblToplamVal
            // 
            this.lblToplamVal.AutoSize = true;
            this.lblToplamVal.BackColor = System.Drawing.Color.Transparent;
            this.lblToplamVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblToplamVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.lblToplamVal.Location = new System.Drawing.Point(12, 28);
            this.lblToplamVal.Name = "lblToplamVal";
            this.lblToplamVal.Size = new System.Drawing.Size(35, 41);
            this.lblToplamVal.TabIndex = 1;
            this.lblToplamVal.Text = "5";
            // 
            // lblToplamSub
            // 
            this.lblToplamSub.AutoSize = true;
            this.lblToplamSub.BackColor = System.Drawing.Color.Transparent;
            this.lblToplamSub.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblToplamSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(70)))), ((int)(((byte)(85)))));
            this.lblToplamSub.Location = new System.Drawing.Point(14, 72);
            this.lblToplamSub.Name = "lblToplamSub";
            this.lblToplamSub.Size = new System.Drawing.Size(48, 12);
            this.lblToplamSub.TabIndex = 2;
            this.lblToplamSub.Text = "Üretim fişi";
            // 
            // pnlTopbar
            // 
            this.pnlTopbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(35)))));
            this.pnlTopbar.Controls.Add(this.btn_Exit);
            this.pnlTopbar.Controls.Add(this.btn_Hide);
            this.pnlTopbar.Controls.Add(this.btnRefresh);
            this.pnlTopbar.Controls.Add(this.lblStatusText);
            this.pnlTopbar.Controls.Add(this.pnlStatusDot);
            this.pnlTopbar.Controls.Add(this.lblTopbarSub);
            this.pnlTopbar.Controls.Add(this.lblTopbarTitle);
            this.pnlTopbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopbar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopbar.Name = "pnlTopbar";
            this.pnlTopbar.Size = new System.Drawing.Size(780, 48);
            this.pnlTopbar.TabIndex = 1;
            this.pnlTopbar.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlTopbar_Paint);
            this.pnlTopbar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseDown);
            this.pnlTopbar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseMove);
            this.pnlTopbar.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseUp);
            // 
            // btn_Exit
            // 
            this.btn_Exit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Exit.BackColor = System.Drawing.Color.Transparent;
            this.btn_Exit.FlatAppearance.BorderSize = 0;
            this.btn_Exit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.btn_Exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Exit.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btn_Exit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(135)))), ((int)(((byte)(150)))));
            this.btn_Exit.Location = new System.Drawing.Point(0, 0);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new System.Drawing.Size(40, 48);
            this.btn_Exit.TabIndex = 6;
            this.btn_Exit.Text = "×";
            this.btn_Exit.UseVisualStyleBackColor = false;
            this.btn_Exit.Click += new System.EventHandler(this.btn_Exit_Click);
            this.btn_Exit.MouseEnter += new System.EventHandler(this.BtnExit_MouseEnter);
            this.btn_Exit.MouseLeave += new System.EventHandler(this.BtnExit_MouseLeave);
            // 
            // btn_Hide
            // 
            this.btn_Hide.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Hide.BackColor = System.Drawing.Color.Transparent;
            this.btn_Hide.FlatAppearance.BorderSize = 0;
            this.btn_Hide.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(60)))), ((int)(((byte)(70)))));
            this.btn_Hide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Hide.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btn_Hide.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(135)))), ((int)(((byte)(150)))));
            this.btn_Hide.Location = new System.Drawing.Point(0, 0);
            this.btn_Hide.Name = "btn_Hide";
            this.btn_Hide.Size = new System.Drawing.Size(40, 48);
            this.btn_Hide.TabIndex = 5;
            this.btn_Hide.Text = "−";
            this.btn_Hide.UseVisualStyleBackColor = false;
            this.btn_Hide.Click += new System.EventHandler(this.btn_Hide_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.Transparent;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(65)))));
            this.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.btnRefresh.Location = new System.Drawing.Point(0, 0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(30, 30);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "↻";
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // lblStatusText
            // 
            this.lblStatusText.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusText.AutoSize = true;
            this.lblStatusText.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusText.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStatusText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.lblStatusText.Location = new System.Drawing.Point(0, 0);
            this.lblStatusText.Name = "lblStatusText";
            this.lblStatusText.Size = new System.Drawing.Size(68, 15);
            this.lblStatusText.TabIndex = 3;
            this.lblStatusText.Text = "LOGO Bağlı";
            // 
            // pnlStatusDot
            // 
            this.pnlStatusDot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStatusDot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.pnlStatusDot.Location = new System.Drawing.Point(0, 0);
            this.pnlStatusDot.Name = "pnlStatusDot";
            this.pnlStatusDot.Size = new System.Drawing.Size(8, 8);
            this.pnlStatusDot.TabIndex = 2;
            this.pnlStatusDot.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlStatusDot_Paint);
            // 
            // lblTopbarSub
            // 
            this.lblTopbarSub.AutoSize = true;
            this.lblTopbarSub.BackColor = System.Drawing.Color.Transparent;
            this.lblTopbarSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTopbarSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.lblTopbarSub.Location = new System.Drawing.Point(100, 17);
            this.lblTopbarSub.Name = "lblTopbarSub";
            this.lblTopbarSub.Size = new System.Drawing.Size(39, 15);
            this.lblTopbarSub.TabIndex = 1;
            this.lblTopbarSub.Text = "/ Özet";
            this.lblTopbarSub.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseDown);
            this.lblTopbarSub.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseMove);
            this.lblTopbarSub.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseUp);
            // 
            // lblTopbarTitle
            // 
            this.lblTopbarTitle.AutoSize = true;
            this.lblTopbarTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTopbarTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTopbarTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.lblTopbarTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTopbarTitle.Name = "lblTopbarTitle";
            this.lblTopbarTitle.Size = new System.Drawing.Size(76, 19);
            this.lblTopbarTitle.TabIndex = 0;
            this.lblTopbarTitle.Text = "Ana Sayfa";
            this.lblTopbarTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseDown);
            this.lblTopbarTitle.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseMove);
            this.lblTopbarTitle.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseUp);
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "HomeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LOGO Aktarım";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.HomeForm_FormClosing);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlNavSection.ResumeLayout(false);
            this.pnlLogoArea.ResumeLayout(false);
            this.pnlLogoArea.PerformLayout();
            this.pnlSidebarFooter.ResumeLayout(false);
            this.pnlSidebarFooter.PerformLayout();
            this.pnlUserAvatar.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlStatCards.ResumeLayout(false);
            this.pnlCardHata.ResumeLayout(false);
            this.pnlCardHata.PerformLayout();
            this.pnlCardAy.ResumeLayout(false);
            this.pnlCardAy.PerformLayout();
            this.pnlCardHafta.ResumeLayout(false);
            this.pnlCardHafta.PerformLayout();
            this.pnlCardToplam.ResumeLayout(false);
            this.pnlCardToplam.PerformLayout();
            this.pnlTopbar.ResumeLayout(false);
            this.pnlTopbar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogoArea;
        private System.Windows.Forms.Panel pnlLogoIcon;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblAppVersion;
        private System.Windows.Forms.Panel pnlNavSection;
        private System.Windows.Forms.Label lblNavGenel;
        private System.Windows.Forms.Button btnAnaSayfa;
        private System.Windows.Forms.Button btnUretimFisleri;
        private System.Windows.Forms.Label lblNavKullanici;
        private System.Windows.Forms.Button btnKullanicilar;
        private System.Windows.Forms.Label lblNavAyarlar;
        private System.Windows.Forms.Button btnSqlAyarlari;
        private System.Windows.Forms.Button btnLogoAyarlari;
        private System.Windows.Forms.Panel pnlSidebarFooter;
        private System.Windows.Forms.Panel pnlUserAvatar;
        private System.Windows.Forms.Label lblAvatarInitials;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlTopbar;
        private System.Windows.Forms.Label lblTopbarTitle;
        private System.Windows.Forms.Label lblTopbarSub;
        private System.Windows.Forms.Panel pnlStatusDot;
        private System.Windows.Forms.Label lblStatusText;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btn_Hide;
        private System.Windows.Forms.Button btn_Exit;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlStatCards;
        private System.Windows.Forms.Panel pnlCardToplam;
        private System.Windows.Forms.Label lblToplamLabel;
        private System.Windows.Forms.Label lblToplamVal;
        private System.Windows.Forms.Label lblToplamSub;
        private System.Windows.Forms.Panel pnlCardHafta;
        private System.Windows.Forms.Label lblHaftaLabel;
        private System.Windows.Forms.Label lblHaftaVal;
        private System.Windows.Forms.Label lblHaftaSub;
        private System.Windows.Forms.Panel pnlCardAy;
        private System.Windows.Forms.Label lblAyLabel;
        private System.Windows.Forms.Label lblAyVal;
        private System.Windows.Forms.Label lblAySub;
        private System.Windows.Forms.Panel pnlCardHata;
        private System.Windows.Forms.Label lblHataLabel;
        private System.Windows.Forms.Label lblHataVal;
        private System.Windows.Forms.Label lblHataSub;
        private System.Windows.Forms.Button btn_Log;
    }
}