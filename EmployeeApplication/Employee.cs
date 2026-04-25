using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeNameSpace
{
    public class Employee
    {
    
        private string employeeID;
        private string firstName;
        private string lastName;
        private string position;

        public Employee()
        {
            this.employeeID = "";
            this.firstName = "";
            this.lastName = "";
            this.position = "";
        }

        

        public Employee(string employeeID, string firstName, string lastName)
        {
            this.employeeID = employeeID;
            this.firstName = firstName;
            this.lastName = lastName;
        }

        public Employee(string employeeID, string firstName, string lastName, string position)
        {
            this.employeeID = employeeID;
            this.firstName = firstName;
            this.lastName = lastName;
            this.position = position;
        }

        public string EmployeeID
        {
            get { return employeeID; }
            set { this.employeeID = value; }
        }

        public string FirstName
        {
            get { return firstName; }
            set { this.firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { this.lastName = value; }
        }

        public string Position
        {
            get { return position; }
            set { this.position = value; }
        }

        
    }
}
