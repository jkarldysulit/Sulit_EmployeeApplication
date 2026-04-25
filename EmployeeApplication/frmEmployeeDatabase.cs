using EmployeeNameSpace;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplication
{
    public partial class frmEmployeeDatabase : Form
    {
        Employee emp = new Employee();

        public frmEmployeeDatabase()
        {
            InitializeComponent();

            dgvEmployeeList.Columns.Add("EmployeeID", "Employee ID");
            dgvEmployeeList.Columns.Add("FirstName", "First Name");
            dgvEmployeeList.Columns.Add("LastName", "Last Name");
            dgvEmployeeList.Columns.Add("Position", "Position");

            dgvEmployeeList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ResetHighlights()
        {
            txtEmployeeID.BackColor = Color.White;
            txtFirstName.BackColor = Color.White;
            txtLastName.BackColor = Color.White;
            txtPosition.BackColor = Color.White;
        }

        private bool ValidateInputs()
        {
            ResetHighlights();
            List<string> errors = new List<string>();

            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                txtEmployeeID.BackColor = Color.MistyRose;
                errors.Add("Employee ID is required.");
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(txtEmployeeID.Text.Trim(), @"^\d+$"))
            {
                txtEmployeeID.BackColor = Color.MistyRose;
                errors.Add("Employee ID must contain numbers only.");
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                txtLastName.BackColor = Color.MistyRose;
                errors.Add("Last Name is required.");
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(txtLastName.Text.Trim(), @"^[a-zA-Z\s]+$"))
            {
                txtLastName.BackColor = Color.MistyRose;
                errors.Add("Last Name must contain letters only.");
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                txtFirstName.BackColor = Color.MistyRose;
                errors.Add("First Name is required.");
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(txtFirstName.Text.Trim(), @"^[a-zA-Z\s]+$"))
            {
                txtFirstName.BackColor = Color.MistyRose;
                errors.Add("First Name must contain letters only.");
            }

            if (string.IsNullOrWhiteSpace(txtPosition.Text))
            {
                txtPosition.BackColor = Color.MistyRose;
                errors.Add("Position is required.");
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(txtPosition.Text.Trim(), @"^[a-zA-Z\s]+$"))
            {
                txtPosition.BackColor = Color.MistyRose;
                errors.Add("Position must contain letters only.");
            }

            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors), "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs()) return;

                emp.EmployeeID = txtEmployeeID.Text.Trim();
                emp.FirstName = txtFirstName.Text.Trim();
                emp.LastName = txtLastName.Text.Trim();
                emp.Position = txtPosition.Text.Trim();

                dgvEmployeeList.Rows.Add(emp.EmployeeID, emp.FirstName, emp.LastName, emp.Position);

                ResetHighlights();
                txtEmployeeID.Clear();
                txtFirstName.Clear();
                txtLastName.Clear();
                txtPosition.Clear();
            }
            catch (ArgumentNullException ex) { 
                MessageBox.Show("Input cannot be null.\n\nDetails: " + ex.Message, "Null Error", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }

            catch (ArgumentOutOfRangeException ex) {
                MessageBox.Show("Input is out of range.\n\nDetails: " + ex.Message, "Out of Range Error", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }

            catch (FormatException ex) {
                MessageBox.Show("Invalid format.\n\nDetails: " + ex.Message, "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }

            catch (ArgumentException ex) {
                MessageBox.Show("Invalid input.\n\nDetails: " + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }

            catch (Exception ex) {
                MessageBox.Show("Unexpected error.\n\nDetails: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }
        }
    }
}