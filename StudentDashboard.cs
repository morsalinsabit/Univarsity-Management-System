using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class StudentDashboard : Form
    {
        public StudentDashboard()
        {
            InitializeComponent();
            Ui.Run(() => Nav.LoadPage(pnlMain, new StudentProfilePage()));
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new StudentProfilePage()));
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new StudentCoursesPage()));
        }

        private void btnEnrollment_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new EnrollmentPage()));
        }

        private void btnGrade_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new GradePage()));
        }

        private void btnExams_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new ExamPage()));
        }

        private void btnMaterial_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new MaterialPage()));
        }

        private void btnFees_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new FeesStatusPage()));
        }

        private void btnNotify_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new NotificationPage()));
        }

        private void btnDiscussion_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new CommunicationPage()));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.UserId = 0;
            Session.Name = "";
            Nav.Go(this, new LoginForm());
        }
    }
}
