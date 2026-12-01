/*
 * Enums
 * Industrial example: Machine status, shift types, and flags
 */

// ===== Basic enum =====
Console.WriteLine("===== Basic Enum =====");
MachineStatus status1 = MachineStatus.Active;
MachineStatus status2 = MachineStatus.Maintenance;

Console.WriteLine($"Status 1: {status1}");
Console.WriteLine($"Status 2: {status2}");
Console.WriteLine($"Status 1 (int): {(int)status1}");
Console.WriteLine($"Status 2 (int): {(int)status2}");

// ===== Enum with explicit values =====
Console.WriteLine("\n===== Enum with Explicit Values =====");
Console.WriteLine($"Offline = {(int)MachineStatus.Offline}");
Console.WriteLine($"Active = {(int)MachineStatus.Active}");
Console.WriteLine($"Maintenance = {(int)MachineStatus.Maintenance}");

// ===== Parsing enum from string =====
Console.WriteLine("\n===== Parse Enum from String =====");
string input = "Maintenance";
if (Enum.TryParse<MachineStatus>(input, out var parsedStatus))
{
    Console.WriteLine($"Parsed '{input}' -> {parsedStatus} ({(int)parsedStatus})");
}
else
{
    Console.WriteLine($"Invalid status: '{input}'");
}

string invalidInput = "Broken";
if (Enum.TryParse<MachineStatus>(invalidInput, out var parsedInvalid))
{
    Console.WriteLine($"Parsed '{invalidInput}' -> {parsedInvalid}");
}
else
{
    Console.WriteLine($"Invalid status: '{invalidInput}'");
}

// ===== Iterate enum values =====
Console.WriteLine("\n===== Iterate Enum Values =====");
foreach (var s in Enum.GetValues<MachineStatus>())
{
    Console.WriteLine($"{s} = {(int)s}");
}

Console.WriteLine("\n--- Enum Names ---");
foreach (var name in Enum.GetNames<MachineStatus>())
{
    Console.WriteLine(name);
}

// ===== Check if value is defined =====
Console.WriteLine("\n===== IsDefined Check =====");
int value = 2;
if (Enum.IsDefined(typeof(MachineStatus), value))
{
    Console.WriteLine($"{value} is a valid status: {(MachineStatus)value}");
}
else
{
    Console.WriteLine($"{value} is NOT a valid status");
}

// ===== Enum in switch =====
Console.WriteLine("\n===== Enum in Switch =====");
MachineStatus currentStatus = MachineStatus.Maintenance;
string action = currentStatus switch
{
    MachineStatus.Offline => "Start the machine",
    MachineStatus.Active => "Monitor production",
    MachineStatus.Maintenance => "Schedule repair",
    _ => "Unknown status"
};
Console.WriteLine($"Status: {currentStatus} -> Action: {action}");

// ===== Shift enum =====
Console.WriteLine("\n===== Shift Enum =====");
Shift shift = Shift.Evening;
Console.WriteLine($"Shift: {shift}");
Console.WriteLine($"Shift (int): {(int)shift}");

// ===== [Flags] enum =====
Console.WriteLine("\n===== [Flags] Enum =====");
MachineCapabilities capabilities = MachineCapabilities.Cutting | MachineCapabilities.Drilling;
Console.WriteLine($"Capabilities: {capabilities}");
Console.WriteLine($"Has Cutting: {capabilities.HasFlag(MachineCapabilities.Cutting)}");
Console.WriteLine($"Has Welding: {capabilities.HasFlag(MachineCapabilities.Welding)}");

// Add a flag
capabilities |= MachineCapabilities.Welding;
Console.WriteLine($"After adding Welding: {capabilities}");

// Remove a flag
capabilities &= ~MachineCapabilities.Drilling;
Console.WriteLine($"After removing Drilling: {capabilities}");

// ===== Machine class using enum =====
Console.WriteLine("\n===== Machine with Enum =====");
var machine = new Machine("Cutting A", MachineStatus.Active);
machine.DisplayInfo();
machine.ChangeStatus(MachineStatus.Maintenance);
machine.DisplayInfo();

// ===== Enum Definitions =====
public enum MachineStatus
{ 
    Offline = 0,
    Active = 1,
    Maintenance = 2
}

public enum Shift
{
    Morning = 1,
    Evening = 2,
    Night = 3
}

[Flags]
public enum MachineCapabilities
{
    None = 0,
    Cutting = 1,      // 2^0
    Drilling = 2,     // 2^1
    Welding = 4,      // 2^2
    Painting = 8,     // 2^3
    All = Cutting | Drilling | Welding | Painting
}

// ===== Machine class =====
public class Machine
{
    public string Name { get; set; }
    public MachineStatus Status { get; set; }

    public Machine(string name, MachineStatus status)
    {
        Name = name;
        Status = status;
    }

    public void ChangeStatus(MachineStatus newStatus)
    {
        Status = newStatus;
        Console.WriteLine($"{Name} status changed to {Status}");
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Machine: {Name}");
        Console.WriteLine($"  Status: {Status} ({(int)Status})");
    }
}