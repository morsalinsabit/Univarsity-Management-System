using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class FacultyManagementPage : Form
    {
        private Functions con;
        private int key = 0;

        public FacultyManagementPage()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            txtFacultyID.ReadOnly = true;
            try
            {
                Ui.FillCombo(cmbDepartment, "SELECT DepartmentName FROM Departments");
                showFaculty();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void showFaculty(string search = "")
        {
            string Query = "SELECT FacultyID, Name, Username, Gender, Email, Course, Department, Phone, Address, DOB, Salary, ScheduleDate FROM Faculty";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), FacultyID) LIKE @q OR CONVERT(NVARCHAR(500), Name) LIKE @q OR CONVERT(NVARCHAR(500), Username) LIKE @q OR CONVERT(NVARCHAR(500), Gender) LIKE @q OR CONVERT(NVARCHAR(500), Email) LIKE @q OR CONVERT(NVARCHAR(500), Course) LIKE @q OR CONVERT(NVARCHAR(500), Department) LIKE @q OR CONVERT(NVARCHAR(500), Phone) LIKE @q OR CONVERT(NVARCHAR(500), Address) LIKE @q OR CONVERT(NVARCHAR(500), DOB) LIKE @q OR CONVERT(NVARCHAR(500), Salary) LIKE @q OR CONVERT(NVARCHAR(500), ScheduleDate) LIKE @q)");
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
            key = Convert.ToInt32(row.Cells["FacultyID"].Value);
            txtFacultyID.Text = key.ToString();
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            txtPassword.Text = "";
            Ui.SetCombo(cmbGender, row.Cells["Gender"].Value);
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtCourse.Text = row.Cells["Course"].Value.ToString();
            Ui.SetCombo(cmbDepartment, row.Cells["Department"].Value);
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value.ToString();
            dtpDOB.Value = row.Cells["DOB"].Value == DBNull.Value ? DateTime.Today : (DateTime)row.Cells["DOB"].Value;
            txtSalary.Text = row.Cells["Salary"].Value.ToString();
            dtpScheduleDate.Value = row.Cells["ScheduleDate"].Value == DBNull.Value ? DateTime.Today : (DateTime)row.Cells["ScheduleDate"].Value;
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
            if (Ui.UsernameTaken(txtUsername.Text.Trim(), "Faculty", adding ? 0 : key))
            {
                Ui.Warn("This username already exists.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validationInputs(true)) return;

                string Query = "INSERT INTO Faculty (Name, Username, Gender, Email, Course, Department, Phone, Address, DOB, Salary, ScheduleDate, Password) VALUES (@Name, @Username, @Gender, @Email, @Course, @Department, @Phone, @Address, @DOB, @Salary, @ScheduleDate, @Password)";
                var parameters = new Dictionary<string, object>
                {
                    { "@Name", txtName.Text.Trim() == "" ? null : txtName.Text.Trim() },
                    { "@Username", txtUsername.Text.Trim() == "" ? null : txtUsername.Text.Trim() },
                    { "@Gender", cmbGender.Text.Trim() == "" ? null : cmbGender.Text.Trim() },
                    { "@Email", txtEmail.Text.Trim() == "" ? null : txtEmail.Text.Trim() },
                    { "@Course", txtCourse.Text.Trim() == "" ? null : txtCourse.Text.Trim() },
                    { "@Department", cmbDepartment.Text.Trim() == "" ? null : cmbDepartment.Text.Trim() },
                    { "@Phone", txtPhone.Text.Trim() == "" ? null : txtPhone.Text.Trim() },
                    { "@Address", txtAddress.Text.Trim() == "" ? null : txtAddress.Text.Trim() },
                    { "@DOB", dtpDOB.Value.Date },
                    { "@Salary", decimal.Parse(txtSalary.Text.Trim()) },
                    { "@ScheduleDate", dtpScheduleDate.Value.Date },
                    { "@Password", Ui.Hash(txtPassword.Text) }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showFaculty();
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

                string Query = "UPDATE Faculty SET Name = @Name, Username = @Username, Gender = @Gender, Email = @Email, Course = @Course, Department = @Department, Phone = @Phone, Address = @Address, DOB = @DOB, Salary = @Salary, ScheduleDate = @ScheduleDate";
                var parameters = new Dictionary<string, object>
                {
                    { "@Name", txtName.Text.Trim() == "" ? null : txtName.Text.Trim() },
                    { "@Username", txtUsername.Text.Trim() == "" ? null : txtUsername.Text.Trim() },
                    { "@Gender", cmbGender.Text.Trim() == "" ? null : cmbGender.Text.Trim() },
                    { "@Email", txtEmail.Text.Trim() == "" ? null : txtEmail.Text.Trim() },
                    { "@Course", txtCourse.Text.Trim() == "" ? null : txtCourse.Text.Trim() },
                    { "@Department", cmbDepartment.Text.Trim() == "" ? null : cmbDepartment.Text.Trim() },
                    { "@Phone", txtPhone.Text.Trim() == "" ? null : txtPhone.Text.Trim() },
                    { "@Address", txtAddress.Text.Trim() == "" ? null : txtAddress.Text.Trim() },
                    { "@DOB", dtpDOB.Value.Date },
                    { "@Salary", decimal.Parse(txtSalary.Text.Trim()) },
                    { "@ScheduleDate", dtpScheduleDate.Value.Date }
                };
                if (txtPassword.Text.Trim() != "") // empty keeps the old password
                {
                    Query += ", Password = @Password";
                    parameters.Add("@Password", Ui.Hash(txtPassword.Text));
                }
                Query += " WHERE FacultyID = @ID";
                parameters.Add("@ID", key);
                // keep the teacher name on courses in step with the new name
                Query += "; UPDATE Courses SET FacultyName = @Name WHERE FacultyID = @ID";
                if (con.setData(Query, parameters) > 0)
                {
                    showFaculty();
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
                if (MessageBox.Show("Delete the selected record? Assignments, attendance, reports and messages of this teacher will also be deleted.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                //1. Remove the teacher from courses  2. Delete the teacher
                string Query = "SET XACT_ABORT ON; BEGIN TRANSACTION; UPDATE Courses SET FacultyID = NULL, FacultyName = NULL WHERE FacultyID = @ID; DELETE FROM Faculty WHERE FacultyID = @ID; COMMIT;";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key }
                };
                con.setData(Query, parameters);
                showFaculty();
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
            txtFacultyID.Text = "";
            txtName.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            cmbGender.SelectedIndex = -1;
            txtEmail.Text = "";
            txtCourse.Text = "";
            cmbDepartment.SelectedIndex = -1;
            txtPhone.Text = "";
            txtAddress.Text = "";
            dtpDOB.Value = DateTime.Today;
            txtSalary.Text = "";
            dtpScheduleDate.Value = DateTime.Today;
            dgvData.ClearSelection();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                showFaculty();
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
                showFaculty(txtSearch.Text);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }
    }
}
