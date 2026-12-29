using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class CommunicationPage : Form
    {
        private Functions con;
        private int key = 0;

        public CommunicationPage()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            cmbStudentID.Enabled = false;
            try
            {
                Ui.FillCombo(cmbStudentID, "SELECT StudentID FROM Students");
                Ui.FillCombo(cmbFacultyID, "SELECT FacultyID FROM Faculty");
                showMessages();
                cmbFacultyID.SelectedIndexChanged += FacultyChanged;
                ClearFields();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
            if (Ui.Setting("StudentCanEdit").ToLower() == "false")
            {
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        private void showMessages(string search = "")
        {
            string Query = "SELECT MessageID, StudentID, StudentName, StudentEmail, MessageContent, DateStamp, FacultyID, FacultyName, FacultyEmail, Status FROM Messages";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            where.Add("StudentID = @owner");
            parameters.Add("@owner", Session.UserId);
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), MessageID) LIKE @q OR CONVERT(NVARCHAR(500), StudentID) LIKE @q OR CONVERT(NVARCHAR(500), StudentName) LIKE @q OR CONVERT(NVARCHAR(500), StudentEmail) LIKE @q OR CONVERT(NVARCHAR(500), MessageContent) LIKE @q OR CONVERT(NVARCHAR(500), DateStamp) LIKE @q OR CONVERT(NVARCHAR(500), FacultyID) LIKE @q OR CONVERT(NVARCHAR(500), FacultyName) LIKE @q OR CONVERT(NVARCHAR(500), FacultyEmail) LIKE @q OR CONVERT(NVARCHAR(500), Status) LIKE @q)");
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
            key = Convert.ToInt32(row.Cells["MessageID"].Value);
            Ui.SetCombo(cmbStudentID, row.Cells["StudentID"].Value);
            txtStudentName.Text = row.Cells["StudentName"].Value.ToString();
            txtStudentEmail.Text = row.Cells["StudentEmail"].Value.ToString();
            txtMessageContent.Text = row.Cells["MessageContent"].Value.ToString();
            dtpDateStamp.Value = row.Cells["DateStamp"].Value == DBNull.Value ? DateTime.Today : (DateTime)row.Cells["DateStamp"].Value;
            Ui.SetCombo(cmbFacultyID, row.Cells["FacultyID"].Value);
            txtFacultyName.Text = row.Cells["FacultyName"].Value.ToString();
            txtFacultyEmail.Text = row.Cells["FacultyEmail"].Value.ToString();
            Ui.SetCombo(cmbStatus, row.Cells["Status"].Value);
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
            return true;
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbStatus.SelectedIndex < 0) cmbStatus.Text = "Sent";
                if (!validationInputs(true)) return;

                string Query = "INSERT INTO Messages (StudentID, StudentName, StudentEmail, MessageContent, DateStamp, FacultyID, FacultyName, FacultyEmail, Status) VALUES (@StudentID, @StudentName, @StudentEmail, @MessageContent, @DateStamp, @FacultyID, @FacultyName, @FacultyEmail, @Status)";
                var parameters = new Dictionary<string, object>
                {
                    { "@StudentID", int.Parse(cmbStudentID.Text.Trim()) },
                    { "@StudentName", txtStudentName.Text.Trim() == "" ? null : txtStudentName.Text.Trim() },
                    { "@StudentEmail", txtStudentEmail.Text.Trim() == "" ? null : txtStudentEmail.Text.Trim() },
                    { "@MessageContent", txtMessageContent.Text.Trim() == "" ? null : txtMessageContent.Text.Trim() },
                    { "@DateStamp", dtpDateStamp.Value.Date },
                    { "@FacultyID", int.Parse(cmbFacultyID.Text.Trim()) },
                    { "@FacultyName", txtFacultyName.Text.Trim() == "" ? null : txtFacultyName.Text.Trim() },
                    { "@FacultyEmail", txtFacultyEmail.Text.Trim() == "" ? null : txtFacultyEmail.Text.Trim() },
                    { "@Status", cmbStatus.Text.Trim() == "" ? null : cmbStatus.Text.Trim() }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showMessages();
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

                string Query = "UPDATE Messages SET StudentID = @StudentID, StudentName = @StudentName, StudentEmail = @StudentEmail, MessageContent = @MessageContent, DateStamp = @DateStamp, FacultyID = @FacultyID, FacultyName = @FacultyName, FacultyEmail = @FacultyEmail, Status = @Status";
                var parameters = new Dictionary<string, object>
                {
                    { "@StudentID", int.Parse(cmbStudentID.Text.Trim()) },
                    { "@StudentName", txtStudentName.Text.Trim() == "" ? null : txtStudentName.Text.Trim() },
                    { "@StudentEmail", txtStudentEmail.Text.Trim() == "" ? null : txtStudentEmail.Text.Trim() },
                    { "@MessageContent", txtMessageContent.Text.Trim() == "" ? null : txtMessageContent.Text.Trim() },
                    { "@DateStamp", dtpDateStamp.Value.Date },
                    { "@FacultyID", int.Parse(cmbFacultyID.Text.Trim()) },
                    { "@FacultyName", txtFacultyName.Text.Trim() == "" ? null : txtFacultyName.Text.Trim() },
                    { "@FacultyEmail", txtFacultyEmail.Text.Trim() == "" ? null : txtFacultyEmail.Text.Trim() },
                    { "@Status", cmbStatus.Text.Trim() == "" ? null : cmbStatus.Text.Trim() }
                };
                Query += " WHERE MessageID = @ID AND StudentID = @me";
                parameters.Add("@ID", key);
                parameters.Add("@me", Session.UserId);
                if (con.setData(Query, parameters) > 0)
                {
                    showMessages();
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

                string Query = "DELETE FROM Messages WHERE MessageID = @ID AND StudentID = @me";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key },
                    { "@me", Session.UserId }
                };
                con.setData(Query, parameters);
                showMessages();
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
            cmbStudentID.Text = Session.UserId.ToString();
            txtStudentName.Text = "";
            txtStudentEmail.Text = "";
            txtMessageContent.Text = "";
            dtpDateStamp.Value = DateTime.Today;
            cmbFacultyID.SelectedIndex = -1;
            txtFacultyName.Text = "";
            txtFacultyEmail.Text = "";
            cmbStatus.SelectedIndex = -1;
            ShowSender();
            dgvData.ClearSelection();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                showMessages();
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
                showMessages(txtSearch.Text);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void ShowSender()
        {
            var parameters = new Dictionary<string, object> { { "@ID", Session.UserId } };
            DataTable dt = con.GetData("SELECT Name, Email FROM Students WHERE StudentID = @ID", parameters);
            if (dt.Rows.Count == 0) return;
            txtStudentName.Text = dt.Rows[0]["Name"].ToString();
            txtStudentEmail.Text = dt.Rows[0]["Email"].ToString();
        }

        private void FacultyChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbFacultyID.SelectedIndex < 0) return;
                var parameters = new Dictionary<string, object> { { "@ID", cmbFacultyID.Text } };
                DataTable dt = con.GetData("SELECT Name, Email FROM Faculty WHERE FacultyID = @ID", parameters);
                if (dt.Rows.Count == 0) return;
                txtFacultyName.Text = dt.Rows[0]["Name"].ToString();
                txtFacultyEmail.Text = dt.Rows[0]["Email"].ToString();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnReply_Click(object sender, EventArgs e)
        {
            if (key == 0) { Ui.Warn("Select a message first."); return; }
            txtMessageContent.Text = "Re: ";
            cmbStatus.Text = "Replied";
            txtMessageContent.Focus();
        }

        private void btnMark_Click(object sender, EventArgs e)
        {
            cmbStatus.Text = "Read";
            btnUpdate_Click(sender, e);
        }
    }
}
