using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class FeesPage : Form
    {
        private Functions con;
        private int key = 0;

        public FeesPage()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            txtDueAmount.ReadOnly = true;
            txtTotalAmount.TextChanged += CalculateDue;
            txtPaidAmount.TextChanged += CalculateDue;
            try
            {
                showFees();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void showFees(string search = "")
        {
            string Query = "SELECT FeeID, StudentName, StudentID, Course, TotalAmount, PaidAmount, DueAmount FROM Fees";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), FeeID) LIKE @q OR CONVERT(NVARCHAR(500), StudentName) LIKE @q OR CONVERT(NVARCHAR(500), StudentID) LIKE @q OR CONVERT(NVARCHAR(500), Course) LIKE @q OR CONVERT(NVARCHAR(500), TotalAmount) LIKE @q OR CONVERT(NVARCHAR(500), PaidAmount) LIKE @q OR CONVERT(NVARCHAR(500), DueAmount) LIKE @q)");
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
            txtStudentName.Text = row.Cells["StudentName"].Value.ToString();
            txtStudentID.Text = row.Cells["StudentID"].Value.ToString();
            txtCourse.Text = row.Cells["Course"].Value.ToString();
            txtTotalAmount.Text = row.Cells["TotalAmount"].Value.ToString();
            txtPaidAmount.Text = row.Cells["PaidAmount"].Value.ToString();
            txtDueAmount.Text = row.Cells["DueAmount"].Value.ToString();
        }

        private bool validationInputs(bool adding)
        {
            if (decimal.TryParse(txtTotalAmount.Text, out decimal total) && decimal.TryParse(txtPaidAmount.Text, out decimal paid) && paid > total)
            {
                Ui.Warn("Paid amount cannot be more than the total.");
                return false;
            }
            if (txtStudentName.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter StudentName.");
                return false;
            }
            if (txtStudentID.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter StudentID.");
                return false;
            }
            if (!int.TryParse(txtStudentID.Text.Trim(), out int StudentIDValue))
            {
                Ui.Warn("StudentID must be a whole number.");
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

                string Query = "INSERT INTO Fees (StudentName, StudentID, Course, TotalAmount, PaidAmount, DueAmount) VALUES (@StudentName, @StudentID, @Course, @TotalAmount, @PaidAmount, @DueAmount)";
                var parameters = new Dictionary<string, object>
                {
                    { "@StudentName", txtStudentName.Text.Trim() == "" ? null : txtStudentName.Text.Trim() },
                    { "@StudentID", int.Parse(txtStudentID.Text.Trim()) },
                    { "@Course", txtCourse.Text.Trim() == "" ? null : txtCourse.Text.Trim() },
                    { "@TotalAmount", decimal.Parse(txtTotalAmount.Text.Trim()) },
                    { "@PaidAmount", decimal.Parse(txtPaidAmount.Text.Trim()) },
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

                string Query = "UPDATE Fees SET StudentName = @StudentName, StudentID = @StudentID, Course = @Course, TotalAmount = @TotalAmount, PaidAmount = @PaidAmount, DueAmount = @DueAmount";
                var parameters = new Dictionary<string, object>
                {
                    { "@StudentName", txtStudentName.Text.Trim() == "" ? null : txtStudentName.Text.Trim() },
                    { "@StudentID", int.Parse(txtStudentID.Text.Trim()) },
                    { "@Course", txtCourse.Text.Trim() == "" ? null : txtCourse.Text.Trim() },
                    { "@TotalAmount", decimal.Parse(txtTotalAmount.Text.Trim()) },
                    { "@PaidAmount", decimal.Parse(txtPaidAmount.Text.Trim()) },
                    { "@DueAmount", decimal.Parse(txtDueAmount.Text.Trim()) }
                };
                Query += " WHERE FeeID = @ID";
                parameters.Add("@ID", key);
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

                string Query = "DELETE FROM Fees WHERE FeeID = @ID";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key }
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
            txtStudentName.Text = "";
            txtStudentID.Text = "";
            txtCourse.Text = "";
            txtTotalAmount.Text = "";
            txtPaidAmount.Text = "";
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
