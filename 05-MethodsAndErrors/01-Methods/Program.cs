/*
 * Methods
 * Industrial example: Production calculation methods
 */

// ===== Input Data =====
int producedUnits = 1250;
int defectiveUnits = 37;
decimal unitPrice = 1250000m;
decimal costPerUnit = 850000m;
int targetProduction = 1500;
int workingHours = 8;

// ===== Basic Method =====
Console.WriteLine("===== Basic Methods =====");
decimal defectRate = ProductionCalculator.CalculateDefectRate(producedUnits, defectiveUnits);
Console.WriteLine($"Defect Rate: {defectRate:F2}%");

decimal totalRevenue = ProductionCalculator.CalculateRevenue(producedUnits, unitPrice);
Console.WriteLine($"Total Revenue: {totalRevenue:N0} IRR");

// ===== Method with default parameter =====
Console.WriteLine("\n===== Default Parameter =====");
decimal oee1 = ProductionCalculator.CalculateOEE(0.95m, 0.90m, 0.98m);
decimal oee2 = ProductionCalculator.CalculateOEE(0.95m, 0.90m);
Console.WriteLine($"OEE (with quality): {oee1:P2}");
Console.WriteLine($"OEE (default quality): {oee2:P2}");

// ===== Method with out parameter =====
Console.WriteLine("\n===== Out Parameter =====");
if (ProductionCalculator.TryCalculateProfit(producedUnits, unitPrice, costPerUnit, out decimal profit))
{
    Console.WriteLine($"Profit: {profit:N0} IRR");
}

// ===== Method with ref parameter =====
Console.WriteLine("\n===== Ref Parameter =====");
decimal runningTotal = 0m;
ProductionCalculator.AddToTotal(ref runningTotal, 5000000m);
ProductionCalculator.AddToTotal(ref runningTotal, 3000000m);
Console.WriteLine($"Running Total (after ref): {runningTotal:N0} IRR");

// ===== Method overloading =====
Console.WriteLine("\n===== Method Overloading =====");
Console.WriteLine($"Area (int):      {ProductionCalculator.CalculateArea(5)}");
Console.WriteLine($"Area (int, int): {ProductionCalculator.CalculateArea(5, 10)}");
Console.WriteLine($"Area (decimal):  {ProductionCalculator.CalculateArea(5.5m)}");

// ===== params keyword =====
Console.WriteLine("\n===== Params Keyword =====");
decimal sum1 = ProductionCalculator.SumAll(1m, 2m, 3m);
decimal sum2 = ProductionCalculator.SumAll(10m, 20m, 30m, 40m, 50m);
Console.WriteLine($"Sum (3 args): {sum1}");
Console.WriteLine($"Sum (5 args): {sum2}");

// ===== Expression-bodied method =====
Console.WriteLine("\n===== Expression-bodied Method =====");
Console.WriteLine($"Double of 21: {ProductionCalculator.Double(21)}");

// ===== Method returning multiple values (tuple) =====
Console.WriteLine("\n===== Returning Multiple Values (Tuple) =====");
var (good, defective, rate) = ProductionCalculator.GetQualityStats(producedUnits, defectiveUnits);
Console.WriteLine($"Good: {good}, Defective: {defective}, Rate: {rate:F2}%");

// ===== Method with named arguments =====
Console.WriteLine("\n===== Named Arguments =====");
decimal cost = ProductionCalculator.CalculateProductionCost(quantity: producedUnits, unitCost: costPerUnit, overhead: 5000000m);
Console.WriteLine($"Production Cost: {cost:N0} IRR");

// ===== Static class with static methods =====
Console.WriteLine("\n===== Static Methods =====");
Console.WriteLine($"Is target met? {ProductionHelper.IsTargetMet(producedUnits, targetProduction)}");
Console.WriteLine($"Units per hour: {ProductionHelper.CalculateUnitsPerHour(producedUnits, workingHours)}");

// ===== Class Definitions =====
public static class ProductionCalculator
{
    public static decimal CalculateDefectRate(int produced, int defective)
    {
        if (produced == 0) return 0m;
        return (decimal)defective / produced * 100;
    }

    public static decimal CalculateRevenue(int quantity, decimal price)
    {
        return quantity * price;
    }

    public static decimal CalculateOEE(decimal availability, decimal performance, decimal quality = 1.0m)
    {
        return availability * performance * quality;
    }

    public static bool TryCalculateProfit(int quantity, decimal price, decimal cost, out decimal profit)
    {
        if (quantity <= 0 || price <= cost)
        {
            profit = 0m;
            return false;
        }
        profit = (price - cost) * quantity;
        return true;
    }

    public static void AddToTotal(ref decimal total, decimal amount)
    {
        total += amount;
    }

    // Overloading
    public static int CalculateArea(int side) => side * side;
    public static int CalculateArea(int width, int height) => width * height;
    public static decimal CalculateArea(decimal radius) => 3.14159m * radius * radius;

    // params
    public static decimal SumAll(params decimal[] numbers)
    {
        decimal sum = 0m;
        foreach (var n in numbers) sum += n;
        return sum;
    }

    // expression-bodied
    public static int Double(int x) => x * 2;

    // tuple return
    public static (int good, int defective, decimal rate) GetQualityStats(int produced, int defective)
    {
        int good = produced - defective;
        decimal rate = produced > 0 ? (decimal)defective / produced * 100 : 0m;
        return (good, defective, rate);
    }

    public static decimal CalculateProductionCost(int quantity, decimal unitCost, decimal overhead)
    {
        return quantity * unitCost + overhead;
    }
}

public static class ProductionHelper
{
    public static bool IsTargetMet(int produced, int target) => produced >= target;

    public static decimal CalculateUnitsPerHour(int produced, int hours)
    {
        if (hours == 0) return 0m;
        return (decimal)produced / hours;
    }
}