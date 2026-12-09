using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Week4_Prototype
{
    public partial class Form2 : Form
    {
        private readonly StudentRepository repository =
            new StudentRepository();
        public Form2()
        {
            InitializeComponent();
        }

        private void LoadStudents()
        {
            try
            {
                dgvStudents.DataSource = repository.GetAll();

                lblStatus.Text = "Status: Records loaded successfully.";
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Unable to load student records. Please check the database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                lblStatus.Text = "Status: Database error.";
            }
        }

        private void ClearFields()
        {
            txtStudentId.Clear();
            txtFullName.Clear();
            txtCourse.Clear();
            txtYearLevel.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string course = txtCourse.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show(
                    "Please enter a student name.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtFullName.Focus();
                return;
            }

            if (fullName.Length > 100)
            {
                MessageBox.Show(
                    "The student name cannot exceed 100 characters.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtFullName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(course))
            {
                MessageBox.Show(
                    "Please enter a course.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtCourse.Focus();
                return;
            }

            if (course.Length > 20)
            {
                MessageBox.Show(
                    "The course cannot exceed 20 characters.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtCourse.Focus();
                return;
            }

            if (!int.TryParse(txtYearLevel.Text, out int yearLevel))
            {
                MessageBox.Show(
                    "Year level must be a number.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtYearLevel.Focus();
                return;
            }

            if (yearLevel < 1 || yearLevel > 4)
            {
                MessageBox.Show(
                    "Year level must be between 1 and 4.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtYearLevel.Focus();
                return;
            }

            Student student = new Student
            {
                FullName = fullName,
                Course = course,
                YearLevel = yearLevel
            };

            try
            {
                int rowsAffected = repository.Add(student);

                if (rowsAffected == 1)
                {
                    MessageBox.Show(
                        "Student added successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadStudents();

                    ClearFields();
                }
                else
                {
                    lblStatus.Text = "Status: No student was added.";
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Unable to add the student. Please check the database connection and try again.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                lblStatus.Text = "Status: Database error.";
            }
        }

        private void btnGetAll_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private int? GetSelectedStudentId()
        {
            if (dgvStudents.CurrentRow == null)
            {
                return null;
            }

            object value =
                dgvStudents.CurrentRow.Cells["StudentId"].Value;

            if (value == null)
            {
                return null;
            }

            if (!int.TryParse(value.ToString(), out int studentId))
            {
                return null;
            }

            return studentId;
        }

        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                return;
            }

            txtStudentId.Text =
                dgvStudents.CurrentRow.Cells["StudentId"].Value?.ToString() ?? "";

            txtFullName.Text =
                dgvStudents.CurrentRow.Cells["FullName"].Value?.ToString() ?? "";

            txtCourse.Text =
                dgvStudents.CurrentRow.Cells["Course"].Value?.ToString() ?? "";

            txtYearLevel.Text =
                dgvStudents.CurrentRow.Cells["YearLevel"].Value?.ToString() ?? "";
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int? selectedId = GetSelectedStudentId();

            if (selectedId == null)
            {
                MessageBox.Show(
                    "Please select a student to update.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            string fullName = txtFullName.Text.Trim();
            string course = txtCourse.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                fullName.Length > 100)
            {
                MessageBox.Show(
                    "Please enter a valid student name.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (string.IsNullOrWhiteSpace(course) ||
                course.Length > 20)
            {
                MessageBox.Show(
                    "Please enter a valid course.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!int.TryParse(txtYearLevel.Text, out int yearLevel) ||
                yearLevel < 1 ||
                yearLevel > 4)
            {
                MessageBox.Show(
                    "Year level must be a number between 1 and 4.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            Student student = new Student
            {
                StudentId = selectedId.Value,
                FullName = fullName,
                Course = course,
                YearLevel = yearLevel
            };

            try
            {
                int rowsAffected = repository.Update(student);

                if (rowsAffected == 1)
                {
                    MessageBox.Show(
                        "Student updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadStudents();
                }
                else
                {
                    MessageBox.Show(
                        "No student was updated. The selected record may no longer exist.",
                        "Update Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Unable to update the student. Please check the database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int? selectedId = GetSelectedStudentId();

            if (selectedId == null)
            {
                MessageBox.Show(
                    "Please select a student to delete.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete the selected student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int rowsAffected = repository.Delete(selectedId.Value);

                if (rowsAffected == 1)
                {
                    MessageBox.Show(
                        "Student deleted successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadStudents();

                    ClearFields();
                }
                else
                {
                    MessageBox.Show(
                        "No student was deleted. The selected record may no longer exist.",
                        "Delete Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Unable to delete the student. Please check the database connection.",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
