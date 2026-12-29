namespace UniversityManagementSystem
{
    partial class AdminHomePage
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
            this.lblStudents = new System.Windows.Forms.Label();
            this.lblFaculty = new System.Windows.Forms.Label();
            this.lblDepartments = new System.Windows.Forms.Label();
            this.lblCourses = new System.Windows.Forms.Label();
            this.lblFees = new System.Windows.Forms.Label();
            this.lblSalaries = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lblTitle.Location = new System.Drawing.Point(0, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1060, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "UNIVERSITY";
            this.lblTitle.Font = new System.Drawing.Font("Stencil", 20F, System.Drawing.FontStyle.Regular);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStudents.Location = new System.Drawing.Point(60, 100);
            this.lblStudents.Name = "lblStudents";
            this.lblStudents.Size = new System.Drawing.Size(220, 110);
            this.lblStudents.TabIndex = 1;
            this.lblStudents.Text = "Students";
            this.lblStudents.Font = new System.Drawing.Font("Stencil", 14F, System.Drawing.FontStyle.Regular);
            this.lblStudents.BackColor = System.Drawing.Color.FromArgb(190, 190, 250);
            this.lblStudents.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.lblStudents.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblFaculty.Location = new System.Drawing.Point(300, 100);
            this.lblFaculty.Name = "lblFaculty";
            this.lblFaculty.Size = new System.Drawing.Size(220, 110);
            this.lblFaculty.TabIndex = 2;
            this.lblFaculty.Text = "Faculty";
            this.lblFaculty.Font = new System.Drawing.Font("Stencil", 14F, System.Drawing.FontStyle.Regular);
            this.lblFaculty.BackColor = System.Drawing.Color.FromArgb(190, 190, 250);
            this.lblFaculty.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.lblFaculty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDepartments.Location = new System.Drawing.Point(540, 100);
            this.lblDepartments.Name = "lblDepartments";
            this.lblDepartments.Size = new System.Drawing.Size(220, 110);
            this.lblDepartments.TabIndex = 3;
            this.lblDepartments.Text = "Departments";
            this.lblDepartments.Font = new System.Drawing.Font("Stencil", 14F, System.Drawing.FontStyle.Regular);
            this.lblDepartments.BackColor = System.Drawing.Color.FromArgb(190, 190, 250);
            this.lblDepartments.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.lblDepartments.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCourses.Location = new System.Drawing.Point(780, 100);
            this.lblCourses.Name = "lblCourses";
            this.lblCourses.Size = new System.Drawing.Size(220, 110);
            this.lblCourses.TabIndex = 4;
            this.lblCourses.Text = "Courses";
            this.lblCourses.Font = new System.Drawing.Font("Stencil", 14F, System.Drawing.FontStyle.Regular);
            this.lblCourses.BackColor = System.Drawing.Color.FromArgb(190, 190, 250);
            this.lblCourses.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.lblCourses.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblFees.Location = new System.Drawing.Point(180, 260);
            this.lblFees.Name = "lblFees";
            this.lblFees.Size = new System.Drawing.Size(330, 120);
            this.lblFees.TabIndex = 5;
            this.lblFees.Text = "Fees";
            this.lblFees.Font = new System.Drawing.Font("Stencil", 14F, System.Drawing.FontStyle.Regular);
            this.lblFees.BackColor = System.Drawing.Color.FromArgb(230, 110, 230);
            this.lblFees.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.lblFees.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSalaries.Location = new System.Drawing.Point(550, 260);
            this.lblSalaries.Name = "lblSalaries";
            this.lblSalaries.Size = new System.Drawing.Size(330, 120);
            this.lblSalaries.TabIndex = 6;
            this.lblSalaries.Text = "Salaries";
            this.lblSalaries.Font = new System.Drawing.Font("Stencil", 14F, System.Drawing.FontStyle.Regular);
            this.lblSalaries.BackColor = System.Drawing.Color.FromArgb(20, 210, 185);
            this.lblSalaries.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.lblSalaries.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(176, 64, 204);
            this.ClientSize = new System.Drawing.Size(1060, 720);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblStudents);
            this.Controls.Add(this.lblFaculty);
            this.Controls.Add(this.lblDepartments);
            this.Controls.Add(this.lblCourses);
            this.Controls.Add(this.lblFees);
            this.Controls.Add(this.lblSalaries);
            this.Name = "AdminHomePage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Home";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStudents;
        private System.Windows.Forms.Label lblFaculty;
        private System.Windows.Forms.Label lblDepartments;
        private System.Windows.Forms.Label lblCourses;
        private System.Windows.Forms.Label lblFees;
        private System.Windows.Forms.Label lblSalaries;
    }
}
