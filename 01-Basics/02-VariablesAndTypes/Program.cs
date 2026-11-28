/*
 * Variables & Types
 * Industrial example: Production Line Report
 */

// ===== Production Line Information =====
char productionType = 'A'; // 'A' = Assembly, 'B' = Packaging
string productionCategory = "Assembly";
string productionLine = $"Line {productionType} - {productionCategory}";
bool isLineActive = true;
int? remainingShifts = null; // null = unknown
decimal targetProduction = 1500m; // target units for current shift

// ===== Units Information =====
int producedUnits = 1250;
int defectiveUnits = 37;
decimal unitPrice = 1250000m; // price per unit in IRR
double hourlyRate = 156.25;   // approximate rate

// ===== Operator Information =====
string? operatorFirstName = "Morteza";
string? operatorLastName = "Zarei Zakliki";
string? operatorName = $"{operatorFirstName} {operatorLastName}".Trim();

// ===== Calculations =====
decimal defectRate = (decimal)defectiveUnits / producedUnits * 100;
decimal totalRevenue = (decimal)producedUnits * unitPrice;
decimal percentTarget = (decimal)producedUnits / targetProduction * 100;

// ===== Output =====
Console.WriteLine("***** Production Line Report *****");
Console.WriteLine($"Line: {productionLine}");
Console.WriteLine($"Operator: {operatorName ?? "Not assigned"}");
Console.WriteLine($"Status: {(isLineActive ? "Active" : "Inactive")}");
Console.WriteLine($"Produced: {producedUnits} units");
Console.WriteLine($"Defective: {defectiveUnits} units");
Console.WriteLine($"Defect Rate: {defectRate:F2}%");
Console.WriteLine($"Hourly Rate: {hourlyRate:F2} units/hour");
Console.WriteLine($"Unit Price: {unitPrice:N0} IRR");
Console.WriteLine($"Total Revenue: {totalRevenue:N0} IRR");
Console.WriteLine($"Remaining Shifts: {remainingShifts?.ToString() ?? "Unknown"}");
Console.WriteLine($"Target Achievement: {percentTarget:F1}%");