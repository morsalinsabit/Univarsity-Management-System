using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class LoginForm : Form
    {
        private Functions con;
        private readonly ErrorProvider errorProvider1 = new ErrorProvider();

        public LoginForm()
        {
            InitializeComponent();
            con = new Functions();
            lblTitle.Text = Ui.Setting("UniversityName");
            Ui.LoadImage(picCampus, "campus.png");
            AcceptButton = btnLogin;
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !chkShow.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (string.IsNullOrWhiteSpace(txtUser.Text))
            {
                txtUser.Focus();
                errorProvider1.SetError(txtUser, "Please fill Username");
                return;
            }
            if (string.IsNullOrEmpty(txtPass.Text))
            {
                txtPass.Focus();
                errorProvider1.SetError(txtPass, "Please fill Password");
                return;
            }
            Ui.Run(() =>
            {
                var parameters = new Dictionary<string, object>
                {
                    { "@username", txtUser.Text.Trim() },
                    { "@pass", Ui.Hash(txtPass.Text) }
                };
                var t = con.GetData("SELECT FacultyID, Name FROM Faculty WHERE Username = @username AND Password = @pass", parameters);
                Form next = null;
                if (t.Rows.Count == 1) next = new TeacherDashboard();
                else
                {
                    t = con.GetData("SELECT StudentID, Name FROM Students WHERE Username = @username AND Password = @pass", parameters);
                    if (t.Rows.Count == 1)
                    {
                        Session.UserId = Convert.ToInt32(t.Rows[0][0]);   // the dashboard loads this student's page
                        next = new StudentDashboard();
                    }
                }
                if (next == null) { Ui.Warn("Wrong username or password."); return; }
                Session.UserId = Convert.ToInt32(t.Rows[0][0]);
                Session.Name = t.Rows[0][1].ToString();
                Nav.Go(this, next);
            });
        }

        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new AdminLoginForm());
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new RegistrationForm());
        }
    }
}
