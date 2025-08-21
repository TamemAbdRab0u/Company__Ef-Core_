using ITI___Ef_Core__Project_.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Xml.Schema;

class Program
{
    static void Main(string[] args)
    {
        using (var context = new AppDbContext())
        {
            Console.WriteLine("Choose an Operation From The Following:");
            Console.WriteLine("[1] => Add");
            Console.WriteLine("[2] => Edit");
            Console.WriteLine("[3] => Delete");
            Console.WriteLine("[4] => Display\n");

            var choice = Console.ReadLine();
            Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop - 1);
            Console.Write($"[{choice}]\n");

            // Add //
            if (choice == "1")
            {
                Console.WriteLine("\n[1] => Add Employee");
                Console.WriteLine("[2] => Add Department");
                Console.WriteLine("[3] => Add Project\n");

                var Choice = Console.ReadLine();
                Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop - 1);
                Console.Write($"[{Choice}]\n");

                switch (Choice)
                {
                    case "1":
                        AddEmployee();
                        break;
                    case "2":
                        AddDepartment();
                        break;
                    case "3":
                        AddProject();
                        break;
                }

                static void AddEmployee()
                {
                    var context = new AppDbContext();

                    Console.Write("\nEnter Employee Name:");
                    var Emp_Name = Console.ReadLine();

                    Console.WriteLine("\nDo You Want To Add This Employee To Department? (y/n)");
                    var yn = Console.ReadLine();
                    Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop - 1);
                    Console.Write($"[{yn}]\n");

                    if (yn == "y")
                    {
                        Console.WriteLine("\n- Choose Department -");
                        foreach (var item in context.Departments)
                        {
                            Console.WriteLine($"[{item.Id}]: {item.DeptName}");
                        }
                        var Dept_Id = int.Parse(Console.ReadLine());

                        context.Employees.Add(new Employee { EmpName = Emp_Name, DepartmentId = Dept_Id });
                        context.SaveChanges();
                    }
                    else
                    {
                        context.Employees.Add(new Employee { EmpName = Emp_Name, DepartmentId = null });
                        context.SaveChanges();
                    }
                }

                static void AddDepartment()
                {
                    var context = new AppDbContext();

                    Console.Write("\nEnter Department_Name:");
                    var Dept_Name = Console.ReadLine();

                    Console.Write("\nEnter Department_Manager:");
                    var Dept_Manager = Console.ReadLine();

                    context.Departments.Add(new Department { DeptName = Dept_Name, DeptManager = Dept_Manager });
                    context.SaveChanges();
                }

