/*
 * StringBuilder
 * Industrial example: Building a production report
 */

using System.Text;

// ===== Input Data =====
var productionOrders = new List<ProductionOrder>
{
    new() { Id = 1, ProductName = "Gear", Quantity = 120, UnitPrice = 85000m },
    new() { Id = 2, ProductName = "Bearing", Quantity = 200, UnitPrice = 45000m },
    new() { Id = 3, ProductName = "Shaft", Quantity = 75, UnitPrice = 120000m },
    new() { Id = 4, ProductName = "Bolt", Quantity = 500, UnitPrice = 12000m },
    new() { Id = 5, ProductName = "Nut", Quantity = 450, UnitPrice = 8000m }
};

// ===== Bad Way: string concatenation in loop =====
Console.WriteLine("===== Bad Way (string +=) =====");
string badReport = "";
decimal badTotal = 0m;

foreach (var order in productionOrders)
{
    decimal orderTotal = order.Quantity * order.UnitPrice;
    badTotal += orderTotal;
    badReport += $"Order #{order.Id}: {order.ProductName} | Qty: {order.Quantity} | Total: {orderTotal:N0} IRR\n";
}

badReport += $"Grand Total: {badTotal:N0} IRR\n";
Console.WriteLine(badReport);

// ===== Good Way: StringBuilder =====
Console.WriteLine("===== Good Way (StringBuilder) =====");
var sb = new StringBuilder();
decimal goodTotal = 0m;

sb.AppendLine("===== Production Report =====");
sb.AppendLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm}");
sb.AppendLine(new string('-', 50)); // separator line

foreach (var order in productionOrders)
{
    decimal orderTotal = order.Quantity * order.UnitPrice;
    goodTotal += orderTotal;
    sb.AppendLine($"Order #{order.Id,-3}: {order.ProductName,-10} | Qty: {order.Quantity,4} | Total: {orderTotal,12:N0} IRR");
}

sb.AppendLine(new string('-', 50));
sb.AppendLine($"{"Grand Total", -30}: {goodTotal,12:N0} IRR");

Console.WriteLine(sb.ToString());

// ===== StringBuilder Methods =====
Console.WriteLine("===== StringBuilder Methods =====");
var sb2 = new StringBuilder("Initial text");

sb2.Append(" | Appended");
Console.WriteLine($"After Append: {sb2}");

sb2.Insert(0, ">> ");
Console.WriteLine($"After Insert: {sb2}");

sb2.Replace("Initial", "Modified");
Console.WriteLine($"After Replace: {sb2}");

sb2.Remove(0, 3); // remove first 3 chars (">> ")
Console.WriteLine($"After Remove: {sb2}");

Console.WriteLine($"Length: {sb2.Length}");

sb2.Clear();
Console.WriteLine($"After Clear: '{sb2}' (length={sb2.Length})");

// ===== Performance Comparison (conceptual) =====
Console.WriteLine("\n===== Performance Note =====");
Console.WriteLine("string += in loop creates a new string each time.");
Console.WriteLine("StringBuilder.Append modifies the same buffer.");
Console.WriteLine("For 1000+ iterations, StringBuilder is significantly faster.");

// ===== Classes =====
public class ProductionOrder
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}