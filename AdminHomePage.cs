using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class AdminHomePage : Form
    {
        private Functions con;

        public AdminHomePage()
        {
            InitializeComponent();
            con = new Functions();
            lblTitle.Text = Ui.Setting("UniversityName");
            Ui.Run(() =>
            {
                lblStudents.Text = "STUDENTS\n" + con.GetData("SELECT COUNT(*) FROM Students").Rows[0][0];
                lblFaculty.Text = "FACULTY\n" + con.GetData("SELECT COUNT(*) FROM Faculty").Rows[0][0];
                lblDepartments.Text = "DEPARTMENTS\n" + con.GetData("SELECT COUNT(*) FROM Departments").Rows[0][0];
                lblCourses.Text = "COURSES\n" + con.GetData("SELECT COUNT(*) FROM Courses").Rows[0][0];
                lblFees.Text = "FEES COLLECTED\n" + con.GetData("SELECT ISNULL(SUM(PaidAmount), 0) FROM Fees").Rows[0][0];
                lblSalaries.Text = "SALARIES PAID\n" + con.GetData("SELECT ISNULL(SUM(PaidAmount), 0) FROM Salaries").Rows[0][0];
            });
        }
    }
}
