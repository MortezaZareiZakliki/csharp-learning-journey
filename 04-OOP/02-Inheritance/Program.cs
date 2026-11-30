/*
 * Inheritance
 * Industrial example: Employee hierarchy
 */

// ===== Create employees =====
var operator1 = new Operator("Mohsen Ramazani", 101, 8, 250000m);
var operator2 = new Operator("Sara Ahmadi", 102, 10, 250000m);
var supervisor1 = new Supervisor("Morteza Zarei Zakliki", 201, 12, 500000m, 5);
var supervisor2 = new Supervisor("Maryam Hosseini", 202, 9, 500000m, 3);

// ===== Polymorphism via base class =====
Console.WriteLine("===== Employee Payroll =====");
List<Employee> employees = [operator1, operator2, supervisor1, supervisor2];

foreach (var employee in employees)
{
    employee.DisplayInfo();
    Console.WriteLine($"  Salary: {employee.CalculateSalary():N0} IRR");
    Console.WriteLine();
}

// ===== Type checking =====
Console.WriteLine("===== Type Checking =====");
foreach (var employee in employees)
{
    if (employee is Supervisor sup)
    {
        Console.WriteLine($"{sup.Name} is a Supervisor managing {sup.TeamSize} people.");
    }
    else if (employee is Operator op)
    {
        Console.WriteLine($"{op.Name} is an Operator.");
    }
}

// ===== Base class =====
public abstract class Employee
{
    public string Name { get; set; }
    public int EmployeeId { get; set; }
    public int HoursWorked { get; set; }
    public decimal HourlyRate { get; set; }

    protected Employee(string name, int employeeId, int hoursWorked, decimal hourlyRate)
    {
        Name = name;
        EmployeeId = employeeId;
        HoursWorked = hoursWorked;
        HourlyRate = hourlyRate;
    }

    // virtual -> can be overridden
    public virtual decimal CalculateSalary()
    {
        return HoursWorked * HourlyRate;
    }

    // virtual -> can be overridden
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Employee: {Name} (ID: {EmployeeId})");
        Console.WriteLine($"  Hours Worked: {HoursWorked}");
        Console.WriteLine($"  Hourly Rate: {HourlyRate:N0} IRR");
    }
}

// ===== Derived class: operator =====
public class Operator : Employee
{
    public Operator(string name, int employeeId, int hoursWorked, decimal hourlyRate) : base(name, employeeId, hoursWorked, hourlyRate)
    {
    }

    // override -> specialized salaray
    public override decimal CalculateSalary()
    {
        // base salary + 10% overtime bonus
        return base.CalculateSalary() * 1.10m;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("--- Operator ---");
        base.DisplayInfo();
    }
}

// ===== Derived class: Supervisor =====
public class Supervisor : Employee
{
    public int TeamSize { get; set; }
    public decimal Bonus { get; set; }

    public Supervisor(string name, int employeeId, int hoursWorked, decimal hourlyRate, int teamSize)
            : base(name, employeeId, hoursWorked, hourlyRate)
    {
        TeamSize = teamSize;
        Bonus = 2000000m;   // fixed bonus for supervisors
    }

    public override decimal CalculateSalary()
    {
        // base salary + bonus
        return base.CalculateSalary() + Bonus;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("--- Supervisor ---");
        base.DisplayInfo();
        Console.WriteLine($"  Team Size: {TeamSize}");
        Console.WriteLine($"  Bonus: {Bonus:N0} IRR");
    }
}