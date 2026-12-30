using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class NotificationPage : Form
    {
        private Functions con;
        private int key = 0;

        public NotificationPage()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            txtNotificationID.ReadOnly = true;
            cmbStudentID.Enabled = false;
            try
            {
                Ui.FillCombo(cmbStudentID, "SELECT StudentID FROM Students");
                showNotifications();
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
            }
        }

        private void showNotifications(string search = "")
        {
            string Query = "SELECT NotificationID, Title, DateSent, NotificationType, Status, StudentID, Message FROM Notifications";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            where.Add("StudentID = @owner");
            parameters.Add("@owner", Session.UserId);
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), NotificationID) LIKE @q OR CONVERT(NVARCHAR(500), Title) LIKE @q OR CONVERT(NVARCHAR(500), DateSent) LIKE @q OR CONVERT(NVARCHAR(500), NotificationType) LIKE @q OR CONVERT(NVARCHAR(500), Status) LIKE @q OR CONVERT(NVARCHAR(500), StudentID) LIKE @q OR CONVERT(NVARCHAR(500), Message) LIKE @q)");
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
            key = Convert.ToInt32(row.Cells["NotificationID"].Value);
            txtNotificationID.Text = key.ToString();
            txtTitle.Text = row.Cells["Title"].Value.ToString();
            dtpDateSent.Value = row.Cells["DateSent"].Value == DBNull.Value ? DateTime.Today : (DateTime)row.Cells["DateSent"].Value;
            Ui.SetCombo(cmbNotificationType, row.Cells["NotificationType"].Value);
            Ui.SetCombo(cmbStatus, row.Cells["Status"].Value);
            Ui.SetCombo(cmbStudentID, row.Cells["StudentID"].Value);
            txtMessage.Text = row.Cells["Message"].Value.ToString();
        }

        private bool validationInputs(bool adding)
        {
            if (txtTitle.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter Title.");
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
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validationInputs(true)) return;

                string Query = "INSERT INTO Notifications (Title, DateSent, NotificationType, Status, StudentID, Message) VALUES (@Title, @DateSent, @NotificationType, @Status, @StudentID, @Message)";
                var parameters = new Dictionary<string, object>
                {
                    { "@Title", txtTitle.Text.Trim() == "" ? null : txtTitle.Text.Trim() },
                    { "@DateSent", dtpDateSent.Value.Date },
                    { "@NotificationType", cmbNotificationType.Text.Trim() == "" ? null : cmbNotificationType.Text.Trim() },
                    { "@Status", cmbStatus.Text.Trim() == "" ? null : cmbStatus.Text.Trim() },
                    { "@StudentID", int.Parse(cmbStudentID.Text.Trim()) },
                    { "@Message", txtMessage.Text.Trim() == "" ? null : txtMessage.Text.Trim() }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showNotifications();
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

                string Query = "UPDATE Notifications SET Title = @Title, DateSent = @DateSent, NotificationType = @NotificationType, Status = @Status, StudentID = @StudentID, Message = @Message";
                var parameters = new Dictionary<string, object>
                {
                    { "@Title", txtTitle.Text.Trim() == "" ? null : txtTitle.Text.Trim() },
                    { "@DateSent", dtpDateSent.Value.Date },
                    { "@NotificationType", cmbNotificationType.Text.Trim() == "" ? null : cmbNotificationType.Text.Trim() },
                    { "@Status", cmbStatus.Text.Trim() == "" ? null : cmbStatus.Text.Trim() },
                    { "@StudentID", int.Parse(cmbStudentID.Text.Trim()) },
                    { "@Message", txtMessage.Text.Trim() == "" ? null : txtMessage.Text.Trim() }
                };
                Query += " WHERE NotificationID = @ID AND StudentID = @me";
                parameters.Add("@ID", key);
                parameters.Add("@me", Session.UserId);
                if (con.setData(Query, parameters) > 0)
                {
                    showNotifications();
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

                string Query = "DELETE FROM Notifications WHERE NotificationID = @ID AND StudentID = @me";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key },
                    { "@me", Session.UserId }
                };
                con.setData(Query, parameters);
                showNotifications();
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
            txtNotificationID.Text = "";
            txtTitle.Text = "";
            dtpDateSent.Value = DateTime.Today;
            cmbNotificationType.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            cmbStudentID.Text = Session.UserId.ToString();
            txtMessage.Text = "";
            dgvData.ClearSelection();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                showNotifications();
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
                showNotifications(txtSearch.Text);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }
    }
}
