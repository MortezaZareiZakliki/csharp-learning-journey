/*
 * Arrays
 * Industrial example: Weekly production & shift x day matrix
 */

// ===== 1D Array: weekly production (7 days) =====
Console.WriteLine("===== Weekly Production (1D Array) =====");
int[] weeklyProduction = { 120, 135, 110, 145, 130, 95, 80};
string[] dayNames = { "Sat", "Sun", "Mon", "Tue", "Wed", "Thu", "Fri" };

// Iterate with index
for (int i = 0; i < weeklyProduction.Length; i++)
{
    Console.WriteLine($"{dayNames[i]}: {weeklyProduction[i]} units");
}

// Sum, Average, Min, Max
int totalProduction = 0;
int maxProduction = weeklyProduction[0];
int minProduction = weeklyProduction[0];
int maxDayIndex = 0;

for (int i = 0;i < weeklyProduction.Length; i++)
{
    totalProduction += weeklyProduction[i];

    if(weeklyProduction[i] > maxProduction)
    {
        maxProduction = weeklyProduction[i];
        maxDayIndex = i;
    }

    if (weeklyProduction[i] < minProduction)
    {
        minProduction = weeklyProduction[i];
    }
}

decimal averageProduction = (decimal)totalProduction / weeklyProduction.Length;

Console.WriteLine($"\nTotal: {totalProduction} units");
Console.WriteLine($"Average: {averageProduction:F2} units/day");
Console.WriteLine($"Max: {maxProduction} units ({dayNames[maxDayIndex]})");
Console.WriteLine($"Min: {minProduction} units");

// ===== Array.Sort & Array.Reverse =====
Console.WriteLine("\n===== Sorted Production (Ascending) =====");
int[] sortedProduction = (int[])weeklyProduction.Clone(); // copy to a void modifying original
Array.Sort( sortedProduction );
foreach (var value in sortedProduction)
{
    Console.Write($"{value} ");
}
Console.WriteLine();

// ===== 2D Array: shift x day matrix =====
Console.WriteLine("\n===== Shift x Day Matrix (2D Array) =====");
int[,] productionMatrix = new int[3, 7]
{
    { 120, 135, 110, 145, 130, 95, 80 },  // Morning
    { 100, 115, 125, 105, 120, 85, 70 },  // Evening
    { 80, 90, 85, 95, 88, 60, 50 }        // Night
};

string[] shiftNames = { "Morning", "Evening", "Night" };

// Access by [row, col]
Console.WriteLine($"Morning, Saturday: {productionMatrix[0, 0]} units");

// Iterate 2D with nested for
Console.WriteLine("\n===== Matrix Output =====");
for (int row = 0; row < productionMatrix.GetLength(0); row++)
{
    Console.Write($"{shiftNames[row], -10}: ");
    for (int col = 0; col < productionMatrix.GetLength(1); col++)
    {
        Console.Write($"{productionMatrix[row, col], 4}");
    }
    Console.WriteLine(); // newline after each row
}

// Sum per shift
Console.WriteLine("\n===== Sum per Shift =====");
for (int row = 0; row < productionMatrix.GetLength(0); row++)
{
    int shiftTotal = 0;
    for (int col = 0; col < productionMatrix.GetLength(1); col++)
    {
        shiftTotal += productionMatrix[row, col];
    }
    Console.WriteLine($"{shiftNames[row],-10}: {shiftTotal} units");
}

// Sum per day
Console.WriteLine("\n===== Sum per Day =====");
for (int col = 0; col < productionMatrix.GetLength(1); col++)
{
    int dayTotal = 0;
    for (int row = 0; row < productionMatrix.GetLength(0); row++)
    {
        dayTotal += productionMatrix[row, col];
    }
    Console.WriteLine($"{dayNames[col], -5}: {dayTotal} units");
}

// Grand total
int grandTotal = 0;
foreach (var value in productionMatrix)
{
    grandTotal += value;
}
Console.WriteLine($"\nGrand Total (all shifts, all days): {grandTotal} units");

// Find best shift/day
int bestShift = 0;
int bestDay = 0;
int bestValue = productionMatrix[0, 0];

for (int row = 0; row < productionMatrix.GetLength(0); row++)
{
    for (int col = 0; col < productionMatrix.GetLength(1); col++)
    {
        if (productionMatrix[row, col] > bestValue)
        {
            bestValue = productionMatrix[row, col];
            bestShift = row;
            bestDay   = col;
        }
    }
}

Console.WriteLine($"\nBest production: {bestValue} units ({shiftNames[bestShift]}, {dayNames[bestDay]})");