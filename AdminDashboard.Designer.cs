namespace UniversityManagementSystem
{
    partial class AdminDashboard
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
            this.pnlSide = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnAdmin = new System.Windows.Forms.Button();
            this.btnFaculty = new System.Windows.Forms.Button();
            this.btnStudent = new System.Windows.Forms.Button();
            this.btnDepartment = new System.Windows.Forms.Button();
            this.btnSchedule = new System.Windows.Forms.Button();
            this.btnFees = new System.Windows.Forms.Button();
            this.btnSalary = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            this.pnlSide.Location = new System.Drawing.Point(0, 0);
            this.pnlSide.Name = "pnlSide";
            this.pnlSide.Size = new System.Drawing.Size(220, 720);
            this.pnlSide.TabIndex = 0;
            this.pnlSide.BackColor = System.Drawing.Color.FromArgb(0, 0, 122);
            this.lblTitle.Location = new System.Drawing.Point(0, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(220, 40);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "ADMIN DASHBOARD";
            this.lblTitle.Font = new System.Drawing.Font("Stencil", 20F, System.Drawing.FontStyle.Regular);
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(77, 240, 208);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnHome.Location = new System.Drawing.Point(20, 54);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(180, 32);
            this.btnHome.TabIndex = 2;
            this.btnHome.Text = "HOME";
            this.btnHome.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnHome.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            this.btnAdmin.Location = new System.Drawing.Point(20, 104);
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Size = new System.Drawing.Size(180, 32);
            this.btnAdmin.TabIndex = 3;
            this.btnAdmin.Text = "ADMIN";
            this.btnAdmin.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdmin.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAdmin.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnAdmin.UseVisualStyleBackColor = false;
            this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);
            this.btnFaculty.Location = new System.Drawing.Point(20, 154);
            this.btnFaculty.Name = "btnFaculty";
            this.btnFaculty.Size = new System.Drawing.Size(180, 32);
            this.btnFaculty.TabIndex = 4;
            this.btnFaculty.Text = "FACULTY";
            this.btnFaculty.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnFaculty.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnFaculty.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnFaculty.UseVisualStyleBackColor = false;
            this.btnFaculty.Click += new System.EventHandler(this.btnFaculty_Click);
            this.btnStudent.Location = new System.Drawing.Point(20, 204);
            this.btnStudent.Name = "btnStudent";
            this.btnStudent.Size = new System.Drawing.Size(180, 32);
            this.btnStudent.TabIndex = 5;
            this.btnStudent.Text = "STUDENT";
            this.btnStudent.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnStudent.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnStudent.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnStudent.UseVisualStyleBackColor = false;
            this.btnStudent.Click += new System.EventHandler(this.btnStudent_Click);
            this.btnDepartment.Location = new System.Drawing.Point(20, 254);
            this.btnDepartment.Name = "btnDepartment";
            this.btnDepartment.Size = new System.Drawing.Size(180, 32);
            this.btnDepartment.TabIndex = 6;
            this.btnDepartment.Text = "DEPARTMENT && COURSE";
            this.btnDepartment.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnDepartment.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnDepartment.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnDepartment.UseVisualStyleBackColor = false;
            this.btnDepartment.Click += new System.EventHandler(this.btnDepartment_Click);
            this.btnSchedule.Location = new System.Drawing.Point(20, 304);
            this.btnSchedule.Name = "btnSchedule";
            this.btnSchedule.Size = new System.Drawing.Size(180, 32);
            this.btnSchedule.TabIndex = 7;
            this.btnSchedule.Text = "SCHEDULE";
            this.btnSchedule.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnSchedule.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSchedule.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnSchedule.UseVisualStyleBackColor = false;
            this.btnSchedule.Click += new System.EventHandler(this.btnSchedule_Click);
            this.btnFees.Location = new System.Drawing.Point(20, 354);
            this.btnFees.Name = "btnFees";
            this.btnFees.Size = new System.Drawing.Size(180, 32);
            this.btnFees.TabIndex = 8;
            this.btnFees.Text = "FEES";
            this.btnFees.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnFees.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnFees.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnFees.UseVisualStyleBackColor = false;
            this.btnFees.Click += new System.EventHandler(this.btnFees_Click);
            this.btnSalary.Location = new System.Drawing.Point(20, 404);
            this.btnSalary.Name = "btnSalary";
            this.btnSalary.Size = new System.Drawing.Size(180, 32);
            this.btnSalary.TabIndex = 9;
            this.btnSalary.Text = "SALARY";
            this.btnSalary.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnSalary.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSalary.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnSalary.UseVisualStyleBackColor = false;
            this.btnSalary.Click += new System.EventHandler(this.btnSalary_Click);
            this.btnLogout.Location = new System.Drawing.Point(40, 462);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(140, 32);
            this.btnLogout.TabIndex = 10;
            this.btnLogout.Text = "LOG OUT";
            this.btnLogout.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(210, 20, 20);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.pnlMain.Location = new System.Drawing.Point(220, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1060, 720);
            this.pnlMain.TabIndex = 11;
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(176, 64, 204);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(176, 64, 204);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlSide);
            this.pnlSide.Controls.Add(this.lblTitle);
            this.pnlSide.Controls.Add(this.btnHome);
            this.pnlSide.Controls.Add(this.btnAdmin);
            this.pnlSide.Controls.Add(this.btnFaculty);
            this.pnlSide.Controls.Add(this.btnStudent);
            this.pnlSide.Controls.Add(this.btnDepartment);
            this.pnlSide.Controls.Add(this.btnSchedule);
            this.pnlSide.Controls.Add(this.btnFees);
            this.pnlSide.Controls.Add(this.btnSalary);
            this.pnlSide.Controls.Add(this.btnLogout);
            this.Controls.Add(this.pnlMain);
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlSide;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnAdmin;
        private System.Windows.Forms.Button btnFaculty;
        private System.Windows.Forms.Button btnStudent;
        private System.Windows.Forms.Button btnDepartment;
        private System.Windows.Forms.Button btnSchedule;
        private System.Windows.Forms.Button btnFees;
        private System.Windows.Forms.Button btnSalary;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlMain;
    }
}
