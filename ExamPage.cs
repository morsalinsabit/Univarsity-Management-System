using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class ExamPage : Form
    {
        private Functions con;
        private int key = 0;

        public ExamPage()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            txtExamID.ReadOnly = true;
            try
            {
                Ui.FillCombo(cmbCourseID, "SELECT CourseID FROM Courses");
                showExams();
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

        private void showExams(string search = "")
        {
            string Query = "SELECT ExamID, ExamName, ExamDate, StartTime, CourseID, ExamType, Semester, EndTime FROM Exams";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), ExamID) LIKE @q OR CONVERT(NVARCHAR(500), ExamName) LIKE @q OR CONVERT(NVARCHAR(500), ExamDate) LIKE @q OR CONVERT(NVARCHAR(500), StartTime) LIKE @q OR CONVERT(NVARCHAR(500), CourseID) LIKE @q OR CONVERT(NVARCHAR(500), ExamType) LIKE @q OR CONVERT(NVARCHAR(500), Semester) LIKE @q OR CONVERT(NVARCHAR(500), EndTime) LIKE @q)");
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
            key = Convert.ToInt32(row.Cells["ExamID"].Value);
            txtExamID.Text = key.ToString();
            Ui.SetCombo(cmbExamName, row.Cells["ExamName"].Value);
            dtpExamDate.Value = row.Cells["ExamDate"].Value == DBNull.Value ? DateTime.Today : (DateTime)row.Cells["ExamDate"].Value;
            txtStartTime.Text = row.Cells["StartTime"].Value.ToString();
            Ui.SetCombo(cmbCourseID, row.Cells["CourseID"].Value);
            Ui.SetCombo(cmbExamType, row.Cells["ExamType"].Value);
            Ui.SetCombo(cmbSemester, row.Cells["Semester"].Value);
            txtEndTime.Text = row.Cells["EndTime"].Value.ToString();
        }

        private bool validationInputs(bool adding)
        {
            if (cmbExamName.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter ExamName.");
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

                string Query = "INSERT INTO Exams (ExamName, ExamDate, StartTime, CourseID, ExamType, Semester, EndTime) VALUES (@ExamName, @ExamDate, @StartTime, @CourseID, @ExamType, @Semester, @EndTime)";
                var parameters = new Dictionary<string, object>
                {
                    { "@ExamName", cmbExamName.Text.Trim() == "" ? null : cmbExamName.Text.Trim() },
                    { "@ExamDate", dtpExamDate.Value.Date },
                    { "@StartTime", txtStartTime.Text.Trim() == "" ? null : txtStartTime.Text.Trim() },
                    { "@CourseID", int.Parse(cmbCourseID.Text.Trim()) },
                    { "@ExamType", cmbExamType.Text.Trim() == "" ? null : cmbExamType.Text.Trim() },
                    { "@Semester", cmbSemester.Text.Trim() == "" ? null : cmbSemester.Text.Trim() },
                    { "@EndTime", txtEndTime.Text.Trim() == "" ? null : txtEndTime.Text.Trim() }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showExams();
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

                string Query = "UPDATE Exams SET ExamName = @ExamName, ExamDate = @ExamDate, StartTime = @StartTime, CourseID = @CourseID, ExamType = @ExamType, Semester = @Semester, EndTime = @EndTime";
                var parameters = new Dictionary<string, object>
                {
                    { "@ExamName", cmbExamName.Text.Trim() == "" ? null : cmbExamName.Text.Trim() },
                    { "@ExamDate", dtpExamDate.Value.Date },
                    { "@StartTime", txtStartTime.Text.Trim() == "" ? null : txtStartTime.Text.Trim() },
                    { "@CourseID", int.Parse(cmbCourseID.Text.Trim()) },
                    { "@ExamType", cmbExamType.Text.Trim() == "" ? null : cmbExamType.Text.Trim() },
                    { "@Semester", cmbSemester.Text.Trim() == "" ? null : cmbSemester.Text.Trim() },
                    { "@EndTime", txtEndTime.Text.Trim() == "" ? null : txtEndTime.Text.Trim() }
                };
                Query += " WHERE ExamID = @ID";
                parameters.Add("@ID", key);
                if (con.setData(Query, parameters) > 0)
                {
                    showExams();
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

                string Query = "DELETE FROM Exams WHERE ExamID = @ID";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key }
                };
                con.setData(Query, parameters);
                showExams();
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
            txtExamID.Text = "";
            cmbExamName.SelectedIndex = -1;
            dtpExamDate.Value = DateTime.Today;
            txtStartTime.Text = "";
            cmbCourseID.SelectedIndex = -1;
            cmbExamType.SelectedIndex = -1;
            cmbSemester.SelectedIndex = -1;
            txtEndTime.Text = "";
            dgvData.ClearSelection();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                showExams();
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
                showExams(txtSearch.Text);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }
    }
}
