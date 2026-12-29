using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class AdminManagementPage : Form
    {
        private Functions con;
        private int key = 0;

        public AdminManagementPage()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            txtAdminID.ReadOnly = true;
            try
            {
                showAdmins();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void showAdmins(string search = "")
        {
            string Query = "SELECT AdminID, Name, Username, Gender, Email, Phone, Address, DOB, Salary FROM Admins";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), AdminID) LIKE @q OR CONVERT(NVARCHAR(500), Name) LIKE @q OR CONVERT(NVARCHAR(500), Username) LIKE @q OR CONVERT(NVARCHAR(500), Gender) LIKE @q OR CONVERT(NVARCHAR(500), Email) LIKE @q OR CONVERT(NVARCHAR(500), Phone) LIKE @q OR CONVERT(NVARCHAR(500), Address) LIKE @q OR CONVERT(NVARCHAR(500), DOB) LIKE @q OR CONVERT(NVARCHAR(500), Salary) LIKE @q)");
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
            key = Convert.ToInt32(row.Cells["AdminID"].Value);
            txtAdminID.Text = key.ToString();
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            txtPassword.Text = "";
            Ui.SetCombo(cmbGender, row.Cells["Gender"].Value);
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value.ToString();
            dtpDOB.Value = row.Cells["DOB"].Value == DBNull.Value ? DateTime.Today : (DateTime)row.Cells["DOB"].Value;
            txtSalary.Text = row.Cells["Salary"].Value.ToString();
        }

        private bool validationInputs(bool adding)
        {
            if (txtName.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter Name.");
                return false;
            }
            if (txtUsername.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter Username.");
                return false;
            }
            if (adding && txtPassword.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter a Password.");
                return false;
            }
            if (!Ui.IsEmail(txtEmail.Text.Trim()))
            {
                Ui.Warn("Please enter a valid Email.");
                return false;
            }
            if (txtSalary.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter Salary.");
                return false;
            }
            if (!decimal.TryParse(txtSalary.Text.Trim(), out decimal SalaryValue) || SalaryValue < 0)
            {
                Ui.Warn("Salary must be a positive number.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validationInputs(true)) return;

                string Query = "INSERT INTO Admins (Name, Username, Gender, Email, Phone, Address, DOB, Salary, Password) VALUES (@Name, @Username, @Gender, @Email, @Phone, @Address, @DOB, @Salary, @Password)";
                var parameters = new Dictionary<string, object>
                {
                    { "@Name", txtName.Text.Trim() == "" ? null : txtName.Text.Trim() },
                    { "@Username", txtUsername.Text.Trim() == "" ? null : txtUsername.Text.Trim() },
                    { "@Gender", cmbGender.Text.Trim() == "" ? null : cmbGender.Text.Trim() },
                    { "@Email", txtEmail.Text.Trim() == "" ? null : txtEmail.Text.Trim() },
                    { "@Phone", txtPhone.Text.Trim() == "" ? null : txtPhone.Text.Trim() },
                    { "@Address", txtAddress.Text.Trim() == "" ? null : txtAddress.Text.Trim() },
                    { "@DOB", dtpDOB.Value.Date },
                    { "@Salary", decimal.Parse(txtSalary.Text.Trim()) },
                    { "@Password", Ui.Hash(txtPassword.Text) }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showAdmins();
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

                string Query = "UPDATE Admins SET Name = @Name, Username = @Username, Gender = @Gender, Email = @Email, Phone = @Phone, Address = @Address, DOB = @DOB, Salary = @Salary";
                var parameters = new Dictionary<string, object>
                {
                    { "@Name", txtName.Text.Trim() == "" ? null : txtName.Text.Trim() },
                    { "@Username", txtUsername.Text.Trim() == "" ? null : txtUsername.Text.Trim() },
                    { "@Gender", cmbGender.Text.Trim() == "" ? null : cmbGender.Text.Trim() },
                    { "@Email", txtEmail.Text.Trim() == "" ? null : txtEmail.Text.Trim() },
                    { "@Phone", txtPhone.Text.Trim() == "" ? null : txtPhone.Text.Trim() },
                    { "@Address", txtAddress.Text.Trim() == "" ? null : txtAddress.Text.Trim() },
                    { "@DOB", dtpDOB.Value.Date },
                    { "@Salary", decimal.Parse(txtSalary.Text.Trim()) }
                };
                if (txtPassword.Text.Trim() != "") // empty keeps the old password
                {
                    Query += ", Password = @Password";
                    parameters.Add("@Password", Ui.Hash(txtPassword.Text));
                }
                Query += " WHERE AdminID = @ID";
                parameters.Add("@ID", key);
                if (con.setData(Query, parameters) > 0)
                {
                    showAdmins();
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
                if (key == Session.UserId)
                {
                    Ui.Warn("You cannot delete your own account.");
                    return;
                }
                if (MessageBox.Show("Delete the selected record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                string Query = "DELETE FROM Admins WHERE AdminID = @ID";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key }
                };
                con.setData(Query, parameters);
                showAdmins();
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
            txtAdminID.Text = "";
            txtName.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            cmbGender.SelectedIndex = -1;
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            dtpDOB.Value = DateTime.Today;
            txtSalary.Text = "";
            dgvData.ClearSelection();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                showAdmins();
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
                showAdmins(txtSearch.Text);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }
    }
}
