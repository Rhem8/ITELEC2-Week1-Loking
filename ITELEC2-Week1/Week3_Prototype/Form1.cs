namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            string studentName = txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(studentName))
            {
                MessageBox.Show(
                    "Please enter a student name.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                lblStatus.Text = "Status: Please enter a student name.";
                txtName.Focus();

                return;
            }

            lstQueue.Items.Add(studentName);

            txtName.Clear();

            lblStatus.Text = "Status: Student added successfully.";

            txtName.Focus();
        }

        private void btnRemove_Click_1(object sender, EventArgs e)
        {
            if (lstQueue.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a student to remove.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                lblStatus.Text = "Status: No student selected.";
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove the selected student?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                lstQueue.Items.RemoveAt(lstQueue.SelectedIndex);

                lblStatus.Text = "Status: Student removed successfully.";
            }
            else
            {
                lblStatus.Text = "Status: Removal cancelled.";
            }
        }
    }
}
