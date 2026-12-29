using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
            Ui.Run(() => Nav.LoadPage(pnlMain, new AdminHomePage()));
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new AdminHomePage()));
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new AdminManagementPage()));
        }

        private void btnFaculty_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new FacultyManagementPage()));
        }

        private void btnStudent_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new StudentManagementPage()));
        }

        private void btnDepartment_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new DepartmentCoursePage()));
        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new SchedulePage()));
        }

        private void btnFees_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new FeesPage()));
        }

        private void btnSalary_Click(object sender, EventArgs e)
        {
            Ui.Run(() => Nav.LoadPage(pnlMain, new SalaryPage()));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.UserId = 0;
            Session.Name = "";
            Nav.Go(this, new LoginForm());
        }
    }
}
