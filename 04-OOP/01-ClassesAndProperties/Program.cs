/*
 * Classes & Properties
 * Industrial example: Machine class with validation
 */

// ===== Create machines =====
var machine1 = new Machine("Cutting Machine", 120);
var machine2 = new Machine("Drilling Machine", 80);
var machine3 = new Machine("Welding Machine", 60);

// ===== Use properties and methods =====
Console.WriteLine("===== Machine Information =====");
machine1.DisplayInfo();
machine2.DisplayInfo();
machine3.DisplayInfo();

// ===== Start / Stop =====
Console.WriteLine("\n===== Start / Stop =====");
machine1.Start();
machine1.Start();
machine2.Start();
machine2.Stop();

// ===== Validation in setter =====
Console.WriteLine("\n===== Property Validation =====");
machine1.HourlyCapacity = -50; // invalid → rejected
machine1.HourlyCapacity = 150; // valid → accepted
Console.WriteLine($"Machine1 capacity: {machine1.HourlyCapacity}");

// ===== Computed Property =====
Console.WriteLine("\n===== Computed Property =====");
Console.WriteLine($"Machine1 daily capacity (8h): {machine1.DailyCapacity} units");

// ===== Read-only Property =====
Console.WriteLine("\n===== Read-only Property =====");
Console.WriteLine($"Machine1 total produced: {machine1.TotalProduced}");

// ===== Object Initializer =====
Console.WriteLine("\n===== Object Initializer =====");
var machine4 = new Machine("Painting Machine", 100)
{
    Status = MachineStatus.Active,
    TotalProduced = 500
};
machine4.DisplayInfo();

// ===== Class Definition =====
public class Machine
{
    // ===== Private fields (backing fields) =====
    private int _hourlyCapacity;
    private bool _isRunning;

    // ===== Properties =====
    public string Name { get; set; }
    public MachineStatus Status { get; set; }
    public int TotalProduced { get; set; }

    // Property with validation in setter
    public int HourlyCapacity {
        get => _hourlyCapacity;
        set
        {
            if(value < 0)
            {
                Console.WriteLine($"[Warning] Invalid capacity: {value}. Must be >= 0.");
                return;
            }
            _hourlyCapacity = value;
        }
    }

    // Read-only property
    public bool IsRunning => _isRunning;
    public int DailyCapacity => _hourlyCapacity * 8;

    // ===== Constructor =====
    public Machine(string name, int hourlyCapacity)
    {
        Name = name;
        HourlyCapacity = hourlyCapacity;
        Status = MachineStatus.Offline;
        TotalProduced = 0;
        _isRunning = false;
    }

    // ===== Methods =====
    public void Start()
    {
        if (_isRunning)
        {
            Console.WriteLine($"{Name} is already running.");
            return;
        }
        _isRunning = true;
        Status = MachineStatus.Active;
        Console.WriteLine($"{Name} started.");
    }

    public void Stop()
    {
        if(!_isRunning)
        {
            Console.WriteLine($"{Name} is already stopped.");
            return;
        }
        _isRunning = false;
        Status = MachineStatus.Offline;
        Console.WriteLine($"{Name} stopped.");
    }

    public void DisplayInfo()
    {
        Console.WriteLine($" Machine: {Name}");
        Console.WriteLine($"  Status: {Status}");
        Console.WriteLine($"  Hourly Capacity: {HourlyCapacity} units/hour");
        Console.WriteLine($"  Daily Capacity: {DailyCapacity} units/day");
        Console.WriteLine($"  Total Produced: {TotalProduced} units");
        Console.WriteLine();
    }
}

// ===== Enum for machine status =====
public enum MachineStatus
{
    Offline,
    Active,
    Maintenance
}