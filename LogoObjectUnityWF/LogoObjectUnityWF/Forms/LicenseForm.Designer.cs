namespace LogoObjectUnityWF.Forms
{
    partial class LicenseForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LicenseForm));
            this.pnlTopbar = new System.Windows.Forms.Panel();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.btnRetry = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.pnlDiv = new System.Windows.Forms.Panel();
            this.lblCopyHint = new System.Windows.Forms.Label();
            this.pnlHwBox = new System.Windows.Forms.Panel();
            this.lblHwLabel = new System.Windows.Forms.Label();
            this.txtHardwareId = new System.Windows.Forms.TextBox();
            this.btnCopy = new System.Windows.Forms.Button();
            this.lblDetailMsg = new System.Windows.Forms.Label();
            this.lblMainMsg = new System.Windows.Forms.Label();
            this.pnlIcon = new System.Windows.Forms.Panel();
            this.lblErrorIcon = new System.Windows.Forms.Label();
            this.pnlTopbar.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlHwBox.SuspendLayout();
            this.pnlIcon.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopbar
            // 
            this.pnlTopbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(21)))), ((int)(((byte)(26)))));
            this.pnlTopbar.Controls.Add(this.lblSubTitle);
            this.pnlTopbar.Controls.Add(this.lblTitle);
            this.pnlTopbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopbar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopbar.Name = "pnlTopbar";
            this.pnlTopbar.Size = new System.Drawing.Size(480, 56);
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
            this.lblSubTitle.Size = new System.Drawing.Size(174, 13);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "LOGO Aktarım — Lisans Yönetimi";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(127, 19);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Lisans Doğrulama";
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(35)))));
            this.pnlBody.Controls.Add(this.btnRetry);
            this.pnlBody.Controls.Add(this.btnExit);
            this.pnlBody.Controls.Add(this.pnlDiv);
            this.pnlBody.Controls.Add(this.lblCopyHint);
            this.pnlBody.Controls.Add(this.pnlHwBox);
            this.pnlBody.Controls.Add(this.lblDetailMsg);
            this.pnlBody.Controls.Add(this.lblMainMsg);
            this.pnlBody.Controls.Add(this.pnlIcon);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 56);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(28);
            this.pnlBody.Size = new System.Drawing.Size(480, 324);
            this.pnlBody.TabIndex = 1;
            // 
            // btnRetry
            // 
            this.btnRetry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(110)))), ((int)(((byte)(247)))));
            this.btnRetry.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRetry.FlatAppearance.BorderSize = 0;
            this.btnRetry.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.btnRetry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetry.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRetry.ForeColor = System.Drawing.Color.White;
            this.btnRetry.Location = new System.Drawing.Point(28, 256);
            this.btnRetry.Name = "btnRetry";
            this.btnRetry.Size = new System.Drawing.Size(130, 34);
            this.btnRetry.TabIndex = 6;
            this.btnRetry.Text = "↻  Tekrar Dene";
            this.btnRetry.UseVisualStyleBackColor = false;
            this.btnRetry.Click += new System.EventHandler(this.btnRetry_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(322, 256);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(130, 34);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "Çıkış";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // pnlDiv
            // 
            this.pnlDiv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(42)))), ((int)(((byte)(52)))));
            this.pnlDiv.Location = new System.Drawing.Point(28, 244);
            this.pnlDiv.Name = "pnlDiv";
            this.pnlDiv.Size = new System.Drawing.Size(424, 1);
            this.pnlDiv.TabIndex = 5;
            // 
            // lblCopyHint
            // 
            this.lblCopyHint.BackColor = System.Drawing.Color.Transparent;
            this.lblCopyHint.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCopyHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(70)))), ((int)(((byte)(85)))));
            this.lblCopyHint.Location = new System.Drawing.Point(28, 198);
            this.lblCopyHint.Name = "lblCopyHint";
            this.lblCopyHint.Size = new System.Drawing.Size(424, 36);
            this.lblCopyHint.TabIndex = 4;
            this.lblCopyHint.Text = "Donanım kimliğini kopyalayıp yetkili kişiye iletin. Lisans tanımlandıktan sonra \'" +
    "Tekrar Dene\' butonuna basın.";
            // 
            // pnlHwBox
            // 
            this.pnlHwBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            this.pnlHwBox.Controls.Add(this.lblHwLabel);
            this.pnlHwBox.Controls.Add(this.txtHardwareId);
            this.pnlHwBox.Controls.Add(this.btnCopy);
            this.pnlHwBox.Location = new System.Drawing.Point(28, 110);
            this.pnlHwBox.Name = "pnlHwBox";
            this.pnlHwBox.Padding = new System.Windows.Forms.Padding(14, 12, 14, 12);
            this.pnlHwBox.Size = new System.Drawing.Size(424, 80);
            this.pnlHwBox.TabIndex = 3;
            this.pnlHwBox.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlHwBox_Paint);
            // 
            // lblHwLabel
            // 
            this.lblHwLabel.AutoSize = true;
            this.lblHwLabel.BackColor = System.Drawing.Color.Transparent;
            this.lblHwLabel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblHwLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(70)))), ((int)(((byte)(85)))));
            this.lblHwLabel.Location = new System.Drawing.Point(14, 12);
            this.lblHwLabel.Name = "lblHwLabel";
            this.lblHwLabel.Size = new System.Drawing.Size(197, 12);
            this.lblHwLabel.TabIndex = 0;
            this.lblHwLabel.Text = "DONANIM KİMLİĞİ — Yetkili kişiye iletin";
            // 
            // txtHardwareId
            // 
            this.txtHardwareId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(25)))), ((int)(((byte)(31)))));
            this.txtHardwareId.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtHardwareId.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.txtHardwareId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(110)))), ((int)(((byte)(247)))));
            this.txtHardwareId.Location = new System.Drawing.Point(14, 34);
            this.txtHardwareId.Name = "txtHardwareId";
            this.txtHardwareId.ReadOnly = true;
            this.txtHardwareId.Size = new System.Drawing.Size(340, 18);
            this.txtHardwareId.TabIndex = 1;
            this.txtHardwareId.Text = "Yükleniyor...";
            // 
            // btnCopy
            // 
            this.btnCopy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(110)))), ((int)(((byte)(247)))));
            this.btnCopy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopy.FlatAppearance.BorderSize = 0;
            this.btnCopy.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.btnCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopy.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCopy.ForeColor = System.Drawing.Color.White;
            this.btnCopy.Location = new System.Drawing.Point(358, 30);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(52, 26);
            this.btnCopy.TabIndex = 2;
            this.btnCopy.Text = "Kopyala";
            this.btnCopy.UseVisualStyleBackColor = false;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // lblDetailMsg
            // 
            this.lblDetailMsg.BackColor = System.Drawing.Color.Transparent;
            this.lblDetailMsg.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.lblDetailMsg.Location = new System.Drawing.Point(82, 54);
            this.lblDetailMsg.Name = "lblDetailMsg";
            this.lblDetailMsg.Size = new System.Drawing.Size(360, 40);
            this.lblDetailMsg.TabIndex = 2;
            this.lblDetailMsg.Text = "Bu donanım için lisans kaydı bulunamadı.";
            // 
            // lblMainMsg
            // 
            this.lblMainMsg.BackColor = System.Drawing.Color.Transparent;
            this.lblMainMsg.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMainMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.lblMainMsg.Location = new System.Drawing.Point(82, 28);
            this.lblMainMsg.Name = "lblMainMsg";
            this.lblMainMsg.Size = new System.Drawing.Size(360, 24);
            this.lblMainMsg.TabIndex = 1;
            this.lblMainMsg.Text = "Lisans Geçersiz";
            // 
            // pnlIcon
            // 
            this.pnlIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.pnlIcon.Controls.Add(this.lblErrorIcon);
            this.pnlIcon.Location = new System.Drawing.Point(28, 28);
            this.pnlIcon.Name = "pnlIcon";
            this.pnlIcon.Size = new System.Drawing.Size(44, 44);
            this.pnlIcon.TabIndex = 0;
            this.pnlIcon.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlIcon_Paint);
            // 
            // lblErrorIcon
            // 
            this.lblErrorIcon.BackColor = System.Drawing.Color.Transparent;
            this.lblErrorIcon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblErrorIcon.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblErrorIcon.ForeColor = System.Drawing.Color.White;
            this.lblErrorIcon.Location = new System.Drawing.Point(0, 0);
            this.lblErrorIcon.Name = "lblErrorIcon";
            this.lblErrorIcon.Size = new System.Drawing.Size(44, 44);
            this.lblErrorIcon.TabIndex = 0;
            this.lblErrorIcon.Text = "!";
            this.lblErrorIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LicenseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(29)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(480, 380);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlTopbar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(480, 380);
            this.MinimumSize = new System.Drawing.Size(480, 380);
            this.Name = "LicenseForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lisans Doğrulama";
            this.pnlTopbar.ResumeLayout(false);
            this.pnlTopbar.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.pnlHwBox.ResumeLayout(false);
            this.pnlHwBox.PerformLayout();
            this.pnlIcon.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopbar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlIcon;
        private System.Windows.Forms.Label lblErrorIcon;
        private System.Windows.Forms.Label lblMainMsg;
        private System.Windows.Forms.Label lblDetailMsg;
        private System.Windows.Forms.Panel pnlHwBox;
        private System.Windows.Forms.Label lblHwLabel;
        private System.Windows.Forms.TextBox txtHardwareId;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Label lblCopyHint;
        private System.Windows.Forms.Panel pnlDiv;
        private System.Windows.Forms.Button btnRetry;
        private System.Windows.Forms.Button btnExit;
    }
}