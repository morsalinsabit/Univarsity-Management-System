using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class MaterialPage : Form
    {
        private Functions con;
        private int key = 0;

        public MaterialPage()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            txtMaterialID.ReadOnly = true;
            cmbStudentID.Enabled = false;
            try
            {
                Ui.FillCombo(cmbStudentID, "SELECT StudentID FROM Students");
                Ui.FillCombo(cmbCourseID, "SELECT CourseID FROM Courses");
                showMaterials();
                ClearFields();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
            if (Ui.Setting("StudentCanEdit").ToLower() == "false")
            {
                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                btnBrowse.Enabled = false;
            }
        }

        private void showMaterials(string search = "")
        {
            string Query = "SELECT MaterialID, StudentID, FilePath, Description, CourseID, UploadDate, UploadedBy FROM Materials";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            where.Add("StudentID = @owner");
            parameters.Add("@owner", Session.UserId);
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), MaterialID) LIKE @q OR CONVERT(NVARCHAR(500), StudentID) LIKE @q OR CONVERT(NVARCHAR(500), FilePath) LIKE @q OR CONVERT(NVARCHAR(500), Description) LIKE @q OR CONVERT(NVARCHAR(500), CourseID) LIKE @q OR CONVERT(NVARCHAR(500), UploadDate) LIKE @q OR CONVERT(NVARCHAR(500), UploadedBy) LIKE @q)");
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
            key = Convert.ToInt32(row.Cells["MaterialID"].Value);
            txtMaterialID.Text = key.ToString();
            Ui.SetCombo(cmbStudentID, row.Cells["StudentID"].Value);
            txtFilePath.Text = row.Cells["FilePath"].Value.ToString();
            txtDescription.Text = row.Cells["Description"].Value.ToString();
            Ui.SetCombo(cmbCourseID, row.Cells["CourseID"].Value);
            dtpUploadDate.Value = row.Cells["UploadDate"].Value == DBNull.Value ? DateTime.Today : (DateTime)row.Cells["UploadDate"].Value;
            txtUploadedBy.Text = row.Cells["UploadedBy"].Value.ToString();
        }

        private bool validationInputs(bool adding)
        {
            if (cmbStudentID.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter StudentID.");
                return false;
            }
            if (!int.TryParse(cmbStudentID.Text.Trim(), out int StudentIDValue))
            {
                Ui.Warn("StudentID must be a whole number.");
                return false;
            }
            if (txtFilePath.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter FilePath.");
                return false;
            }
            if (cmbCourseID.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter CourseID.");
                return false;
            }
            if (!int.TryParse(cmbCourseID.Text.Trim(), out int CourseIDValue))
            {
                Ui.Warn("CourseID must be a whole number.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validationInputs(true)) return;

                string Query = "INSERT INTO Materials (StudentID, FilePath, Description, CourseID, UploadDate, UploadedBy) VALUES (@StudentID, @FilePath, @Description, @CourseID, @UploadDate, @UploadedBy)";
                var parameters = new Dictionary<string, object>
                {
                    { "@StudentID", int.Parse(cmbStudentID.Text.Trim()) },
                    { "@FilePath", txtFilePath.Text.Trim() == "" ? null : txtFilePath.Text.Trim() },
                    { "@Description", txtDescription.Text.Trim() == "" ? null : txtDescription.Text.Trim() },
                    { "@CourseID", int.Parse(cmbCourseID.Text.Trim()) },
                    { "@UploadDate", dtpUploadDate.Value.Date },
                    { "@UploadedBy", txtUploadedBy.Text.Trim() == "" ? null : txtUploadedBy.Text.Trim() }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showMaterials();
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

                string Query = "UPDATE Materials SET StudentID = @StudentID, FilePath = @FilePath, Description = @Description, CourseID = @CourseID, UploadDate = @UploadDate, UploadedBy = @UploadedBy";
                var parameters = new Dictionary<string, object>
                {
                    { "@StudentID", int.Parse(cmbStudentID.Text.Trim()) },
                    { "@FilePath", txtFilePath.Text.Trim() == "" ? null : txtFilePath.Text.Trim() },
                    { "@Description", txtDescription.Text.Trim() == "" ? null : txtDescription.Text.Trim() },
                    { "@CourseID", int.Parse(cmbCourseID.Text.Trim()) },
                    { "@UploadDate", dtpUploadDate.Value.Date },
                    { "@UploadedBy", txtUploadedBy.Text.Trim() == "" ? null : txtUploadedBy.Text.Trim() }
                };
                Query += " WHERE MaterialID = @ID AND StudentID = @me";
                parameters.Add("@ID", key);
                parameters.Add("@me", Session.UserId);
                if (con.setData(Query, parameters) > 0)
                {
                    showMaterials();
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

                string Query = "DELETE FROM Materials WHERE MaterialID = @ID AND StudentID = @me";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key },
                    { "@me", Session.UserId }
                };
                con.setData(Query, parameters);
                showMaterials();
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
            txtMaterialID.Text = "";
            cmbStudentID.Text = Session.UserId.ToString();
            txtFilePath.Text = "";
            txtDescription.Text = "";
            cmbCourseID.SelectedIndex = -1;
            dtpUploadDate.Value = DateTime.Today;
            txtUploadedBy.Text = "";
            dgvData.ClearSelection();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                showMaterials();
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
                showMaterials(txtSearch.Text);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (!File.Exists(txtFilePath.Text)) { Ui.Warn("Select a row whose file exists on this computer."); return; }
            using (var dialog = new SaveFileDialog { FileName = Path.GetFileName(txtFilePath.Text) })
            {
                if (dialog.ShowDialog() == DialogResult.OK) Ui.Run(() => File.Copy(txtFilePath.Text, dialog.FileName, true));
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK) txtFilePath.Text = dialog.FileName;
            }
        }
    }
}
