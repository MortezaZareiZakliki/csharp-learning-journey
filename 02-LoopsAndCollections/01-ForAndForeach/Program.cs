/*
 * Loops: for & foreach
 * Industrial example: Processing production orders & workstation analysis
 */

// ===== Input Data: List of production orders =====
List<ProductionOrder> productionOrders =
[
    new() { Id = 1, ProductName = "Gear", Quantity = 120, UnitPrice = 85000m },
    new() { Id = 2, ProductName = "Bearing", Quantity = 200, UnitPrice = 45000m },
    new() { Id = 3, ProductName = "Shaft", Quantity = 75, UnitPrice = 120000m },
    new() { Id = 4, ProductName = "Bolt", Quantity = 500, UnitPrice = 12000m },
    new() { Id = 5, ProductName = "Nut", Quantity = 450, UnitPrice = 8000m }
];

List<Workstation> workstations = [
    new() { Name = "Cutting", Status = "Active", HourlyCapacity = 120 },
    new() { Name = "Drilling", Status = "Active", HourlyCapacity = 80 },
    new() { Name = "Welding", Status = "Maintenance", HourlyCapacity = 60 },
    new() { Name = "Painting", Status = "Active", HourlyCapacity = 100 },
    new() { Name = "Assembly", Status = "Active", HourlyCapacity = 150 }
];

// ===== for loop: process by index =====
Console.WriteLine("===== Processing Orders (for loop) =====");
decimal grandTotal = 0m;

for (int i = 0; i < productionOrders.Count; i++)
{
    var order = productionOrders[i];
    decimal orderTotal = order.Quantity * order.UnitPrice;
    grandTotal += orderTotal;
    Console.WriteLine($"Order #{order.Id}: {order.ProductName} | Qty: {order.Quantity} | Unit Price: {order.UnitPrice:N0} | Total: {orderTotal:N0} IRR");
}

Console.WriteLine($"Grand Total (for): {grandTotal:N0} IRR");


// ===== foreach loop: process by item =====
Console.WriteLine("\n===== Processing Orders (foreach loop) =====");
decimal grandTotal2 = 0m;

foreach (var productionOrder in productionOrders)
{
    decimal orderTotal = productionOrder.Quantity * productionOrder.UnitPrice;
    grandTotal2 += orderTotal;
    Console.WriteLine($"Order #{productionOrder.Id}: {productionOrder.ProductName} | Qty: {productionOrder.Quantity} | Unit Price: {productionOrder.UnitPrice:N0} | Total: {orderTotal:N0} IRR");
}

Console.WriteLine($"Grand Total (foreach): {grandTotal2:N0} IRR");

// ===== foreach with break: find first order above 100 units =====
Console.WriteLine("\n===== Find First Large Order (break) =====");
foreach (var productionOrder in productionOrders)
{
    if(productionOrder.Quantity > 100)
    {
        Console.WriteLine($"First large order: {productionOrder.ProductName} ({productionOrder.Quantity} units)");
        break;
    }
}

// ===== foreach with continue: skip small orders =====
Console.WriteLine("\n===== Skip Small Orders (continue) =====");
foreach (var productionOrder in productionOrders)
{
    if (productionOrder.Quantity < 100)
    {
        continue; // skip this order
    }
    Console.WriteLine($"Large order: {productionOrder.ProductName} ({productionOrder.Quantity} units)");
}

// ===== for loop with step (every 2nd order) =====
Console.WriteLine("\n===== Every 2nd Order (for with step) =====");
for (int i = 0; i < productionOrders.Count; i += 2)
{
    var productionOrder = productionOrders[i];
    Console.WriteLine($"Index {i}: {productionOrder.ProductName}");
}

// ===== Nested for loop: shift x order matrix =====
Console.WriteLine("\n===== Shift x Order Matrix =====");
string[] shifts = { "Morning", "Evening", "Night" };
for (int s = 0; s < shifts.Length; s++)
{
    Console.WriteLine($"{shifts[s]}");
    for (int o = 0; o < productionOrders.Count; o++)
    {
        Console.Write($"[{productionOrders[o].ProductName}]");
    }
    Console.WriteLine(); // newline after each shift
}

// ===== Active Workstations: Sum of Hourly Capacity =====
Console.WriteLine("\n===== Active Workstations (Sum) =====");
int sumHourlyCapacityActive = 0;
foreach (var workstation in workstations)
{
    if(workstation.Status == "Active")
    {
        Console.WriteLine($"Name: {workstation.Name}, Hourly Capacity: {workstation.HourlyCapacity}.");
        sumHourlyCapacityActive += workstation.HourlyCapacity;
    }
}
Console.WriteLine($"Sum Hourly Capacity (Active): {sumHourlyCapacityActive}");

// ===== All Workstations: Sum & Average =====
Console.WriteLine("\n===== All Workstations (Sum & Average) =====");
int sumHourlyCapacity = 0;
for (int i = 0; i < workstations.Count; i++)
{
    var workstation = workstations[i];
    Console.WriteLine($"Name: {workstation.Name}, Hourly Capacity: {workstation.HourlyCapacity}");
    sumHourlyCapacity += workstation.HourlyCapacity;
}

decimal averageCapacity = (decimal)sumHourlyCapacity / workstations.Count;
Console.WriteLine($"Sum Hourly Capacity: {sumHourlyCapacity}");
Console.WriteLine($"Average Hourly Capacity: {averageCapacity:F2}");

// ===== Each Workstation's Share of Average & Total =====
Console.WriteLine("\n===== Workstation Share Analysis =====");
Console.WriteLine($"Average Capacity: {averageCapacity:F2} units/hour");
Console.WriteLine($"Total Capacity:   {sumHourlyCapacity} units/hour\n");
foreach (var workstation in workstations)
{
    decimal shareOfAverage = (decimal)workstation.HourlyCapacity / averageCapacity * 100;
    decimal shareOfTotal = (decimal)workstation.HourlyCapacity / sumHourlyCapacity * 100;

    Console.WriteLine($"Name: {workstation.Name,-12} | Capacity: {workstation.HourlyCapacity,4} | Share of Average: {shareOfAverage,6:F1}% | Share of Total: {shareOfTotal,5:F1}%");
}

// ===== foreach with break: find first workstation in Maintenance =====
Console.WriteLine("\n===== Find First Maintenance (break) =====");
foreach (var workstation in workstations)
{
    if (workstation.Status == "Maintenance")
    {
        Console.WriteLine($"First Maintenance: {workstation.Name} ({workstation.HourlyCapacity} units/hour)");
        break;
    }
}

// ===== foreach with continue: skip non-active workstations =====
Console.WriteLine("\n===== Skip Non-Active Workstations (continue) =====");
foreach (var workstation in workstations)
{
    if (workstation.Status != "Active")
    {
        continue; // skip
    }
    Console.WriteLine($"Name: {workstation.Name} ({workstation.HourlyCapacity} units/hour)");
}

// ===== ProductionOrder class =====
public class ProductionOrder
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

// ===== Workstation class =====
public class Workstation
{
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int HourlyCapacity { get; set; }

}