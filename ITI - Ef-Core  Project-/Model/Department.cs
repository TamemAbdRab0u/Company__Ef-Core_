using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI___Ef_Core__Project_.Model
{
    internal class Department
    {
        public int Id { get; set; }
        public string DeptName { get; set; }
        public string DeptManager {  get; set; }

        public List<Employee> Employees { get; set; }
    }
}
