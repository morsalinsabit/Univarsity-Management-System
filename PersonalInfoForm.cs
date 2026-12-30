using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class PersonalInfoForm : Form
    {
        private Functions con;

        public PersonalInfoForm()
        {
            InitializeComponent();
            con = new Functions();
            txtTeacherID.ReadOnly = true;
            Ui.Run(() =>
            {
                Ui.FillCombo(cmbDepartment, "SELECT DepartmentName FROM Departments");
                ShowProfile();
            });
        }

        private string picturePath = "";

        private void ShowProfile()
        {
            var parameters = new Dictionary<string, object> { { "@ID", Session.UserId } };
            var row = con.GetData("SELECT * FROM Faculty WHERE FacultyID = @ID", parameters).Rows[0];
            txtTeacherID.Text = row["FacultyID"].ToString();
            txtName.Text = row["Name"].ToString();
            txtDesignation.Text = row["Designation"].ToString();
            cmbGender.Text = row["Gender"].ToString();
            txtPhone.Text = row["Phone"].ToString();
            txtEmail.Text = row["Email"].ToString();
            cmbDepartment.Text = row["Department"].ToString();
            picturePath = row["PicturePath"].ToString();
            if (File.Exists(picturePath)) picPhoto.Image = Image.FromFile(picturePath);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new TeacherDashboard());
        }

        private void btnPicture_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;
                picturePath = dialog.FileName;
                Ui.Run(() => picPhoto.Image = Image.FromFile(picturePath));
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim().Length == 0) { Ui.Warn("Please enter your Name."); return; }
            Ui.Run(() =>
            {
                string Query = "UPDATE Faculty SET Name = @Name, Designation = @Designation, Gender = @Gender, Phone = @Phone, Email = @Email, Department = @Department, PicturePath = @PicturePath WHERE FacultyID = @ID; " +
                    "UPDATE Courses SET FacultyName = @Name WHERE FacultyID = @ID";
                var parameters = new Dictionary<string, object>
                {
                    { "@Name", txtName.Text.Trim() },
                    { "@Designation", txtDesignation.Text.Trim() },
                    { "@Gender", cmbGender.Text },
                    { "@Phone", txtPhone.Text.Trim() },
                    { "@Email", txtEmail.Text.Trim() },
                    { "@Department", cmbDepartment.Text },
                    { "@PicturePath", picturePath },
                    { "@ID", Session.UserId }
                };
                con.setData(Query, parameters);
                Session.Name = txtName.Text.Trim();
                Ui.Info("Profile updated.");
            });
        }
    }
}
