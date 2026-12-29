using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class AttendanceForm : Form
    {
        private Functions con;
        private int key = 0;

        public AttendanceForm()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            try
            {
                Ui.FillCombo(cmbStudentName, "SELECT Name FROM Students");
                showAttendance();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void showAttendance(string search = "")
        {
            string Query = "SELECT AttendanceID, Course, Section, ClassDate, StudentName, Status FROM Attendance";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            where.Add("FacultyID = @owner");
            parameters.Add("@owner", Session.UserId);
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), AttendanceID) LIKE @q OR CONVERT(NVARCHAR(500), Course) LIKE @q OR CONVERT(NVARCHAR(500), Section) LIKE @q OR CONVERT(NVARCHAR(500), ClassDate) LIKE @q OR CONVERT(NVARCHAR(500), StudentName) LIKE @q OR CONVERT(NVARCHAR(500), Status) LIKE @q)");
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
            key = Convert.ToInt32(row.Cells["AttendanceID"].Value);
            txtCourse.Text = row.Cells["Course"].Value.ToString();
            txtSection.Text = row.Cells["Section"].Value.ToString();
            dtpClassDate.Value = row.Cells["ClassDate"].Value == DBNull.Value ? DateTime.Today : (DateTime)row.Cells["ClassDate"].Value;
            Ui.SetCombo(cmbStudentName, row.Cells["StudentName"].Value);
            Ui.SetCombo(cmbStatus, row.Cells["Status"].Value);
        }

        private bool validationInputs(bool adding)
        {
            if (txtCourse.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter Course.");
                return false;
            }
            if (cmbStudentName.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter StudentName.");
                return false;
            }
            if (cmbStatus.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter Status.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validationInputs(true)) return;

                string Query = "INSERT INTO Attendance (Course, Section, ClassDate, StudentName, Status, FacultyID) VALUES (@Course, @Section, @ClassDate, @StudentName, @Status, @FacultyID)";
                var parameters = new Dictionary<string, object>
                {
                    { "@Course", txtCourse.Text.Trim() == "" ? null : txtCourse.Text.Trim() },
                    { "@Section", txtSection.Text.Trim() == "" ? null : txtSection.Text.Trim() },
                    { "@ClassDate", dtpClassDate.Value.Date },
                    { "@StudentName", cmbStudentName.Text.Trim() == "" ? null : cmbStudentName.Text.Trim() },
                    { "@Status", cmbStatus.Text.Trim() == "" ? null : cmbStatus.Text.Trim() },
                    { "@FacultyID", Session.UserId }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showAttendance();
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

                string Query = "UPDATE Attendance SET Course = @Course, Section = @Section, ClassDate = @ClassDate, StudentName = @StudentName, Status = @Status, FacultyID = @FacultyID";
                var parameters = new Dictionary<string, object>
                {
                    { "@Course", txtCourse.Text.Trim() == "" ? null : txtCourse.Text.Trim() },
                    { "@Section", txtSection.Text.Trim() == "" ? null : txtSection.Text.Trim() },
                    { "@ClassDate", dtpClassDate.Value.Date },
                    { "@StudentName", cmbStudentName.Text.Trim() == "" ? null : cmbStudentName.Text.Trim() },
                    { "@Status", cmbStatus.Text.Trim() == "" ? null : cmbStatus.Text.Trim() },
                    { "@FacultyID", Session.UserId }
                };
                Query += " WHERE AttendanceID = @ID AND FacultyID = @me";
                parameters.Add("@ID", key);
                parameters.Add("@me", Session.UserId);
                if (con.setData(Query, parameters) > 0)
                {
                    showAttendance();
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

                string Query = "DELETE FROM Attendance WHERE AttendanceID = @ID AND FacultyID = @me";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key },
                    { "@me", Session.UserId }
                };
                con.setData(Query, parameters);
                showAttendance();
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
            txtCourse.Text = "";
            txtSection.Text = "";
            dtpClassDate.Value = DateTime.Today;
            cmbStudentName.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            dgvData.ClearSelection();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                showAttendance();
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
                showAttendance(txtSearch.Text);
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

        private void AttendanceForm_Load(object sender, EventArgs e)
        {

        }
    }
}
