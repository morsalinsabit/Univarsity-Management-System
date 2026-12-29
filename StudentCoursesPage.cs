using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class StudentCoursesPage : Form
    {
        private Functions con;
        private int key = 0;

        public StudentCoursesPage()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            txtCourseID.ReadOnly = true;
            try
            {
                Ui.FillCombo(cmbDepartmentName, "SELECT DepartmentName FROM Departments");
                Ui.FillCombo(cmbFacultyID, "SELECT FacultyID FROM Faculty");
                showCourses();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
            if (Ui.Setting("StudentCanEdit").ToLower() == "false")
            {
                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        private void showCourses(string search = "")
        {
            string Query = "SELECT CourseID, CourseName, DepartmentName, Semester, FacultyName, FacultyID, CreditHours FROM Courses";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), CourseID) LIKE @q OR CONVERT(NVARCHAR(500), CourseName) LIKE @q OR CONVERT(NVARCHAR(500), DepartmentName) LIKE @q OR CONVERT(NVARCHAR(500), Semester) LIKE @q OR CONVERT(NVARCHAR(500), FacultyName) LIKE @q OR CONVERT(NVARCHAR(500), FacultyID) LIKE @q OR CONVERT(NVARCHAR(500), CreditHours) LIKE @q)");
                parameters.Add("@q", "%" + search.Trim() + "%");
            }
            if (where.Count > 0) Query += " WHERE " + string.Join(" AND ", where);
            dgvData.DataSource = con.GetData(Query, parameters);
            dgvData.ClearSelection();
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvData.Rows[e.RowIndex];
            key = Convert.ToInt32(row.Cells["CourseID"].Value);
            txtCourseID.Text = key.ToString();
            txtCourseName.Text = row.Cells["CourseName"].Value.ToString();
            Ui.SetCombo(cmbDepartmentName, row.Cells["DepartmentName"].Value);
            Ui.SetCombo(cmbSemester, row.Cells["Semester"].Value);
            txtFacultyName.Text = row.Cells["FacultyName"].Value.ToString();
            Ui.SetCombo(cmbFacultyID, row.Cells["FacultyID"].Value);
            txtCreditHours.Text = row.Cells["CreditHours"].Value.ToString();
        }

        private bool validationInputs(bool adding)
        {
            if (txtCourseName.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter CourseName.");
                return false;
            }
            if (cmbFacultyID.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter FacultyID.");
                return false;
            }
            if (!int.TryParse(cmbFacultyID.Text.Trim(), out int FacultyIDValue))
            {
                Ui.Warn("FacultyID must be a whole number.");
                return false;
            }
            if (txtCreditHours.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter CreditHours.");
                return false;
            }
            if (!int.TryParse(txtCreditHours.Text.Trim(), out int CreditHoursValue))
            {
                Ui.Warn("CreditHours must be a whole number.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validationInputs(true)) return;

                string Query = "INSERT INTO Courses (CourseName, DepartmentName, Semester, FacultyName, FacultyID, CreditHours) VALUES (@CourseName, @DepartmentName, @Semester, @FacultyName, @FacultyID, @CreditHours)";
                var parameters = new Dictionary<string, object>
                {
                    { "@CourseName", txtCourseName.Text.Trim() == "" ? null : txtCourseName.Text.Trim() },
                    { "@DepartmentName", cmbDepartmentName.Text.Trim() == "" ? null : cmbDepartmentName.Text.Trim() },
                    { "@Semester", cmbSemester.Text.Trim() == "" ? null : cmbSemester.Text.Trim() },
                    { "@FacultyName", txtFacultyName.Text.Trim() == "" ? null : txtFacultyName.Text.Trim() },
                    { "@FacultyID", int.Parse(cmbFacultyID.Text.Trim()) },
                    { "@CreditHours", int.Parse(txtCreditHours.Text.Trim()) }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showCourses();
                    ClearFields();
                    Ui.Info("Record added successfully");
                }
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (key == 0)
                {
                    Ui.Warn("Select a row from the table first.");
                    return;
                }
                if (!validationInputs(false)) return;

                string Query = "UPDATE Courses SET CourseName = @CourseName, DepartmentName = @DepartmentName, Semester = @Semester, FacultyName = @FacultyName, FacultyID = @FacultyID, CreditHours = @CreditHours";
                var parameters = new Dictionary<string, object>
                {
                    { "@CourseName", txtCourseName.Text.Trim() == "" ? null : txtCourseName.Text.Trim() },
                    { "@DepartmentName", cmbDepartmentName.Text.Trim() == "" ? null : cmbDepartmentName.Text.Trim() },
                    { "@Semester", cmbSemester.Text.Trim() == "" ? null : cmbSemester.Text.Trim() },
                    { "@FacultyName", txtFacultyName.Text.Trim() == "" ? null : txtFacultyName.Text.Trim() },
                    { "@FacultyID", int.Parse(cmbFacultyID.Text.Trim()) },
                    { "@CreditHours", int.Parse(txtCreditHours.Text.Trim()) }
                };
                Query += " WHERE CourseID = @ID";
                parameters.Add("@ID", key);
                if (con.setData(Query, parameters) > 0)
                {
                    showCourses();
                    ClearFields();
                    Ui.Info("Record updated successfully");
                }
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (key == 0)
                {
                    Ui.Warn("Select a row from the table first.");
                    return;
                }
                if (MessageBox.Show("Delete the selected record? Grades, exams and materials of this course will also be deleted.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                string Query = "DELETE FROM Courses WHERE CourseID = @ID";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key }
                };
                con.setData(Query, parameters);
                showCourses();
                ClearFields();
                Ui.Info("Record deleted successfully");
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void ClearFields()
        {
            key = 0;
            txtCourseID.Text = "";
            txtCourseName.Text = "";
            cmbDepartmentName.SelectedIndex = -1;
            cmbSemester.SelectedIndex = -1;
            txtFacultyName.Text = "";
            cmbFacultyID.SelectedIndex = -1;
            txtCreditHours.Text = "";
            dgvData.ClearSelection();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                showCourses();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                showCourses(txtSearch.Text);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }
    }
}
