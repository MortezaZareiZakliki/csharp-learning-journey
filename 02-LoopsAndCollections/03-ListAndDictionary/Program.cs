/*
 * List & Dictionary
 * Industrial example: Inventory & order management
 */

// ===== List<T>: dynamic collection of workstations =====
Console.WriteLine("===== Workstation List =====");
List<Workstation> workstations = [
    new() { Name = "Cutting", Status = "Active", HourlyCapacity = 120 },
    new() { Name = "Drilling", Status = "Active", HourlyCapacity = 80 },
    new() { Name = "Welding", Status = "Maintenance", HourlyCapacity = 60 }
];

// Add new workstation
workstations.Add(new Workstation { Name = "Painting", Status = "Active", HourlyCapacity = 100 });

// Iterate
foreach (var ws in workstations)
{
    Console.WriteLine($"{ws.Name,-15} | {ws.Status,-15} | {ws.HourlyCapacity,-3} units/hour");
}

// Count
Console.WriteLine($"Total workstations: {workstations.Count}");

// Find by condition (LINQ)
var activeWorkstations = workstations.Where(w => w.Status == "Active").ToList();
Console.WriteLine($"Active workstations: {activeWorkstations.Count}");

// Check existence
bool hasWelding = workstations.Any(w => w.Name == "Welding");
Console.WriteLine($"Has Welding: {hasWelding}");

// Remove
workstations.RemoveAll(w => w.Status == "Maintenance");
Console.WriteLine($"After removing maintenance: {workstations.Count}");

// ===== Dictionary<TKey, TValue>: inventory map =====
Console.WriteLine("\n===== Inventory Dictionary =====");
Dictionary<string, int> inventory = new()
{
    ["Gear"] = 120,
    ["Bearing"] = 200,
    ["Shaft"] = 75,
    ["Bolt"] = 500,
    ["Nut"] = 450,
};

// Access by key
Console.WriteLine($"Gear stock: {inventory["Gear"]}");

// Add or update
inventory["Gear"] = 150;   // update
inventory["Washer"] = 300; // add new

// Check existence
if (inventory.ContainsKey("Bolt"))
{
    Console.WriteLine($"Bolt stock: {inventory["Bolt"]}");
}

// TryGetValue (safe access)
if(inventory.TryGetValue("Shaft", out int shaftStock))
{
    Console.WriteLine($"Shaft stock: {shaftStock}");
}
else
{
    Console.WriteLine("Shaft not found");
}

// Iterate dictionary
Console.WriteLine("\n===== Inventory Items =====");
foreach (var (product, stock) in inventory)
{
    Console.WriteLine($"{product,-7}: {stock,-3} units");
}

// Remove
inventory.Remove("Washer");
Console.WriteLine($"\nAfter removing Washer: {inventory.Count}");


// ===== Combining List + Dictionary: order processing =====
Console.WriteLine("\n===== Order Processing (List + Dictionary) =====");
List<ProductionOrder> orders = [
    new() { Id = 1, ProductName = "Gear", Quantity = 50 },
    new() { Id = 2, ProductName = "Bearing", Quantity = 100 },
    new() { Id = 3, ProductName = "Shaft", Quantity = 30 },
    new() { Id = 4, ProductName = "Gear", Quantity = 60 }
];

// Check stock for each order
foreach (var order in orders)
{
    if (inventory.TryGetValue(order.ProductName, out int stock))
    {
        bool canFulfill = stock >= order.Quantity;
        Console.WriteLine($"Order #{order.Id} ({order.ProductName} x{order.Quantity}) - (stock={stock}): {(canFulfill ? "OK" : "Insufficient stock")}");
    }
    else
    {
        Console.WriteLine($"Order #{order.Id} ({order.ProductName}): product not found");
    }
}

// ===== Classes
public class Workstation {
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int HourlyCapacity { get; set; }
}

public class ProductionOrder
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}