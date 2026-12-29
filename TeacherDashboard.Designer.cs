namespace UniversityManagementSystem
{
    partial class TeacherDashboard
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
            this.btnCourses = new System.Windows.Forms.Button();
            this.btnAssignment = new System.Windows.Forms.Button();
            this.btnAttendance = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnPersonal = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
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
            this.lblTitle.Text = "TEACHER";
            this.lblTitle.Font = new System.Drawing.Font("Stencil", 20F, System.Drawing.FontStyle.Regular);
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(77, 240, 208);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCourses.Location = new System.Drawing.Point(20, 54);
            this.btnCourses.Name = "btnCourses";
            this.btnCourses.Size = new System.Drawing.Size(180, 32);
            this.btnCourses.TabIndex = 2;
            this.btnCourses.Text = "COURSES";
            this.btnCourses.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnCourses.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnCourses.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnCourses.UseVisualStyleBackColor = false;
            this.btnCourses.Click += new System.EventHandler(this.btnCourses_Click);
            this.btnAssignment.Location = new System.Drawing.Point(20, 102);
            this.btnAssignment.Name = "btnAssignment";
            this.btnAssignment.Size = new System.Drawing.Size(180, 32);
            this.btnAssignment.TabIndex = 3;
            this.btnAssignment.Text = "ASSIGNMENT";
            this.btnAssignment.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnAssignment.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAssignment.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnAssignment.UseVisualStyleBackColor = false;
            this.btnAssignment.Click += new System.EventHandler(this.btnAssignment_Click);
            this.btnAttendance.Location = new System.Drawing.Point(20, 150);
            this.btnAttendance.Name = "btnAttendance";
            this.btnAttendance.Size = new System.Drawing.Size(180, 32);
            this.btnAttendance.TabIndex = 4;
            this.btnAttendance.Text = "ATTENDANCE";
            this.btnAttendance.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnAttendance.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAttendance.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnAttendance.UseVisualStyleBackColor = false;
            this.btnAttendance.Click += new System.EventHandler(this.btnAttendance_Click);
            this.btnReport.Location = new System.Drawing.Point(20, 198);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(180, 32);
            this.btnReport.TabIndex = 5;
            this.btnReport.Text = "STUDENT REPORT";
            this.btnReport.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnReport.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnReport.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnReport.UseVisualStyleBackColor = false;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            this.btnPersonal.Location = new System.Drawing.Point(20, 246);
            this.btnPersonal.Name = "btnPersonal";
            this.btnPersonal.Size = new System.Drawing.Size(180, 32);
            this.btnPersonal.TabIndex = 6;
            this.btnPersonal.Text = "PERSONAL INFORMATION";
            this.btnPersonal.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnPersonal.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnPersonal.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnPersonal.UseVisualStyleBackColor = false;
            this.btnPersonal.Click += new System.EventHandler(this.btnPersonal_Click);
            this.btnLogout.Location = new System.Drawing.Point(40, 302);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(140, 32);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "LOG OUT";
            this.btnLogout.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(210, 20, 20);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(176, 64, 204);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlSide);
            this.pnlSide.Controls.Add(this.lblTitle);
            this.pnlSide.Controls.Add(this.btnCourses);
            this.pnlSide.Controls.Add(this.btnAssignment);
            this.pnlSide.Controls.Add(this.btnAttendance);
            this.pnlSide.Controls.Add(this.btnReport);
            this.pnlSide.Controls.Add(this.btnPersonal);
            this.pnlSide.Controls.Add(this.btnLogout);
            this.Name = "TeacherDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Teacher Dashboard";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlSide;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnCourses;
        private System.Windows.Forms.Button btnAssignment;
        private System.Windows.Forms.Button btnAttendance;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnPersonal;
        private System.Windows.Forms.Button btnLogout;
    }
}
