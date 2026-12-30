using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class GradePage : Form
    {
        private Functions con;
        private int key = 0;

        public GradePage()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            txtGradeID.ReadOnly = true;
            cmbStudentID.Enabled = false;
            try
            {
                Ui.FillCombo(cmbStudentID, "SELECT StudentID FROM Students");
                Ui.FillCombo(cmbCourseID, "SELECT CourseID FROM Courses");
                showGrades();
                ClearFields();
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
                btnCalculate.Enabled = false;
            }
        }

        private void showGrades(string search = "")
        {
            string Query = "SELECT GradeID, StudentID, MarksObtained, CourseID, Grade, TotalMarks FROM Grades";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            where.Add("StudentID = @owner");
            parameters.Add("@owner", Session.UserId);
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), GradeID) LIKE @q OR CONVERT(NVARCHAR(500), StudentID) LIKE @q OR CONVERT(NVARCHAR(500), MarksObtained) LIKE @q OR CONVERT(NVARCHAR(500), CourseID) LIKE @q OR CONVERT(NVARCHAR(500), Grade) LIKE @q OR CONVERT(NVARCHAR(500), TotalMarks) LIKE @q)");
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
            key = Convert.ToInt32(row.Cells["GradeID"].Value);
            txtGradeID.Text = key.ToString();
            Ui.SetCombo(cmbStudentID, row.Cells["StudentID"].Value);
            txtMarksObtained.Text = row.Cells["MarksObtained"].Value.ToString();
            Ui.SetCombo(cmbCourseID, row.Cells["CourseID"].Value);
            Ui.SetCombo(cmbGrade, row.Cells["Grade"].Value);
            txtTotalMarks.Text = row.Cells["TotalMarks"].Value.ToString();
        }

        private bool validationInputs(bool adding)
        {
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
            if (txtMarksObtained.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter MarksObtained.");
                return false;
            }
            if (!decimal.TryParse(txtMarksObtained.Text.Trim(), out decimal MarksObtainedValue) || MarksObtainedValue < 0)
            {
                Ui.Warn("MarksObtained must be a positive number.");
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
            if (txtTotalMarks.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter TotalMarks.");
                return false;
            }
            if (!decimal.TryParse(txtTotalMarks.Text.Trim(), out decimal TotalMarksValue) || TotalMarksValue < 0)
            {
                Ui.Warn("TotalMarks must be a positive number.");
                return false;
            }
            if (decimal.Parse(txtTotalMarks.Text) <= 0 || decimal.Parse(txtMarksObtained.Text) > decimal.Parse(txtTotalMarks.Text))
            {
                Ui.Warn("Marks cannot be more than total marks.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validationInputs(true)) return;

                string Query = "INSERT INTO Grades (StudentID, MarksObtained, CourseID, Grade, TotalMarks) VALUES (@StudentID, @MarksObtained, @CourseID, @Grade, @TotalMarks)";
                var parameters = new Dictionary<string, object>
                {
                    { "@StudentID", int.Parse(cmbStudentID.Text.Trim()) },
                    { "@MarksObtained", decimal.Parse(txtMarksObtained.Text.Trim()) },
                    { "@CourseID", int.Parse(cmbCourseID.Text.Trim()) },
                    { "@Grade", cmbGrade.Text.Trim() == "" ? null : cmbGrade.Text.Trim() },
                    { "@TotalMarks", decimal.Parse(txtTotalMarks.Text.Trim()) }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showGrades();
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

                string Query = "UPDATE Grades SET StudentID = @StudentID, MarksObtained = @MarksObtained, CourseID = @CourseID, Grade = @Grade, TotalMarks = @TotalMarks";
                var parameters = new Dictionary<string, object>
                {
                    { "@StudentID", int.Parse(cmbStudentID.Text.Trim()) },
                    { "@MarksObtained", decimal.Parse(txtMarksObtained.Text.Trim()) },
                    { "@CourseID", int.Parse(cmbCourseID.Text.Trim()) },
                    { "@Grade", cmbGrade.Text.Trim() == "" ? null : cmbGrade.Text.Trim() },
                    { "@TotalMarks", decimal.Parse(txtTotalMarks.Text.Trim()) }
                };
                Query += " WHERE GradeID = @ID AND StudentID = @me";
                parameters.Add("@ID", key);
                parameters.Add("@me", Session.UserId);
                if (con.setData(Query, parameters) > 0)
                {
                    showGrades();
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

                string Query = "DELETE FROM Grades WHERE GradeID = @ID AND StudentID = @me";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key },
                    { "@me", Session.UserId }
                };
                con.setData(Query, parameters);
                showGrades();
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
            txtGradeID.Text = "";
            cmbStudentID.Text = Session.UserId.ToString();
            txtMarksObtained.Text = "";
            cmbCourseID.SelectedIndex = -1;
            cmbGrade.SelectedIndex = -1;
            txtTotalMarks.Text = "";
            dgvData.ClearSelection();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                showGrades();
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
                showGrades(txtSearch.Text);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal marks, total;
            if (!decimal.TryParse(txtMarksObtained.Text, out marks) || !decimal.TryParse(txtTotalMarks.Text, out total) || total <= 0 || marks < 0 || marks > total)
            {
                Ui.Warn("Enter valid marks and total marks.");
                return;
            }
            decimal percent = marks * 100 / total;
            cmbGrade.Text = percent >= 90 ? "A+" : percent >= 85 ? "A" : percent >= 80 ? "B+" : percent >= 75 ? "B" :
                            percent >= 70 ? "C+" : percent >= 65 ? "C" : percent >= 60 ? "D+" : percent >= 50 ? "D" : "F";
        }
    }
}
