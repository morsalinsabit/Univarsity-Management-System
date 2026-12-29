namespace UniversityManagementSystem
{
    partial class AdminCodeForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnBack = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.picLock = new System.Windows.Forms.PictureBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.chkShow = new System.Windows.Forms.CheckBox();
            this.btnEnter = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picLock)).BeginInit();
            this.SuspendLayout();
            this.btnBack.Location = new System.Drawing.Point(10, 10);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(44, 30);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "<<";
            this.btnBack.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            this.lblTitle.Location = new System.Drawing.Point(0, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1280, 40);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "ADMIN REGISTRATION";
            this.lblTitle.Font = new System.Drawing.Font("Stencil", 20F, System.Drawing.FontStyle.Regular);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.picLock.Location = new System.Drawing.Point(120, 200);
            this.picLock.Name = "picLock";
            this.picLock.Size = new System.Drawing.Size(240, 240);
            this.picLock.TabIndex = 2;
            this.picLock.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.lblCode.Location = new System.Drawing.Point(500, 220);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(130, 24);
            this.lblCode.TabIndex = 3;
            this.lblCode.Text = "Enter Code :";
            this.lblCode.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txtCode.Location = new System.Drawing.Point(630, 220);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(200, 24);
            this.txtCode.TabIndex = 4;
            this.txtCode.UseSystemPasswordChar = true;
            this.chkShow.Location = new System.Drawing.Point(630, 260);
            this.chkShow.Name = "chkShow";
            this.chkShow.Size = new System.Drawing.Size(160, 22);
            this.chkShow.TabIndex = 5;
            this.chkShow.Text = "Show Code";
            this.chkShow.BackColor = System.Drawing.Color.FromArgb(178, 242, 235);
            this.chkShow.CheckedChanged += new System.EventHandler(this.chkShow_CheckedChanged);
            this.btnEnter.Location = new System.Drawing.Point(630, 340);
            this.btnEnter.Name = "btnEnter";
            this.btnEnter.Size = new System.Drawing.Size(200, 36);
            this.btnEnter.TabIndex = 6;
            this.btnEnter.Text = "ENTER";
            this.btnEnter.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnEnter.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnEnter.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnEnter.UseVisualStyleBackColor = false;
            this.btnEnter.Click += new System.EventHandler(this.btnEnter_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(178, 242, 235);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.picLock);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.chkShow);
            this.Controls.Add(this.btnEnter);
            this.Name = "AdminCodeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Registration";
            ((System.ComponentModel.ISupportInitialize)(this.picLock)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox picLock;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.CheckBox chkShow;
        private System.Windows.Forms.Button btnEnter;
    }
}
