namespace UniversityManagementSystem
{
    partial class StudentDashboard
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
            this.pnlSide = new System.Windows.Forms.Panel();
            this.btnProfile = new System.Windows.Forms.Button();
            this.btnCourses = new System.Windows.Forms.Button();
            this.btnEnrollment = new System.Windows.Forms.Button();
            this.btnGrade = new System.Windows.Forms.Button();
            this.btnExams = new System.Windows.Forms.Button();
            this.btnMaterial = new System.Windows.Forms.Button();
            this.btnFees = new System.Windows.Forms.Button();
            this.btnNotify = new System.Windows.Forms.Button();
            this.btnDiscussion = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1280, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "STUDENT DASHBOARD";
            this.lblTitle.Font = new System.Drawing.Font("Stencil", 20F, System.Drawing.FontStyle.Regular);
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(145, 25, 200);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlSide.Location = new System.Drawing.Point(0, 40);
            this.pnlSide.Name = "pnlSide";
            this.pnlSide.Size = new System.Drawing.Size(220, 680);
            this.pnlSide.TabIndex = 1;
            this.pnlSide.BackColor = System.Drawing.Color.FromArgb(0, 0, 122);
            this.btnProfile.Location = new System.Drawing.Point(20, 10);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(180, 32);
            this.btnProfile.TabIndex = 2;
            this.btnProfile.Text = "STUDENT PROFILE";
            this.btnProfile.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnProfile.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnProfile.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnProfile.UseVisualStyleBackColor = false;
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            this.btnCourses.Location = new System.Drawing.Point(20, 62);
            this.btnCourses.Name = "btnCourses";
            this.btnCourses.Size = new System.Drawing.Size(180, 32);
            this.btnCourses.TabIndex = 3;
            this.btnCourses.Text = "COURSES";
            this.btnCourses.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnCourses.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnCourses.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnCourses.UseVisualStyleBackColor = false;
            this.btnCourses.Click += new System.EventHandler(this.btnCourses_Click);
            this.btnEnrollment.Location = new System.Drawing.Point(20, 114);
            this.btnEnrollment.Name = "btnEnrollment";
            this.btnEnrollment.Size = new System.Drawing.Size(180, 32);
            this.btnEnrollment.TabIndex = 4;
            this.btnEnrollment.Text = "ENROLLMENT";
            this.btnEnrollment.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnEnrollment.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnEnrollment.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnEnrollment.UseVisualStyleBackColor = false;
            this.btnEnrollment.Click += new System.EventHandler(this.btnEnrollment_Click);
            this.btnGrade.Location = new System.Drawing.Point(20, 166);
            this.btnGrade.Name = "btnGrade";
            this.btnGrade.Size = new System.Drawing.Size(180, 32);
            this.btnGrade.TabIndex = 5;
            this.btnGrade.Text = "GRADE PERFORM";
            this.btnGrade.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnGrade.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnGrade.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnGrade.UseVisualStyleBackColor = false;
            this.btnGrade.Click += new System.EventHandler(this.btnGrade_Click);
            this.btnExams.Location = new System.Drawing.Point(20, 218);
            this.btnExams.Name = "btnExams";
            this.btnExams.Size = new System.Drawing.Size(180, 32);
            this.btnExams.TabIndex = 6;
            this.btnExams.Text = "EXAMS";
            this.btnExams.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnExams.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnExams.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnExams.UseVisualStyleBackColor = false;
            this.btnExams.Click += new System.EventHandler(this.btnExams_Click);
            this.btnMaterial.Location = new System.Drawing.Point(20, 270);
            this.btnMaterial.Name = "btnMaterial";
            this.btnMaterial.Size = new System.Drawing.Size(180, 32);
            this.btnMaterial.TabIndex = 7;
            this.btnMaterial.Text = "COURSE MATERIAL";
            this.btnMaterial.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnMaterial.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnMaterial.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnMaterial.UseVisualStyleBackColor = false;
            this.btnMaterial.Click += new System.EventHandler(this.btnMaterial_Click);
            this.btnFees.Location = new System.Drawing.Point(20, 322);
            this.btnFees.Name = "btnFees";
            this.btnFees.Size = new System.Drawing.Size(180, 32);
            this.btnFees.TabIndex = 8;
            this.btnFees.Text = "FEES STATUS";
            this.btnFees.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnFees.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnFees.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnFees.UseVisualStyleBackColor = false;
            this.btnFees.Click += new System.EventHandler(this.btnFees_Click);
            this.btnNotify.Location = new System.Drawing.Point(20, 374);
            this.btnNotify.Name = "btnNotify";
            this.btnNotify.Size = new System.Drawing.Size(180, 32);
            this.btnNotify.TabIndex = 9;
            this.btnNotify.Text = "NOTIFICATIONS";
            this.btnNotify.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnNotify.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnNotify.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnNotify.UseVisualStyleBackColor = false;
            this.btnNotify.Click += new System.EventHandler(this.btnNotify_Click);
            this.btnDiscussion.Location = new System.Drawing.Point(20, 426);
            this.btnDiscussion.Name = "btnDiscussion";
            this.btnDiscussion.Size = new System.Drawing.Size(180, 32);
            this.btnDiscussion.TabIndex = 10;
            this.btnDiscussion.Text = "DISCUSSION";
            this.btnDiscussion.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnDiscussion.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnDiscussion.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
            this.btnDiscussion.UseVisualStyleBackColor = false;
            this.btnDiscussion.Click += new System.EventHandler(this.btnDiscussion_Click);
            this.btnLogout.Location = new System.Drawing.Point(40, 486);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(140, 32);
            this.btnLogout.TabIndex = 11;
            this.btnLogout.Text = "LOG OUT";
            this.btnLogout.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(210, 20, 20);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.pnlMain.Location = new System.Drawing.Point(220, 40);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1060, 680);
            this.pnlMain.TabIndex = 12;
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(176, 64, 204);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(176, 64, 204);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlSide);
            this.pnlSide.Controls.Add(this.btnProfile);
            this.pnlSide.Controls.Add(this.btnCourses);
            this.pnlSide.Controls.Add(this.btnEnrollment);
            this.pnlSide.Controls.Add(this.btnGrade);
            this.pnlSide.Controls.Add(this.btnExams);
            this.pnlSide.Controls.Add(this.btnMaterial);
            this.pnlSide.Controls.Add(this.btnFees);
            this.pnlSide.Controls.Add(this.btnNotify);
            this.pnlSide.Controls.Add(this.btnDiscussion);
            this.pnlSide.Controls.Add(this.btnLogout);
            this.Controls.Add(this.pnlMain);
            this.Name = "StudentDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student Dashboard";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlSide;
        private System.Windows.Forms.Button btnProfile;
        private System.Windows.Forms.Button btnCourses;
        private System.Windows.Forms.Button btnEnrollment;
        private System.Windows.Forms.Button btnGrade;
        private System.Windows.Forms.Button btnExams;
        private System.Windows.Forms.Button btnMaterial;
        private System.Windows.Forms.Button btnFees;
        private System.Windows.Forms.Button btnNotify;
        private System.Windows.Forms.Button btnDiscussion;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlMain;
    }
}
