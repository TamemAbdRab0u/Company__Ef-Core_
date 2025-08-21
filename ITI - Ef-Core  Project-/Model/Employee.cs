using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI___Ef_Core__Project_.Model
{
    internal class Employee
    {
        public int Id { get; set; }
        public string EmpName { get; set; }

        public int? DepartmentId { get; set; }
        public Department Department { get; set; }

        public List<Emp_Project> Emp_Projects { get; set; }
    }
}
