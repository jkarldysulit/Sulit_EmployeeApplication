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
        }


 
       
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                emp.EmployeeID = txtEmployeeID.Text;
                emp.FirstName = txtFirstName.Text;
                emp.LastName = txtLastName.Text;
                emp.Position = txtPosition.Text;

                DataTable dt = new DataTable();
                dgvEmployeeList.Columns.Add("EmployeeID", "Employee ID");
                dgvEmployeeList.Columns.Add("FirstName", "First Name");
                dgvEmployeeList.Columns.Add("LastName", "Last Name");
                dgvEmployeeList.Columns.Add("Position", "Position");

                dgvEmployeeList.Rows.Add(emp.EmployeeID, emp.FirstName, emp.LastName, emp.Position);





            }
            catch (ArgumentNullException ex) { MessageBox.Show("Input cannot be null.\n\nDetails: " + ex.Message, "Null Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            catch (ArgumentOutOfRangeException ex) { MessageBox.Show("Input is out of range.\n\nDetails: " + ex.Message, "Out of Range Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            catch (FormatException ex) { MessageBox.Show("Invalid format.\n\nDetails: " + ex.Message, "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            catch (ArgumentException ex) { MessageBox.Show("Invalid input.\n\nDetails: " + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            catch (Exception ex) { MessageBox.Show("Unexpected error.\n\nDetails: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
    }


