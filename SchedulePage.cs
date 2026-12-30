using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class SchedulePage : Form
    {
        private Functions con;
        private int keyExam = 0;
        private int keyClass = 0;

        public SchedulePage()
        {
            InitializeComponent();
            con = new Functions();
            dgvExam.CellClick += dgvExam_CellClick;
            dgvClass.CellClick += dgvClass_CellClick;
            try
            {
                showExamSchedule();
                showClassSchedule();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void showExamSchedule(string search = "")
        {
            string Query = "SELECT ScheduleID, DayName, Slot1, Slot2, Slot3 FROM ExamSchedule";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), ScheduleID) LIKE @q OR CONVERT(NVARCHAR(500), DayName) LIKE @q OR CONVERT(NVARCHAR(500), Slot1) LIKE @q OR CONVERT(NVARCHAR(500), Slot2) LIKE @q OR CONVERT(NVARCHAR(500), Slot3) LIKE @q)");
                parameters.Add("@q", "%" + search.Trim() + "%");
            }
            if (where.Count > 0) Query += " WHERE " + string.Join(" AND ", where);
            dgvExam.DataSource = con.GetData(Query, parameters);
            dgvExam.ClearSelection();
        }

        private void dgvExam_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvExam.Rows[e.RowIndex];
            keyExam = Convert.ToInt32(row.Cells["ScheduleID"].Value);
            Ui.SetCombo(cmbExamDay, row.Cells["DayName"].Value);
            txtExamSlot1.Text = row.Cells["Slot1"].Value.ToString();
            txtExamSlot2.Text = row.Cells["Slot2"].Value.ToString();
            txtExamSlot3.Text = row.Cells["Slot3"].Value.ToString();
        }

        private bool validationExamInputs(bool adding)
        {
            if (cmbExamDay.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter DayName.");
                return false;
            }
            return true;
        }

        private void btnExamAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validationExamInputs(true)) return;

                string Query = "INSERT INTO ExamSchedule (DayName, Slot1, Slot2, Slot3) VALUES (@DayName, @Slot1, @Slot2, @Slot3)";
                var parameters = new Dictionary<string, object>
                {
                    { "@DayName", cmbExamDay.Text.Trim() == "" ? null : cmbExamDay.Text.Trim() },
                    { "@Slot1", txtExamSlot1.Text.Trim() == "" ? null : txtExamSlot1.Text.Trim() },
                    { "@Slot2", txtExamSlot2.Text.Trim() == "" ? null : txtExamSlot2.Text.Trim() },
                    { "@Slot3", txtExamSlot3.Text.Trim() == "" ? null : txtExamSlot3.Text.Trim() }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showExamSchedule();
                    ClearExamFields();
                    Ui.Info("Record added successfully");
                }
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnExamUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (keyExam == 0)
                {
                    Ui.Warn("Select a row from the table first.");
                    return;
                }
                if (!validationExamInputs(false)) return;

                string Query = "UPDATE ExamSchedule SET DayName = @DayName, Slot1 = @Slot1, Slot2 = @Slot2, Slot3 = @Slot3";
                var parameters = new Dictionary<string, object>
                {
                    { "@DayName", cmbExamDay.Text.Trim() == "" ? null : cmbExamDay.Text.Trim() },
                    { "@Slot1", txtExamSlot1.Text.Trim() == "" ? null : txtExamSlot1.Text.Trim() },
                    { "@Slot2", txtExamSlot2.Text.Trim() == "" ? null : txtExamSlot2.Text.Trim() },
                    { "@Slot3", txtExamSlot3.Text.Trim() == "" ? null : txtExamSlot3.Text.Trim() }
                };
                Query += " WHERE ScheduleID = @ID";
                parameters.Add("@ID", keyExam);
                if (con.setData(Query, parameters) > 0)
                {
                    showExamSchedule();
                    ClearExamFields();
                    Ui.Info("Record updated successfully");
                }
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnExamDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (keyExam == 0)
                {
                    Ui.Warn("Select a row from the table first.");
                    return;
                }
                if (MessageBox.Show("Delete the selected record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                string Query = "DELETE FROM ExamSchedule WHERE ScheduleID = @ID";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", keyExam }
                };
                con.setData(Query, parameters);
                showExamSchedule();
                ClearExamFields();
                Ui.Info("Record deleted successfully");
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void ClearExamFields()
        {
            keyExam = 0;
            cmbExamDay.SelectedIndex = -1;
            txtExamSlot1.Text = "";
            txtExamSlot2.Text = "";
            txtExamSlot3.Text = "";
            dgvExam.ClearSelection();
        }

        private void showClassSchedule(string search = "")
        {
            string Query = "SELECT ScheduleID, DayName, Slot1, Slot2, Slot3 FROM ClassSchedule";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), ScheduleID) LIKE @q OR CONVERT(NVARCHAR(500), DayName) LIKE @q OR CONVERT(NVARCHAR(500), Slot1) LIKE @q OR CONVERT(NVARCHAR(500), Slot2) LIKE @q OR CONVERT(NVARCHAR(500), Slot3) LIKE @q)");
                parameters.Add("@q", "%" + search.Trim() + "%");
            }
            if (where.Count > 0) Query += " WHERE " + string.Join(" AND ", where);
            dgvClass.DataSource = con.GetData(Query, parameters);
            dgvClass.ClearSelection();
        }

        private void dgvClass_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvClass.Rows[e.RowIndex];
            keyClass = Convert.ToInt32(row.Cells["ScheduleID"].Value);
            Ui.SetCombo(cmbClassDay, row.Cells["DayName"].Value);
            txtClassSlot1.Text = row.Cells["Slot1"].Value.ToString();
            txtClassSlot2.Text = row.Cells["Slot2"].Value.ToString();
            txtClassSlot3.Text = row.Cells["Slot3"].Value.ToString();
        }

        private bool validationClassInputs(bool adding)
        {
            if (cmbClassDay.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter DayName.");
                return false;
            }
            return true;
        }

        private void btnClassAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validationClassInputs(true)) return;

                string Query = "INSERT INTO ClassSchedule (DayName, Slot1, Slot2, Slot3) VALUES (@DayName, @Slot1, @Slot2, @Slot3)";
                var parameters = new Dictionary<string, object>
                {
                    { "@DayName", cmbClassDay.Text.Trim() == "" ? null : cmbClassDay.Text.Trim() },
                    { "@Slot1", txtClassSlot1.Text.Trim() == "" ? null : txtClassSlot1.Text.Trim() },
                    { "@Slot2", txtClassSlot2.Text.Trim() == "" ? null : txtClassSlot2.Text.Trim() },
                    { "@Slot3", txtClassSlot3.Text.Trim() == "" ? null : txtClassSlot3.Text.Trim() }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showClassSchedule();
                    ClearClassFields();
                    Ui.Info("Record added successfully");
                }
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnClassUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (keyClass == 0)
                {
                    Ui.Warn("Select a row from the table first.");
                    return;
                }
                if (!validationClassInputs(false)) return;

                string Query = "UPDATE ClassSchedule SET DayName = @DayName, Slot1 = @Slot1, Slot2 = @Slot2, Slot3 = @Slot3";
                var parameters = new Dictionary<string, object>
                {
                    { "@DayName", cmbClassDay.Text.Trim() == "" ? null : cmbClassDay.Text.Trim() },
                    { "@Slot1", txtClassSlot1.Text.Trim() == "" ? null : txtClassSlot1.Text.Trim() },
                    { "@Slot2", txtClassSlot2.Text.Trim() == "" ? null : txtClassSlot2.Text.Trim() },
                    { "@Slot3", txtClassSlot3.Text.Trim() == "" ? null : txtClassSlot3.Text.Trim() }
                };
                Query += " WHERE ScheduleID = @ID";
                parameters.Add("@ID", keyClass);
                if (con.setData(Query, parameters) > 0)
                {
                    showClassSchedule();
                    ClearClassFields();
                    Ui.Info("Record updated successfully");
                }
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnClassDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (keyClass == 0)
                {
                    Ui.Warn("Select a row from the table first.");
                    return;
                }
                if (MessageBox.Show("Delete the selected record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                string Query = "DELETE FROM ClassSchedule WHERE ScheduleID = @ID";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", keyClass }
                };
                con.setData(Query, parameters);
                showClassSchedule();
                ClearClassFields();
                Ui.Info("Record deleted successfully");
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void ClearClassFields()
        {
            keyClass = 0;
            cmbClassDay.SelectedIndex = -1;
            txtClassSlot1.Text = "";
            txtClassSlot2.Text = "";
            txtClassSlot3.Text = "";
            dgvClass.ClearSelection();
        }

        private void btnExamDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearExamFields();
                showExamSchedule();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnClassDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearClassFields();
                showClassSchedule();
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
                showExamSchedule(txtSearch.Text);
                showClassSchedule(txtSearch.Text);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }
    }
}
