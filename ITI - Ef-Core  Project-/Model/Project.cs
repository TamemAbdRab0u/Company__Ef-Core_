using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI___Ef_Core__Project_.Model
{
    internal class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Emp_Project> Emp_Projects { get; set; }
    }
}
