using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class FeesStatusPage : Form
    {
        private Functions con;
        private int key = 0;

        public FeesStatusPage()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            txtFeeID.ReadOnly = true;
            cmbStudentID.Enabled = false;
            txtDueAmount.ReadOnly = true;
            txtTotalAmount.TextChanged += CalculateDue;
            txtPaidAmount.TextChanged += CalculateDue;
            try
            {
                Ui.FillCombo(cmbStudentID, "SELECT StudentID FROM Students");
                showFees();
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

        private void showFees(string search = "")
        {
            string Query = "SELECT FeeID, StudentID, PaidAmount, TotalAmount, PaymentDate, DueAmount FROM Fees";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            where.Add("StudentID = @owner");
            parameters.Add("@owner", Session.UserId);
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), FeeID) LIKE @q OR CONVERT(NVARCHAR(500), StudentID) LIKE @q OR CONVERT(NVARCHAR(500), PaidAmount) LIKE @q OR CONVERT(NVARCHAR(500), TotalAmount) LIKE @q OR CONVERT(NVARCHAR(500), PaymentDate) LIKE @q OR CONVERT(NVARCHAR(500), DueAmount) LIKE @q)");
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
            key = Convert.ToInt32(row.Cells["FeeID"].Value);
            txtFeeID.Text = key.ToString();
            Ui.SetCombo(cmbStudentID, row.Cells["StudentID"].Value);
            txtPaidAmount.Text = row.Cells["PaidAmount"].Value.ToString();
            txtTotalAmount.Text = row.Cells["TotalAmount"].Value.ToString();
            dtpPaymentDate.Value = row.Cells["PaymentDate"].Value == DBNull.Value ? DateTime.Today : (DateTime)row.Cells["PaymentDate"].Value;
            txtDueAmount.Text = row.Cells["DueAmount"].Value.ToString();
        }

        private bool validationInputs(bool adding)
        {
            if (decimal.TryParse(txtTotalAmount.Text, out decimal total) && decimal.TryParse(txtPaidAmount.Text, out decimal paid) && paid > total)
            {
                Ui.Warn("Paid amount cannot be more than the total.");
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
            if (txtPaidAmount.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter PaidAmount.");
                return false;
            }
            if (!decimal.TryParse(txtPaidAmount.Text.Trim(), out decimal PaidAmountValue) || PaidAmountValue < 0)
            {
                Ui.Warn("PaidAmount must be a positive number.");
                return false;
            }
            if (txtTotalAmount.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter TotalAmount.");
                return false;
            }
            if (!decimal.TryParse(txtTotalAmount.Text.Trim(), out decimal TotalAmountValue) || TotalAmountValue < 0)
            {
                Ui.Warn("TotalAmount must be a positive number.");
                return false;
            }
            if (txtDueAmount.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter DueAmount.");
                return false;
            }
            if (!decimal.TryParse(txtDueAmount.Text.Trim(), out decimal DueAmountValue) || DueAmountValue < 0)
            {
                Ui.Warn("DueAmount must be a positive number.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validationInputs(true)) return;

                string Query = "INSERT INTO Fees (StudentID, PaidAmount, TotalAmount, PaymentDate, DueAmount) VALUES (@StudentID, @PaidAmount, @TotalAmount, @PaymentDate, @DueAmount)";
                var parameters = new Dictionary<string, object>
                {
                    { "@StudentID", int.Parse(cmbStudentID.Text.Trim()) },
                    { "@PaidAmount", decimal.Parse(txtPaidAmount.Text.Trim()) },
                    { "@TotalAmount", decimal.Parse(txtTotalAmount.Text.Trim()) },
                    { "@PaymentDate", dtpPaymentDate.Value.Date },
                    { "@DueAmount", decimal.Parse(txtDueAmount.Text.Trim()) }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showFees();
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

                string Query = "UPDATE Fees SET StudentID = @StudentID, PaidAmount = @PaidAmount, TotalAmount = @TotalAmount, PaymentDate = @PaymentDate, DueAmount = @DueAmount";
                var parameters = new Dictionary<string, object>
                {
                    { "@StudentID", int.Parse(cmbStudentID.Text.Trim()) },
                    { "@PaidAmount", decimal.Parse(txtPaidAmount.Text.Trim()) },
                    { "@TotalAmount", decimal.Parse(txtTotalAmount.Text.Trim()) },
                    { "@PaymentDate", dtpPaymentDate.Value.Date },
                    { "@DueAmount", decimal.Parse(txtDueAmount.Text.Trim()) }
                };
                Query += " WHERE FeeID = @ID AND StudentID = @me";
                parameters.Add("@ID", key);
                parameters.Add("@me", Session.UserId);
                if (con.setData(Query, parameters) > 0)
                {
                    showFees();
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

                string Query = "DELETE FROM Fees WHERE FeeID = @ID AND StudentID = @me";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key },
                    { "@me", Session.UserId }
                };
                con.setData(Query, parameters);
                showFees();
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
            txtFeeID.Text = "";
            cmbStudentID.Text = Session.UserId.ToString();
            txtPaidAmount.Text = "";
            txtTotalAmount.Text = "";
            dtpPaymentDate.Value = DateTime.Today;
            txtDueAmount.Text = "";
            dgvData.ClearSelection();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                showFees();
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
                showFees(txtSearch.Text);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void CalculateDue(object sender, EventArgs e)
        {
            decimal total, paid;
            if (decimal.TryParse(txtTotalAmount.Text, out total) && decimal.TryParse(txtPaidAmount.Text, out paid))
                txtDueAmount.Text = (total - paid).ToString();
        }
    }
}
