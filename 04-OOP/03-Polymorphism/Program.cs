/*
 * Polymorphism
 * Industrial example: Maintenance cost for different machine types
 */

// ===== Create machines =====
var machines = new List<Machine>
{
    new CuttingMachine("Cutting A", 120, 5),      // blades
    new DrillingMachine("Drilling B", 80, 3),      // drill bits
    new WeldingMachine("Welding C", 60, 8),        // gas cylinders
    new CuttingMachine("Cutting D", 150, 2)
};

// ===== Polymorphic behavior: each machine calculates its own maintenance cost =====
Console.WriteLine("===== Maintenance Cost Report =====");
decimal totalMaintenance = 0m;

foreach (var machine in machines)
{
    decimal cost = machine.CalculateMaintenanceCost();
    totalMaintenance += cost;

    Console.WriteLine($"{machine.GetType().Name,-20} | {machine.Name,-15} | Cost: {cost,12:N0} IRR");
}

Console.WriteLine(new string('-', 60));
Console.WriteLine($"{"Total Maintenance",-40} | {totalMaintenance,12:N0} IRR");

// ===== Polymorphism with abstract methods =====
Console.WriteLine("\n===== Machine Details (Polymorphic) =====");
foreach (var machine in machines)
{
    machine.DisplayInfo();
    Console.WriteLine();
}

// ===== Overloading (compile-time polymorphism) =====
Console.WriteLine("===== Overloading Example =====");
var calc = new CostCalculator();
Console.WriteLine($"Add(int, int):       {calc.Add(5, 3)}");
Console.WriteLine($"Add(decimal, decimal): {calc.Add(5.5m, 3.2m)}");
Console.WriteLine($"Add(int, int, int):  {calc.Add(1, 2, 3)}");

// ===== Base abstract class =====
public abstract class Machine
{
    public string Name { get; set; }
    public int HourlyCapacity { get; set; }

    protected Machine(string name, int hourlyCapacity)
    {
        Name = name;
        HourlyCapacity = hourlyCapacity;
    }

    // abstract -> MUST be overridden
    public abstract decimal CalculateMaintenanceCost();

    // virtual -> CAN be overridden (default behavior)
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Machine: {Name}");
        Console.WriteLine($"  Hourly Capacity: {HourlyCapacity} units/hour");
        Console.WriteLine($"  Maintenance Cost: {CalculateMaintenanceCost():N0} IRR");
    }
}

// ===== Derived: CuttingMachine =====
public class CuttingMachine : Machine
{
    public int BladeCount { get; set; }
    public CuttingMachine(string name, int hourlyCapacity, int bladeCount) : base(name, hourlyCapacity)
    {
        BladeCount = bladeCount;
    }

    public override decimal CalculateMaintenanceCost()
    {
        // 500,000 per blade
        return BladeCount * 500000m;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("--- Cutting Machine ---");
        base.DisplayInfo();
        Console.WriteLine($"  Blades: {BladeCount}");
    }
}

// ===== Derived: DrillingMachine =====
public class DrillingMachine : Machine
{
    public int DrillBitCount { get; set; }

    public DrillingMachine(string name, int hourlyCapacity, int drillBitCount) : base(name, hourlyCapacity)
    {
        DrillBitCount = drillBitCount;
    }

    public override decimal CalculateMaintenanceCost()
    {
        // 750,000 per drill bit
        return DrillBitCount * 750000m;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("--- Drilling Machine ---");
        base.DisplayInfo();
        Console.WriteLine($"  Drill Bits: {DrillBitCount}");
    }
}

// ===== Derived: WeldingMachine =====
public class WeldingMachine : Machine
{
    public int GasCylinders { get; set;  }
    public WeldingMachine(string name, int hourlyCapacity, int gasCylinders)
        : base(name, hourlyCapacity)
    {
        GasCylinders = gasCylinders;
    }

    public override decimal CalculateMaintenanceCost()
    {
        // 1,200,000 per gas cylinder
        return GasCylinders * 1200000m;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine("--- Welding Machine ---");
        base.DisplayInfo();
        Console.WriteLine($"  Gas Cylinders: {GasCylinders}");
    }
}

// ===== Overloading example =====
public class CostCalculator
{
    public int Add(int a, int b) => a + b;
    public decimal Add(decimal a, decimal b) => a + b;
    public int Add(int a, int b, int c) => a + b + c;
}