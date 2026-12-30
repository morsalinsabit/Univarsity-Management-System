namespace UniversityManagementSystem
{
    partial class LoginForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.picCampus = new System.Windows.Forms.PictureBox();
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.chkShow = new System.Windows.Forms.CheckBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnAdminLogin = new System.Windows.Forms.Button();
            this.btnCreate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picCampus)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.Location = new System.Drawing.Point(0, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(640, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "UNIVERSITY";
            this.lblTitle.Font = new System.Drawing.Font("Stencil", 20F, System.Drawing.FontStyle.Regular);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.picCampus.Location = new System.Drawing.Point(30, 70);
            this.picCampus.Name = "picCampus";
            this.picCampus.Size = new System.Drawing.Size(560, 520);
            this.picCampus.TabIndex = 1;
            this.picCampus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.lblLogin.Location = new System.Drawing.Point(800, 70);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(300, 40);
            this.lblLogin.TabIndex = 2;
            this.lblLogin.Text = "LOGIN";
            this.lblLogin.Font = new System.Drawing.Font("Stencil", 20F, System.Drawing.FontStyle.Regular);
            this.lblLogin.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.lblLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblUser.Location = new System.Drawing.Point(780, 200);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(130, 24);
            this.lblUser.TabIndex = 3;
            this.lblUser.Text = "Username :";
            this.lblUser.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txtUser.Location = new System.Drawing.Point(910, 200);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(200, 24);
            this.txtUser.TabIndex = 4;
            this.lblPass.Location = new System.Drawing.Point(780, 260);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(130, 24);
            this.lblPass.TabIndex = 5;
            this.lblPass.Text = "Password :";
            this.lblPass.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txtPass.Location = new System.Drawing.Point(910, 260);
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(200, 24);
            this.txtPass.TabIndex = 6;
            this.txtPass.UseSystemPasswordChar = true;
            this.chkShow.Location = new System.Drawing.Point(910, 292);
            this.chkShow.Name = "chkShow";
            this.chkShow.Size = new System.Drawing.Size(160, 22);
            this.chkShow.TabIndex = 7;
            this.chkShow.Text = "Show Password";
            this.chkShow.BackColor = System.Drawing.Color.FromArgb(178, 242, 235);
            this.chkShow.CheckedChanged += new System.EventHandler(this.chkShow_CheckedChanged);
            this.btnLogin.Location = new System.Drawing.Point(910, 360);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(200, 36);
            this.btnLogin.TabIndex = 8;
            this.btnLogin.Text = "Login";
            this.btnLogin.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.btnAdminLogin.Location = new System.Drawing.Point(920, 410);
            this.btnAdminLogin.Name = "btnAdminLogin";
            this.btnAdminLogin.Size = new System.Drawing.Size(180, 26);
            this.btnAdminLogin.TabIndex = 9;
            this.btnAdminLogin.Text = "Admin Login";
            this.btnAdminLogin.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminLogin.BackColor = System.Drawing.Color.FromArgb(178, 242, 235);
            this.btnAdminLogin.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnAdminLogin.UseVisualStyleBackColor = false;
            this.btnAdminLogin.Click += new System.EventHandler(this.btnAdminLogin_Click);
            this.btnCreate.Location = new System.Drawing.Point(920, 444);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(180, 26);
            this.btnCreate.TabIndex = 10;
            this.btnCreate.Text = "Create An Account";
            this.btnCreate.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(178, 242, 235);
            this.btnCreate.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(178, 242, 235);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.picCampus);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.txtPass);
            this.Controls.Add(this.chkShow);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnAdminLogin);
            this.Controls.Add(this.btnCreate);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            ((System.ComponentModel.ISupportInitialize)(this.picCampus)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox picCampus;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.CheckBox chkShow;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnAdminLogin;
        private System.Windows.Forms.Button btnCreate;
    }
}
