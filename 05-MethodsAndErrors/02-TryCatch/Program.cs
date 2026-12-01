/*
 * Try-Catch
 * Industrial example: Error handling in production calculations
 */

// ===== Input Data =====
var orders = new List<ProductionOrder>
{
    new() { Id = 1, ProductName = "Gear", Quantity = 120, UnitPrice = 85000m },
    new() { Id = 2, ProductName = "Bearing", Quantity = 0, UnitPrice = 45000m },     // invalid quantity
    new() { Id = 3, ProductName = "", Quantity = 75, UnitPrice = 120000m },         // invalid name
    new() { Id = 4, ProductName = "Bolt", Quantity = 500, UnitPrice = -12000m }     // invalid price
};

// ===== Basic try-catch =====
Console.WriteLine("===== Basic Try-Catch =====");
try
{
    int divisor = 0;
    int result = 10 / divisor;   // DivideByZeroException
    Console.WriteLine($"Result: {result}");
}
catch (DivideByZeroException ex)
{
    Console.WriteLine($"Error: Division by zero! ({ex.Message})");
}

// ===== try-catch-finally =====
Console.WriteLine("\n===== Try-Catch-Finally =====");
try
{
    Console.WriteLine("Opening production file...");
    // simulate work
    throw new InvalidOperationException("File is corrupted");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
finally
{
    Console.WriteLine("Closing production file (finally always runs)");
}

// ===== Custom exception =====
Console.WriteLine("\n===== Custom Exception =====");
try
{
    ValidateOrder(orders[1]);   // quantity = 0
}
catch (InvalidOrderException ex)
{
    Console.WriteLine($"Invalid order #{ex.OrderId}: {ex.Message}");
}

// ===== Processing orders with error handling =====
Console.WriteLine("\n===== Processing Orders with Error Handling =====");
foreach (var order in orders)
{
    try
    {
        ValidateOrder(order);
        decimal total = order.Quantity * order.UnitPrice;
        Console.WriteLine($"Order #{order.Id}: {order.ProductName} -> {total:N0} IRR");
    }
    catch (InvalidOrderException ex)
    {
        Console.WriteLine($"Order #{order.Id} FAILED: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Order #{order.Id} UNEXPECTED ERROR: {ex.Message}");
    }
}

// ===== Multiple catch blocks =====
Console.WriteLine("\n===== Multiple Catch Blocks =====");
try
{
    string input = "abc";
    int number = int.Parse(input);   // FormatException
    Console.WriteLine($"Number: {number}");
}
catch (FormatException ex)
{
    Console.WriteLine($"Format error: {ex.Message}");
}
catch (OverflowException ex)
{
    Console.WriteLine($"Overflow error: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Unknown error: {ex.Message}");
}

// ===== Catch with filter (when) =====
Console.WriteLine("\n===== Catch with Filter (when) =====");
try
{
    throw new ArgumentException("Capacity must be positive");
}
catch (ArgumentException ex) when (ex.Message.Contains("Capacity"))
{
    Console.WriteLine($"Capacity error: {ex.Message}");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Other argument error: {ex.Message}");
}

// ===== throw re-throw =====
Console.WriteLine("\n===== Re-throw =====");
try
{
    try
    {
        throw new InvalidOperationException("Inner error");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Caught inner: {ex.Message}");
        throw;   // re-throw (preserves stack trace)
    }
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Caught outer: {ex.Message}");
}

// ===== using statement (automatic dispose) =====
Console.WriteLine("\n===== Using Statement =====");
try
{
    using var resource = new ProductionResource("Machine A");
    resource.Use();
    // Dispose called automatically at end of using block
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

// ===== TryParse pattern (recommended) =====
Console.WriteLine("\n===== TryParse Pattern =====");
string rawInput = "12A0";
if (int.TryParse(rawInput, out int parsed))
{
    Console.WriteLine($"Parsed: {parsed}");
}
else
{
    Console.WriteLine($"Invalid number: '{rawInput}' (TryParse returned false)");
}

// ===== Helper: ValidateOrder =====
static void ValidateOrder(ProductionOrder order)
{
    if (string.IsNullOrWhiteSpace(order.ProductName))
        throw new InvalidOrderException(order.Id, "Product name cannot be empty.");

    if (order.Quantity <= 0)
        throw new InvalidOrderException(order.Id, "Quantity must be greater than zero.");

    if (order.UnitPrice <= 0)
        throw new InvalidOrderException(order.Id, "Unit price must be greater than zero.");
}

// ===== Classes =====
public class ProductionOrder
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

// Custom exception
public class InvalidOrderException : Exception
{
    public int OrderId { get; }

    public InvalidOrderException(int orderId, string message) : base(message)
    {
        OrderId = orderId;
    }
}

// IDisposable resource
public class ProductionResource : IDisposable
{
    public string Name { get; }

    public ProductionResource(string name)
    {
        Name = name;
        Console.WriteLine($"{Name} opened.");
    }

    public void Use()
    {
        Console.WriteLine($"{Name} in use.");
    }

    public void Dispose()
    {
        Console.WriteLine($"{Name} disposed.");
    }
}