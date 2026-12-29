using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class TeacherDashboard : Form
    {
        public TeacherDashboard()
        {
            InitializeComponent();
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new TeacherCoursesForm());
        }

        private void btnAssignment_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new AssignmentForm());
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new AttendanceForm());
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new StudentReportForm());
        }

        private void btnPersonal_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new PersonalInfoForm());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.UserId = 0;
            Session.Name = "";
            Nav.Go(this, new LoginForm());
        }
    }
}