                static void AddProject()
                {
                    var context = new AppDbContext();

                    Console.Write("\nEnter Project Name: ");
                    var Project_Name = Console.ReadLine();

                    context.Projects.Add(new Project { Name = Project_Name });
                    context.SaveChanges();
                }

            }

            // Edit //
            if (choice == "2")
            {
                Console.WriteLine("\n[1] => Edit Employee");
                Console.WriteLine("[2] => Edit Department");
                Console.WriteLine("[3] => Edit Project\n");

                var Choice = Console.ReadLine();
                Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop - 1);
                Console.Write($"[{Choice}]\n");

                if (Choice == "1")
                {
                    Console.WriteLine("\n[1] => Edit Employee Data");
                    Console.WriteLine("[2] => Assign Emplopyee To Department");
                    Console.WriteLine("[3] => Assign Employee To Project");
                    Console.WriteLine("[4] => Remove Employee From Project\n");

                    var Choice2 = Console.ReadLine();
                    Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop - 1);
                    Console.Write($"[{Choice2}]\n");

                    switch (Choice2)
                    {
                        case "1":
                            EditEmpData();
                            break;
                        case "2":
                            AssignEmpToDept();
                            break;
                        case "3":
                            AssignEmpToProject();
                            break;
                        case "4":
                            RemoveEmpFromProject();
                            break;
                    }

                    static void EditEmpData()
                    {
                        var context = new AppDbContext();

                        Console.WriteLine("\nChoose Employee That You Want To Edit");
                        foreach (var emp in context.Employees)
                        {
                            Console.WriteLine($"[{emp.Id}]: {emp.EmpName}");
                        }

                        var Emp_Id = int.Parse(Console.ReadLine());

                        var Emp = context.Employees.FirstOrDefault(x => x.Id == Emp_Id);

                        Console.Write("\nEnter New Name:");
                        var Emp_Name = Console.ReadLine();
                        Emp.EmpName = Emp_Name;

                        Console.WriteLine("\n- Choose New Department -");
                        foreach (var dept in context.Departments)
                        {
                            Console.WriteLine($"[{dept.Id}]: {dept.DeptName}");
                        }
                        var Dept_Id = int.Parse(Console.ReadLine());
                        Emp.DepartmentId = Dept_Id;

                        context.SaveChanges();
                    }

                    static void AssignEmpToDept()
                    {
                        var context = new AppDbContext();

                        Console.WriteLine("\n- Choose Employee That You Want To Assign -");
                        foreach (var emp in context.Employees)
                        {
                            Console.WriteLine($"[{emp.Id}]: {emp.EmpName}");
                        }

                        var Emp_Id = int.Parse(Console.ReadLine());

                        var Emp = context.Employees.FirstOrDefault(x => x.Id == Emp_Id);

                        Console.WriteLine("\n- Choose Department To Assign In -");
                        foreach (var dept in context.Departments)
                        {
                            Console.WriteLine($"[{dept.Id}]: {dept.DeptName}");
                        }
                        var Dept_Id = int.Parse(Console.ReadLine());
                        Emp.DepartmentId = Dept_Id;

                        context.SaveChanges();
                    }

                    static void AssignEmpToProject()
                    {
                        var context = new AppDbContext();

                        Console.WriteLine("\n- Choose Employee That You Want To Assign -");
                        foreach (var emp in context.Employees)
                        {
                            Console.WriteLine($"[{emp.Id}]: {emp.EmpName}");
                        }

                        var Emp_Id = int.Parse(Console.ReadLine());

                        Console.WriteLine("\n- Choose Project To Assign In -");
                        foreach (var proj in context.Projects)
                        {
                            Console.WriteLine($"[{proj.Id}]: {proj.Name}");
                        }
                        var Project_Id = int.Parse(Console.ReadLine());

                        context.Emp_Projects.Add(new Emp_Project { EmployeeId = Emp_Id, ProjectId = Project_Id });
                        context.SaveChanges();
                    }

                    static void RemoveEmpFromProject()
                    {
                        var context = new AppDbContext();

                        Console.WriteLine("\n- Choose Employee That You Want To Remove -");

                        foreach (var emp in context.Emp_Projects.Include(x => x.Employee).Select(x => x.Employee).Distinct())
                        {
                            Console.WriteLine($"[{emp.Id}]: [{emp.EmpName}]");
                        }
                        var Emp_Id = int.Parse(Console.ReadLine());

                        var projects = context.Emp_Projects.Where(x => x.EmployeeId == Emp_Id).Include(x => x.Project);

                        Console.WriteLine("\n- Choose Which Project To Remove From -");
                        foreach (var emp in projects)
                        {
                            Console.WriteLine($"[{emp.ProjectId}]: [{emp.Project.Name}]");
                        }
                        var Project_Id = int.Parse(Console.ReadLine());

                        var Project = context.Emp_Projects.FirstOrDefault(x => x.EmployeeId == Emp_Id && x.ProjectId == Project_Id);
                        context.Emp_Projects.Remove(Project);
                        context.SaveChanges();
                    }


                }

                if (Choice == "2")
                {
                    Console.WriteLine("\n[1] => Edit Department Data");
                    Console.WriteLine("[2] => Assign Employee To Department\n");

                    var Choice2 = Console.ReadLine();
                    Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop - 1);
                    Console.Write($"[{Choice2}]\n");

                    switch (Choice2)
                    {
                        case "1":
                            EditDeptData();
                            break;
                        case "2":
                            AssignEmpToDept();
                            break;
                    }

                    static void EditDeptData()
                    {
                        var context = new AppDbContext();

                        Console.WriteLine("\n- Choose Department To Edit -");
                        foreach (var dept in context.Departments)
                        {
                            Console.WriteLine($"[{dept.Id}]:{dept.DeptName}");
                        }
                        var Dept_Id = int.Parse(Console.ReadLine());

                        var Dept = context.Departments.FirstOrDefault(x => x.Id == Dept_Id);

                        Console.Write("\nEnter New Name: ");
                        var Dept_Name = Console.ReadLine();
                        Console.Write("Enter New Manager: ");
                        var Dept_Manager = Console.ReadLine();

                        Dept.DeptName = Dept_Name;
                        Dept.DeptManager = Dept_Manager;

                        context.SaveChanges();
                    }

                    static void AssignEmpToDept()
                    {
                        var context = new AppDbContext();

                        Console.WriteLine("\n- Choose Employee That You Want To Assign -");
                        foreach (var emp in context.Employees)
                        {
                            Console.WriteLine($"[{emp.Id}]: {emp.EmpName}");
                        }

                        var Emp_Id = int.Parse(Console.ReadLine());

                        var Emp = context.Employees.FirstOrDefault(x => x.Id == Emp_Id);

                        Console.WriteLine("\n- Choose Department To Assign In -");
                        foreach (var dept in context.Departments)
                        {
                            Console.WriteLine($"[{dept.Id}]: {dept.DeptName}");
                        }
                        var Dept_Id = int.Parse(Console.ReadLine());
                        Emp.DepartmentId = Dept_Id;

                        context.SaveChanges();
                    }
                }

                if (Choice == "3")
                {
                    Console.WriteLine("\n[1] => Edit Project Data");
                    Console.WriteLine("[2] => Assign Employee To Project\n");

                    var Choice2 = Console.ReadLine();
                    Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop - 1);
                    Console.Write($"[{Choice2}]\n");

                    switch (Choice2)
                    {
                        case "1":
                            EditProjectData();
                            break;
                        case "2":
                            AssignEmpToProject();
                            break;
                    }

                    static void EditProjectData()
                    {
                        var context = new AppDbContext();

                        Console.WriteLine("\n- Choose Project To Edit -");
                        foreach (var project in context.Projects)
                        {
                            Console.WriteLine($"[{project.Id}]:{project.Name}");
                        }
                        var Project_Id = int.Parse(Console.ReadLine());

                        var Project = context.Projects.FirstOrDefault(x => x.Id == Project_Id);

                        Console.Write("\nEnter New Project Name: ");
                        var Project_Name = Console.ReadLine();

                        Project.Name = Project_Name;

                        context.SaveChanges();
                    }

                    static void AssignEmpToProject()
                    {
                        var context = new AppDbContext();

                        Console.WriteLine("\n- Choose Employee That You Want To Assign -");
                        foreach (var emp in context.Employees)
                        {
                            Console.WriteLine($"[{emp.Id}]: {emp.EmpName}");
                        }
                        var Emp_Id = int.Parse(Console.ReadLine());

                        Console.WriteLine("\n- Choose Project To Assign In -");
                        foreach (var project in context.Projects)
                        {
                            Console.WriteLine($"[{project.Id}]: {project.Name}");
                        }
                        var Project_Id = int.Parse(Console.ReadLine());

                        context.Emp_Projects.Add(new Emp_Project { EmployeeId = Emp_Id, ProjectId = Project_Id });
                        context.SaveChanges();
                    }
                }
            }

            // Remove //
            if (choice == "3")
            {
                Console.WriteLine("\n[1] => Delete Employee");
                Console.WriteLine("[2] => Delete Department");
                Console.WriteLine("[3] => Delete Project\n");

                var Choice = Console.ReadLine();
                Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop - 1);
                Console.Write($"[{Choice}]\n");

                switch (Choice)
                {
                    case "1":
                        RemoveEmployee();
                        break;
                    case "2":
                        RemoveDepartment();
                        break;
                    case "3":
                        RemoveProject();
                        break;
                }

                static void RemoveEmployee()
                {
                    var context = new AppDbContext();

                    Console.WriteLine("\n- Choose Employee To Delete -");
                    foreach (var emp in context.Employees)
                    {
                        Console.WriteLine($"[{emp.Id}]:{emp.EmpName}");
                    }
                    Console.WriteLine();
                    var Emp_Id = int.Parse(Console.ReadLine());

                    var Emp = context.Employees.FirstOrDefault(x => x.Id == Emp_Id);
                    context.Employees.Remove(Emp);
                    context.SaveChanges();
                }

                static void RemoveDepartment()
                {
                    var context = new AppDbContext();

                    Console.WriteLine("\n- Choose Department To Delete -");
                    foreach (var dept in context.Departments)
                    {
                        Console.WriteLine($"[{dept.Id}]:{dept.DeptName}");
                    }
                    Console.WriteLine();
                    var dept_Id = int.Parse(Console.ReadLine());

                    var Dept = context.Departments.FirstOrDefault(x => x.Id == dept_Id);
                    context.Departments.Remove(Dept);
                    context.SaveChanges();
                }

                static void RemoveProject()
                {
                    var context = new AppDbContext();

                    Console.WriteLine("\n- Choose Project To Delete -");
                    foreach (var project in context.Projects)
                    {
                        Console.WriteLine($"[{project.Id}]:{project.Name}");
                    }
                    Console.WriteLine();
                    var project_Id = int.Parse(Console.ReadLine());

                    var Project = context.Projects.FirstOrDefault(x => x.Id == project_Id);
                    context.Projects.Remove(Project);
                    context.SaveChanges();
                }
            }

            // Display //
            if (choice == "4")
            {
                Console.WriteLine("\n[1] => Dsiplay Employee");
                Console.WriteLine("[2] => Dsiplay Department");
                Console.WriteLine("[3] => Dsiplay Project\n");

                var Choice = Console.ReadLine();
                Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop - 1);
                Console.Write($"[{Choice}]\n");

                switch (Choice)
                {
                    case "1":
                        DsiplayEmployees();
                        break;
                    case "2":
                        DsiplayDepartments();
                        break;
                    case "3":
                        DsiplayProjects();
                        break;
                }

                static void DsiplayEmployees()
                {
                    Console.Clear();
                    var context = new AppDbContext();

                    var Employees = context.Employees.Include(e => e.Department).Include(e => e.Emp_Projects).ThenInclude(ep => ep.Project).ToList();

                    Console.WriteLine("\n- Employees List -");
                    Console.WriteLine("------------------");
                    foreach (var emp in Employees)
                    {
                        Console.WriteLine($"Id: {emp.Id}");
                        Console.WriteLine($"Name: {emp.EmpName}");
                        Console.WriteLine($"Department: {emp.Department.DeptName}");
                        Console.WriteLine("- Projects -");
                        foreach (var project in emp.Emp_Projects.Select(x => x.Project))
                        {
                            Console.WriteLine($"=>{project.Name}");
                        }

                        Console.WriteLine("--------------------");
                    }
                }

                static void DsiplayDepartments()
                {
                    Console.Clear();
                    var context = new AppDbContext();

                    var Departments = context.Departments.Include(x => x.Employees).ToList();
                    Console.WriteLine("\n- Departments List -");
                    Console.WriteLine("------------------");
                    foreach (var dept in Departments)
                    {
                        Console.WriteLine($"ID: {dept.Id}");
                        Console.WriteLine($"Name: {dept.DeptName}");

                        Console.WriteLine("- Employees -");
                        foreach (var emp in dept.Employees)
                        {
                            Console.WriteLine($"{emp.EmpName}");
                        }
                        Console.WriteLine("--------------------");
                    }
                }

                static void DsiplayProjects()
                {
                    Console.Clear();
                    var context = new AppDbContext();

                    var Projects = context.Projects.Include(x => x.Emp_Projects).ThenInclude(x => x.Employee).ToList();
                    Console.WriteLine("\n- Projects List -");
                    Console.WriteLine("------------------");
                    foreach (var project in Projects)
                    {
                        Console.WriteLine($"ID: {project.Id}");
                        Console.WriteLine($"Name: {project.Name}");

                        Console.WriteLine("- Employees -");
                        foreach (var emp in project.Emp_Projects.Select(x => x.Employee))
                        {
                            Console.WriteLine($"{emp.EmpName}");
                        }
                        Console.WriteLine("--------------------");
                    }
                }
            }
        }
    }
}