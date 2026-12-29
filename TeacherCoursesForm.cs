using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class TeacherCoursesForm : Form
    {
        private Functions con;
        private int key = 0;

        public TeacherCoursesForm()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            txtCourseID.ReadOnly = true;
            try
            {
                showCourses();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void showCourses(string search = "")
        {
            string Query = "SELECT CourseID, CourseName, Section, Schedule FROM Courses";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            where.Add("FacultyID = @owner");
            parameters.Add("@owner", Session.UserId);
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), CourseID) LIKE @q OR CONVERT(NVARCHAR(500), CourseName) LIKE @q OR CONVERT(NVARCHAR(500), Section) LIKE @q OR CONVERT(NVARCHAR(500), Schedule) LIKE @q)");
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
            txtSection.Text = row.Cells["Section"].Value.ToString();
            txtSchedule.Text = row.Cells["Schedule"].Value.ToString();
        }

        private bool validationInputs(bool adding)
        {
            if (txtCourseName.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter CourseName.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validationInputs(true)) return;

                string Query = "INSERT INTO Courses (CourseName, Section, Schedule, FacultyID, FacultyName) VALUES (@CourseName, @Section, @Schedule, @FacultyID, @FacultyName)";
                var parameters = new Dictionary<string, object>
                {
                    { "@CourseName", txtCourseName.Text.Trim() == "" ? null : txtCourseName.Text.Trim() },
                    { "@Section", txtSection.Text.Trim() == "" ? null : txtSection.Text.Trim() },
                    { "@Schedule", txtSchedule.Text.Trim() == "" ? null : txtSchedule.Text.Trim() },
                    { "@FacultyID", Session.UserId },
                    { "@FacultyName", Session.Name }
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

                string Query = "UPDATE Courses SET CourseName = @CourseName, Section = @Section, Schedule = @Schedule, FacultyID = @FacultyID";
                var parameters = new Dictionary<string, object>
                {
                    { "@CourseName", txtCourseName.Text.Trim() == "" ? null : txtCourseName.Text.Trim() },
                    { "@Section", txtSection.Text.Trim() == "" ? null : txtSection.Text.Trim() },
                    { "@Schedule", txtSchedule.Text.Trim() == "" ? null : txtSchedule.Text.Trim() },
                    { "@FacultyID", Session.UserId }
                };
                Query += " WHERE CourseID = @ID AND FacultyID = @me";
                parameters.Add("@ID", key);
                parameters.Add("@me", Session.UserId);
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

                string Query = "DELETE FROM Courses WHERE CourseID = @ID AND FacultyID = @me";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key },
                    { "@me", Session.UserId }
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
            txtSection.Text = "";
            txtSchedule.Text = "";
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new TeacherDashboard());
        }
    }
}
