using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class StudentReportForm : Form
    {
        private Functions con;
        private int key = 0;

        public StudentReportForm()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            try
            {
                Ui.FillCombo(cmbStudentID, "SELECT StudentID FROM Students");
                Ui.FillCombo(cmbCourseID, "SELECT CourseID FROM Courses");
                showReports();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void showReports(string search = "")
        {
            string Query = "SELECT ReportID, StudentName, StudentID, AssignmentMarks, CourseName, CourseID, Section, ExamGrade FROM Reports";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            where.Add("FacultyID = @owner");
            parameters.Add("@owner", Session.UserId);
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), ReportID) LIKE @q OR CONVERT(NVARCHAR(500), StudentName) LIKE @q OR CONVERT(NVARCHAR(500), StudentID) LIKE @q OR CONVERT(NVARCHAR(500), AssignmentMarks) LIKE @q OR CONVERT(NVARCHAR(500), CourseName) LIKE @q OR CONVERT(NVARCHAR(500), CourseID) LIKE @q OR CONVERT(NVARCHAR(500), Section) LIKE @q OR CONVERT(NVARCHAR(500), ExamGrade) LIKE @q)");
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
            key = Convert.ToInt32(row.Cells["ReportID"].Value);
            txtStudentName.Text = row.Cells["StudentName"].Value.ToString();
            Ui.SetCombo(cmbStudentID, row.Cells["StudentID"].Value);
            txtAssignmentMarks.Text = row.Cells["AssignmentMarks"].Value.ToString();
            txtCourseName.Text = row.Cells["CourseName"].Value.ToString();
            Ui.SetCombo(cmbCourseID, row.Cells["CourseID"].Value);
            txtSection.Text = row.Cells["Section"].Value.ToString();
            txtExamGrade.Text = row.Cells["ExamGrade"].Value.ToString();
        }

        private bool validationInputs(bool adding)
        {
            if (txtStudentName.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter StudentName.");
                return false;
            }
            if (cmbStudentID.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter StudentID.");
                return false;
            }
            if (!int.TryParse(cmbStudentID.Text.Trim(), out int StudentIDValue))
            {
                Ui.Warn("StudentID must be a whole number.");
                return false;
            }
            if (txtAssignmentMarks.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter AssignmentMarks.");
                return false;
            }
            if (!decimal.TryParse(txtAssignmentMarks.Text.Trim(), out decimal AssignmentMarksValue) || AssignmentMarksValue < 0)
            {
                Ui.Warn("AssignmentMarks must be a positive number.");
                return false;
            }
            if (cmbCourseID.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter CourseID.");
                return false;
            }
            if (!int.TryParse(cmbCourseID.Text.Trim(), out int CourseIDValue))
            {
                Ui.Warn("CourseID must be a whole number.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validationInputs(true)) return;

                string Query = "INSERT INTO Reports (StudentName, StudentID, AssignmentMarks, CourseName, CourseID, Section, ExamGrade, FacultyID) VALUES (@StudentName, @StudentID, @AssignmentMarks, @CourseName, @CourseID, @Section, @ExamGrade, @FacultyID)";
                var parameters = new Dictionary<string, object>
                {
                    { "@StudentName", txtStudentName.Text.Trim() == "" ? null : txtStudentName.Text.Trim() },
                    { "@StudentID", int.Parse(cmbStudentID.Text.Trim()) },
                    { "@AssignmentMarks", decimal.Parse(txtAssignmentMarks.Text.Trim()) },
                    { "@CourseName", txtCourseName.Text.Trim() == "" ? null : txtCourseName.Text.Trim() },
                    { "@CourseID", int.Parse(cmbCourseID.Text.Trim()) },
                    { "@Section", txtSection.Text.Trim() == "" ? null : txtSection.Text.Trim() },
                    { "@ExamGrade", txtExamGrade.Text.Trim() == "" ? null : txtExamGrade.Text.Trim() },
                    { "@FacultyID", Session.UserId }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showReports();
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

                string Query = "UPDATE Reports SET StudentName = @StudentName, StudentID = @StudentID, AssignmentMarks = @AssignmentMarks, CourseName = @CourseName, CourseID = @CourseID, Section = @Section, ExamGrade = @ExamGrade, FacultyID = @FacultyID";
                var parameters = new Dictionary<string, object>
                {
                    { "@StudentName", txtStudentName.Text.Trim() == "" ? null : txtStudentName.Text.Trim() },
                    { "@StudentID", int.Parse(cmbStudentID.Text.Trim()) },
                    { "@AssignmentMarks", decimal.Parse(txtAssignmentMarks.Text.Trim()) },
                    { "@CourseName", txtCourseName.Text.Trim() == "" ? null : txtCourseName.Text.Trim() },
                    { "@CourseID", int.Parse(cmbCourseID.Text.Trim()) },
                    { "@Section", txtSection.Text.Trim() == "" ? null : txtSection.Text.Trim() },
                    { "@ExamGrade", txtExamGrade.Text.Trim() == "" ? null : txtExamGrade.Text.Trim() },
                    { "@FacultyID", Session.UserId }
                };
                Query += " WHERE ReportID = @ID AND FacultyID = @me";
                parameters.Add("@ID", key);
                parameters.Add("@me", Session.UserId);
                if (con.setData(Query, parameters) > 0)
                {
                    showReports();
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
                if (MessageBox.Show("Delete the selected record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                string Query = "DELETE FROM Reports WHERE ReportID = @ID AND FacultyID = @me";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key },
                    { "@me", Session.UserId }
                };
                con.setData(Query, parameters);
                showReports();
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
            txtStudentName.Text = "";
            cmbStudentID.SelectedIndex = -1;
            txtAssignmentMarks.Text = "";
            txtCourseName.Text = "";
            cmbCourseID.SelectedIndex = -1;
            txtSection.Text = "";
            txtExamGrade.Text = "";
            dgvData.ClearSelection();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                showReports();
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
                showReports(txtSearch.Text);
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
