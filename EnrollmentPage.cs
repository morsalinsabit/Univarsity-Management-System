using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class EnrollmentPage : Form
    {
        private Functions con;
        private int key = 0;

        public EnrollmentPage()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            txtEnrollmentID.ReadOnly = true;
            cmbStudentID.Enabled = false;
            try
            {
                Ui.FillCombo(cmbStudentID, "SELECT StudentID FROM Students");
                showEnrollments();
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
                btnNew.Enabled = false;
            }
        }

        private void showEnrollments(string search = "")
        {
            string Query = "SELECT EnrollmentID, StudentName, EnrollDate, StudentID, Section FROM Enrollments";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            where.Add("StudentID = @owner");
            parameters.Add("@owner", Session.UserId);
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), EnrollmentID) LIKE @q OR CONVERT(NVARCHAR(500), StudentName) LIKE @q OR CONVERT(NVARCHAR(500), EnrollDate) LIKE @q OR CONVERT(NVARCHAR(500), StudentID) LIKE @q OR CONVERT(NVARCHAR(500), Section) LIKE @q)");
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
            key = Convert.ToInt32(row.Cells["EnrollmentID"].Value);
            txtEnrollmentID.Text = key.ToString();
            txtStudentName.Text = row.Cells["StudentName"].Value.ToString();
            dtpEnrollDate.Value = row.Cells["EnrollDate"].Value == DBNull.Value ? DateTime.Today : (DateTime)row.Cells["EnrollDate"].Value;
            Ui.SetCombo(cmbStudentID, row.Cells["StudentID"].Value);
            txtSection.Text = row.Cells["Section"].Value.ToString();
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
            if (txtSection.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter Section.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validationInputs(true)) return;

                string Query = "INSERT INTO Enrollments (StudentName, EnrollDate, StudentID, Section) VALUES (@StudentName, @EnrollDate, @StudentID, @Section)";
                var parameters = new Dictionary<string, object>
                {
                    { "@StudentName", txtStudentName.Text.Trim() == "" ? null : txtStudentName.Text.Trim() },
                    { "@EnrollDate", dtpEnrollDate.Value.Date },
                    { "@StudentID", int.Parse(cmbStudentID.Text.Trim()) },
                    { "@Section", txtSection.Text.Trim() == "" ? null : txtSection.Text.Trim() }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showEnrollments();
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

                string Query = "UPDATE Enrollments SET StudentName = @StudentName, EnrollDate = @EnrollDate, StudentID = @StudentID, Section = @Section";
                var parameters = new Dictionary<string, object>
                {
                    { "@StudentName", txtStudentName.Text.Trim() == "" ? null : txtStudentName.Text.Trim() },
                    { "@EnrollDate", dtpEnrollDate.Value.Date },
                    { "@StudentID", int.Parse(cmbStudentID.Text.Trim()) },
                    { "@Section", txtSection.Text.Trim() == "" ? null : txtSection.Text.Trim() }
                };
                Query += " WHERE EnrollmentID = @ID AND StudentID = @me";
                parameters.Add("@ID", key);
                parameters.Add("@me", Session.UserId);
                if (con.setData(Query, parameters) > 0)
                {
                    showEnrollments();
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

                string Query = "DELETE FROM Enrollments WHERE EnrollmentID = @ID AND StudentID = @me";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key },
                    { "@me", Session.UserId }
                };
                con.setData(Query, parameters);
                showEnrollments();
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
            txtEnrollmentID.Text = "";
            txtStudentName.Text = "";
            dtpEnrollDate.Value = DateTime.Today;
            cmbStudentID.Text = Session.UserId.ToString();
            txtSection.Text = "";
            dgvData.ClearSelection();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                showEnrollments();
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
                showEnrollments(txtSearch.Text);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            txtStudentName.Text = Session.Name;
        }
    }
}
