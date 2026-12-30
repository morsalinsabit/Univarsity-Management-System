using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new LoginForm());
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new AdminCodeForm());
        }

        private void btnFaculty_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new FacultyRegistrationForm());
        }

        private void btnStudent_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new StudentRegistrationForm());
        }
    }
}
