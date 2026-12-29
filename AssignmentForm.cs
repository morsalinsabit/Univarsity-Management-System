using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UniversityManagementSystem
{
    public partial class AssignmentForm : Form
    {
        private Functions con;
        private int key = 0;

        public AssignmentForm()
        {
            InitializeComponent();
            con = new Functions();
            dgvData.CellClick += dgvData_CellClick;
            try
            {
                showAssignments();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void showAssignments(string search = "")
        {
            string Query = "SELECT AssignmentID, Title, CourseName, Details, Section, SubmissionDate FROM Assignments";
            var parameters = new Dictionary<string, object>();
            var where = new List<string>();
            where.Add("FacultyID = @owner");
            parameters.Add("@owner", Session.UserId);
            if (!string.IsNullOrWhiteSpace(search))
            {
                where.Add("(CONVERT(NVARCHAR(500), AssignmentID) LIKE @q OR CONVERT(NVARCHAR(500), Title) LIKE @q OR CONVERT(NVARCHAR(500), CourseName) LIKE @q OR CONVERT(NVARCHAR(500), Details) LIKE @q OR CONVERT(NVARCHAR(500), Section) LIKE @q OR CONVERT(NVARCHAR(500), SubmissionDate) LIKE @q)");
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
            key = Convert.ToInt32(row.Cells["AssignmentID"].Value);
            txtTitle.Text = row.Cells["Title"].Value.ToString();
            txtCourseName.Text = row.Cells["CourseName"].Value.ToString();
            txtDetails.Text = row.Cells["Details"].Value.ToString();
            txtSection.Text = row.Cells["Section"].Value.ToString();
            dtpSubmissionDate.Value = row.Cells["SubmissionDate"].Value == DBNull.Value ? DateTime.Today : (DateTime)row.Cells["SubmissionDate"].Value;
        }

        private bool validationInputs(bool adding)
        {
            if (txtTitle.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter Title.");
                return false;
            }
            if (txtCourseName.Text.Trim() == "")
            {
                Ui.Warn("Data missing!! Please enter CourseName.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!validationInputs(true)) return;

                string Query = "INSERT INTO Assignments (Title, CourseName, Details, Section, SubmissionDate, FacultyID) VALUES (@Title, @CourseName, @Details, @Section, @SubmissionDate, @FacultyID)";
                var parameters = new Dictionary<string, object>
                {
                    { "@Title", txtTitle.Text.Trim() == "" ? null : txtTitle.Text.Trim() },
                    { "@CourseName", txtCourseName.Text.Trim() == "" ? null : txtCourseName.Text.Trim() },
                    { "@Details", txtDetails.Text.Trim() == "" ? null : txtDetails.Text.Trim() },
                    { "@Section", txtSection.Text.Trim() == "" ? null : txtSection.Text.Trim() },
                    { "@SubmissionDate", dtpSubmissionDate.Value.Date },
                    { "@FacultyID", Session.UserId }
                };
                if (con.setData(Query, parameters) > 0)
                {
                    showAssignments();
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

                string Query = "UPDATE Assignments SET Title = @Title, CourseName = @CourseName, Details = @Details, Section = @Section, SubmissionDate = @SubmissionDate, FacultyID = @FacultyID";
                var parameters = new Dictionary<string, object>
                {
                    { "@Title", txtTitle.Text.Trim() == "" ? null : txtTitle.Text.Trim() },
                    { "@CourseName", txtCourseName.Text.Trim() == "" ? null : txtCourseName.Text.Trim() },
                    { "@Details", txtDetails.Text.Trim() == "" ? null : txtDetails.Text.Trim() },
                    { "@Section", txtSection.Text.Trim() == "" ? null : txtSection.Text.Trim() },
                    { "@SubmissionDate", dtpSubmissionDate.Value.Date },
                    { "@FacultyID", Session.UserId }
                };
                Query += " WHERE AssignmentID = @ID AND FacultyID = @me";
                parameters.Add("@ID", key);
                parameters.Add("@me", Session.UserId);
                if (con.setData(Query, parameters) > 0)
                {
                    showAssignments();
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

                string Query = "DELETE FROM Assignments WHERE AssignmentID = @ID AND FacultyID = @me";
                var parameters = new Dictionary<string, object>
                {
                    { "@ID", key },
                    { "@me", Session.UserId }
                };
                con.setData(Query, parameters);
                showAssignments();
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
            txtTitle.Text = "";
            txtCourseName.Text = "";
            txtDetails.Text = "";
            txtSection.Text = "";
            dtpSubmissionDate.Value = DateTime.Today;
            dgvData.ClearSelection();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                showAssignments();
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
                showAssignments(txtSearch.Text);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Nav.Go(this, new TeacherDashboard());
        }
    }
}
