using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class StudentRegistrationForm : Form
    {
        private Functions con;
        private readonly ErrorProvider errorProvider1 = new ErrorProvider();

        public StudentRegistrationForm()
        {
            InitializeComponent();
            con = new Functions();
            Ui.LoadImage(picSide, "lock.png");
            Ui.Run(() => Ui.FillCombo(cmbDepartment, "SELECT DepartmentName FROM Departments"));
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new RegistrationForm());
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            var required = new Control[] { txtName, txtUsername, txtPassword, txtEmail, cmbGender, txtPhone, txtAddress, cmbDepartment };
            var names = new[] { "Name", "Username", "Password", "Email", "Gender", "Phone", "Address", "Department" };
            errorProvider1.Clear();
            for (int i = 0; i < required.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(required[i].Text))
                {
                    required[i].Focus();
                    errorProvider1.SetError(required[i], "Please fill " + names[i]);
                    return;
                }
            }
            if (!Ui.IsEmail(txtEmail.Text.Trim()))
            {
                txtEmail.Focus();
                errorProvider1.SetError(txtEmail, "Invalid email");
                return;
            }
            if (dtpDOB.Value.Date >= DateTime.Today)
            {
                dtpDOB.Focus();
                errorProvider1.SetError(dtpDOB, "Please choose your Date Of Birth");
                return;
            }

            Ui.Run(() =>
            {
                if (Ui.UsernameTaken(txtUsername.Text.Trim(), "Students", 0)) { Ui.Warn("This username already exists."); return; }
                string Query = "INSERT INTO Students (Name, Username, Password, Email, Gender, Phone, DOB, Address, Department) VALUES (@Name, @Username, @Password, @Email, @Gender, @Phone, @DOB, @Address, @Department)";
                var parameters = new Dictionary<string, object>
                {
                    { "@Name", txtName.Text.Trim() },
                    { "@Username", txtUsername.Text.Trim() },
                    { "@Password", Ui.Hash(txtPassword.Text) },
                    { "@Email", txtEmail.Text.Trim() },
                    { "@Gender", cmbGender.Text },
                    { "@Phone", txtPhone.Text.Trim() },
                    { "@DOB", dtpDOB.Value.Date },
                    { "@Address", txtAddress.Text.Trim() },
                    { "@Department", cmbDepartment.Text }
                };
                con.setData(Query, parameters);
                Ui.Info("Registration successful. You can log in now.");
                Nav.Go(this, new LoginForm());
            });
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            txtName.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtEmail.Text = "";
            cmbGender.SelectedIndex = -1;
            txtPhone.Text = "";
            txtAddress.Text = "";
            cmbDepartment.SelectedIndex = -1;
            dtpDOB.Value = DateTime.Today;
        }
    }
}
