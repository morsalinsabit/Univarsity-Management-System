using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class DepartmentCoursePage : Form
    {
        private Functions con;

        public DepartmentCoursePage()
        {
            InitializeComponent();
            con = new Functions();
            dgvCourses.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgvCourses.Rows[e.RowIndex];
                courseId = Convert.ToInt32(row.Cells["CourseID"].Value);
                txtCourse.Text = row.Cells["CourseName"].Value.ToString();
                txtDepartment.Text = row.Cells["DepartmentName"].Value.ToString();
                cmbFaculty.Text = row.Cells["FacultyName"].Value.ToString();
                if (cmbFaculty.Text != row.Cells["FacultyName"].Value.ToString()) cmbFaculty.SelectedIndex = -1;
                department = "";
            };
            dgvDepartments.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                department = dgvDepartments.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtDepartment.Text = department;
                txtCourse.Text = "";
                courseId = 0;
            };
            Ui.Run(() =>
            {
                Ui.FillCombo(cmbFaculty, "SELECT Name FROM Faculty");
                LoadGrids("");
            });
        }

        private int courseId;
        private string department = "";

        private void LoadGrids(string search)
        {
            var q = "%" + search.Trim() + "%";
            var parameters = new Dictionary<string, object> { { "@q", q } };
            string courseQuery = "SELECT CourseID, CourseName, DepartmentName, ISNULL(FacultyName, (SELECT Name FROM Faculty f WHERE f.FacultyID = Courses.FacultyID)) AS FacultyName FROM Courses " +
                "WHERE CourseName LIKE @q OR DepartmentName LIKE @q OR FacultyName LIKE @q OR @q = '%%'";
            dgvCourses.DataSource = con.GetData(courseQuery, parameters);
            dgvDepartments.DataSource = con.GetData("SELECT DepartmentName FROM Departments WHERE DepartmentName LIKE @q", parameters);
            dgvCourses.ClearSelection();
            dgvDepartments.ClearSelection();
        }

        private void ResetInputs()
        {
            courseId = 0;
            department = "";
            txtDepartment.Text = "";
            txtCourse.Text = "";
            cmbFaculty.SelectedIndex = -1;
            LoadGrids("");
        }

        private object FacultyId()
        {
            if (cmbFaculty.Text.Length == 0) return null;
            var parameters = new Dictionary<string, object> { { "@Name", cmbFaculty.Text } };
            var dt = con.GetData("SELECT TOP 1 FacultyID FROM Faculty WHERE Name = @Name", parameters);
            return dt.Rows.Count == 0 ? null : dt.Rows[0][0];
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Ui.Run(() => LoadGrids(txtSearch.Text));
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtDepartment.Text.Trim().Length == 0) { Ui.Warn("Please enter a Department."); return; }
            Ui.Run(() =>
            {
                var d = txtDepartment.Text.Trim();
                con.setData("IF NOT EXISTS (SELECT 1 FROM Departments WHERE DepartmentName = @d) INSERT INTO Departments VALUES (@d)",
                    new Dictionary<string, object> { { "@d", d } });
                if (txtCourse.Text.Trim().Length > 0)
                {
                    var parameters = new Dictionary<string, object>
                    {
                        { "@CourseName", txtCourse.Text.Trim() },
                        { "@DepartmentName", d },
                        { "@FacultyName", cmbFaculty.Text },
                        { "@FacultyID", FacultyId() }
                    };
                    con.setData("INSERT INTO Courses (CourseName, DepartmentName, FacultyName, FacultyID) VALUES (@CourseName, @DepartmentName, @FacultyName, @FacultyID)", parameters);
                }
                ResetInputs();
            });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (courseId == 0 && department.Length == 0) { Ui.Warn("Select a course or department first."); return; }
            if (MessageBox.Show(courseId != 0 ? "Delete this course? Its grades, exams and materials will also be deleted." : "Delete this department?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Ui.Run(() =>
            {
                if (courseId != 0)
                    con.setData("DELETE FROM Courses WHERE CourseID = @ID", new Dictionary<string, object> { { "@ID", courseId } });
                else
                    con.setData("DELETE FROM Departments WHERE DepartmentName = @d", new Dictionary<string, object> { { "@d", department } });
                ResetInputs();
            });
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (courseId == 0 || txtCourse.Text.Trim().Length == 0) { Ui.Warn("Select a course first."); return; }
            Ui.Run(() =>
            {
                string Query = "UPDATE Courses SET CourseName = @CourseName, DepartmentName = @DepartmentName, FacultyName = @FacultyName, FacultyID = @FacultyID WHERE CourseID = @ID";
                var parameters = new Dictionary<string, object>
                {
                    { "@CourseName", txtCourse.Text.Trim() },
                    { "@DepartmentName", txtDepartment.Text.Trim() },
                    { "@FacultyName", cmbFaculty.Text },
                    { "@FacultyID", FacultyId() },
                    { "@ID", courseId }
                };
                con.setData(Query, parameters);
                ResetInputs();
            });
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            Ui.Run(ResetInputs);
        }
    }
}
