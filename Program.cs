using LINQ;

public class Program
{
    public static void Main(string[] args)
    {
        List<Employee> employees = new List<Employee>{
            new Employee { Id = 1, Name = "Anna García", HireDate = new DateTime(2015, 6, 15), Salary = 30000, Department = "IT" },
            new Employee { Id = 2, Name = "Carles Martínez", HireDate = new DateTime(2018, 3, 10), Salary = 28000, Department = "Marketing" },
            new Employee { Id = 3, Name = "Laura López", HireDate = new DateTime(2010, 11, 5), Salary = 35000, Department = "IT" },
            new Employee { Id = 5, Name = "Marta Sánchez", HireDate = new DateTime(2012, 7, 30), Salary = 40000, Department = "RRHH" },
            new Employee { Id = 5, Name = "Marta Sánchez", HireDate = new DateTime(2012, 7, 30), Salary = 40000, Department = "RRHH" },
        };

        List<SalesEmployee> salesEmployees = new List<SalesEmployee>{
            new SalesEmployee { Id = 4, Name = "Pere Navarro", HireDate = new DateTime(2020, 1, 20), Salary = 25000, Department = "Vendes", SalesAmount = 150000, SalesCount = 30 },
            new SalesEmployee { Id = 6, Name = "Jordi Vidal", HireDate = new DateTime(2019, 5, 12), Salary = 27000, Department = "Vendes", SalesAmount = 200000, SalesCount = 45 },
            new SalesEmployee { Id = 7, Name = "Sílvia Puig", HireDate = new DateTime(2017, 9, 8), Salary = 32000, Department = "Vendes", SalesAmount = 180000, SalesCount = 38 },
        };


        employees.ForEach(e => Console.WriteLine(e.Name));

        employees.ForEach(e => e.Salary *= 1.10m);

        Employee first = employees.First(e => e.Department == "IT");

        Console.WriteLine($"Employe con ID 3: {employees.Single(e => e.Id == 3).Name}");

        Console.WriteLine(employees.Any(e => e.Department == "RRHH") ? "Hi ha empleats al departament de RRHH" : "No hi ha empleats al departament de RRHH");


        List<string> nomEmpleats = employees.Select(e => e.Name).ToList();

        nomEmpleats.ForEach(e => Console.WriteLine(e));

        var empleatsIT = employees.Where(e => e.Department == "IT" || e.Department == "Marketing").ToList();

        Console.WriteLine("Lista empleats de IT");
        empleatsIT.ForEach(e => Console.WriteLine(e.Name));

        empleatsIT.OrderBy(e => e.HireDate)
            .ToList()
            .ForEach(e => Console.WriteLine($"{e.Name} - {e.HireDate.ToShortDateString()}"));


        var employeesByDept = employees.GroupBy(e => e.Department);
           
        foreach(var group in employeesByDept)
        {
            Console.WriteLine($"Departament:{group.Key}");
            group.ToList().ForEach(e => Console.WriteLine(e.Name));
        }

        Console.WriteLine(employees.Sum(e => e.Salary));

        Console.WriteLine(employees.Max(e => e.Salary));

        var newestEmployees = employees.OrderByDescending(e => e.HireDate).Take(3).ToList();

        newestEmployees.ForEach(e => Console.WriteLine($"{e.Name} - {e.HireDate.ToShortDateString()}"));

    }
}