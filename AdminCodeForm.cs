using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class AdminCodeForm : Form
    {
        public AdminCodeForm()
        {
            InitializeComponent();
            AcceptButton = btnEnter;
            Ui.LoadImage(picLock, "lock.png");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new RegistrationForm());
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtCode.UseSystemPasswordChar = !chkShow.Checked;
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            if (txtCode.Text == Ui.Setting("AdminCode")) Nav.Go(this, new AdminInfoForm());
            else Ui.Warn("Wrong code.");
        }
    }
}
