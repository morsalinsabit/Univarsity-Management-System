using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class AdminLoginForm : Form
    {
        private Functions con;

        public AdminLoginForm()
        {
            InitializeComponent();
            con = new Functions();
            AcceptButton = btnLogin;
            Ui.LoadImage(picLock, "lock.png");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new LoginForm());
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !chkShow.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Ui.Run(() =>
            {
                var parameters = new Dictionary<string, object>
                {
                    { "@username", txtUser.Text.Trim() },
                    { "@pass", Ui.Hash(txtPass.Text) }
                };
                var t = con.GetData("SELECT AdminID, Name FROM Admins WHERE Username = @username AND Password = @pass", parameters);
                if (t.Rows.Count != 1) { Ui.Warn("Wrong username or password."); return; }
                Session.UserId = Convert.ToInt32(t.Rows[0][0]);
                Session.Name = t.Rows[0][1].ToString();
                Nav.Go(this, new AdminDashboard());
            });
        }
    }
}
