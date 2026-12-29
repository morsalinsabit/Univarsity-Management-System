using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class StudentProfilePage : Form
    {
        private Functions con;
        private int key = 0;

        public StudentProfilePage()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            txtStudentID.ReadOnly = true;
            try
            {
                showStudents();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void showStudents(string search = "")
        {
            string Query = "SELECT StudentID, Name, Username, DOB, Email, Gender, Phone, Address FROM Students";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            where.Add("StudentID = @owner");
            parameters.Add("@owner", Session.UserId);
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), StudentID) LIKE @q OR CONVERT(NVARCHAR(500), Name) LIKE @q OR CONVERT(NVARCHAR(500), Username) LIKE @q OR CONVERT(NVARCHAR(500), DOB) LIKE @q OR CONVERT(NVARCHAR(500), Email) LIKE @q OR CONVERT(NVARCHAR(500), Gender) LIKE @q OR CONVERT(NVARCHAR(500), Phone) LIKE @q OR CONVERT(NVARCHAR(500), Address) LIKE @q)");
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
            key = Convert.ToInt32(row.Cells["StudentID"].Value);
            txtStudentID.Text = key.ToString();
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            txtPassword.Text = "";
            dtpDOB.Value = row.Cells["DOB"].Value == DBNull.Value ? DateTime.Today : (DateTime)row.Cells["DOB"].Value;
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            Ui.SetCombo(cmbGender, row.Cells["Gender"].Value);
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value.ToString();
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
            if (Ui.UsernameTaken(txtUsername.Text.Trim(), "Students", adding ? 0 : key))
            {
                Ui.Warn("This username already exists.");
                return false;
            }
            return true;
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

                string Query = "UPDATE Students SET Name = @Name, Username = @Username, DOB = @DOB, Email = @Email, Gender = @Gender, Phone = @Phone, Address = @Address";
                var parameters = new Dictionary<string, object>
                {
                    { "@Name", txtName.Text.Trim() == "" ? null : txtName.Text.Trim() },
                    { "@Username", txtUsername.Text.Trim() == "" ? null : txtUsername.Text.Trim() },
                    { "@DOB", dtpDOB.Value.Date },
                    { "@Email", txtEmail.Text.Trim() == "" ? null : txtEmail.Text.Trim() },
                    { "@Gender", cmbGender.Text.Trim() == "" ? null : cmbGender.Text.Trim() },
                    { "@Phone", txtPhone.Text.Trim() == "" ? null : txtPhone.Text.Trim() },
                    { "@Address", txtAddress.Text.Trim() == "" ? null : txtAddress.Text.Trim() }
                };
                if (txtPassword.Text.Trim() != "") // empty keeps the old password
                {
                    Query += ", Password = @Password";
                    parameters.Add("@Password", Ui.Hash(txtPassword.Text));
                }
                Query += " WHERE StudentID = @ID AND StudentID = @me";
                parameters.Add("@ID", key);
                parameters.Add("@me", Session.UserId);
                if (con.setData(Query, parameters) > 0)
                {
                    showStudents();
                    ClearFields();
                    Ui.Info("Record updated successfully");
                }
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void ClearFields()
        {
            key = 0;
            txtStudentID.Text = "";
            txtName.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            dtpDOB.Value = DateTime.Today;
            txtEmail.Text = "";
            cmbGender.SelectedIndex = -1;
            txtPhone.Text = "";
            txtAddress.Text = "";
            dgvData.ClearSelection();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                showStudents();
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
                showStudents(txtSearch.Text);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }
    }
}
