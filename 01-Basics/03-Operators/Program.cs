/*
 * Operators
 * Industrial example: Production line KPIs
 */

// ===== Input Data =====
int produceUnits = 1250;
int defectiveUnits = 37;
int targetProduction = 1500;
decimal unitPrice = 1250000m;
decimal costPerUnit = 850000m;
int workingHours = 8;
decimal overtimeHours = 2.5m;

// ===== Arithmetic Operators =====
int goodUnits = produceUnits - defectiveUnits;  // subtraction
int unitsPerHour = produceUnits / workingHours; // integer division
decimal defectRate = (decimal)defectiveUnits / produceUnits * 100; // cast for decimal
int remainder = produceUnits % 100; // modulo
decimal overtimePay = overtimeHours * (unitPrice * 0.1m);
decimal percentTarget = (decimal)produceUnits / targetProduction * 100;

// ===== Comparison Operators =====
bool metTarget = produceUnits >= targetProduction;
bool hasDefects = defectiveUnits > 0;
bool isHighDefect = defectRate > 5.0m;

// ===== Logical Operators =====
bool needsReview = hasDefects && isHighDefect;
bool isAcceptable = !needsReview && metTarget;

// ===== Assignment Operators =====
decimal totalRevenue = produceUnits * unitPrice;
totalRevenue += 5000000m; // bonus
totalRevenue += overtimePay;
decimal totalCost = produceUnits * costPerUnit;
decimal grossProfit = totalRevenue - totalCost;

// ===== Ternary Operator =====
string lineStatus = isAcceptable ? "OK" : (metTarget ? "Review Defects" : "Below Target");

// ===== Null-coalescing & Null-conditional =====
string? supervisorName = null;
string displaySupervisor = supervisorName ?? "Not assigned";

int? optionalShift = null;
int shiftDisplay = optionalShift ?? 0;

// ===== Output =====
Console.WriteLine("===== Production KPIs =====");
Console.WriteLine($"Good Units: {goodUnits}");
Console.WriteLine($"Units per Hour: {unitsPerHour}");
Console.WriteLine($"Remainder (mod 100): {remainder}");
Console.WriteLine($"Defect Rate: {defectRate:F2}%");
Console.WriteLine($"Met Target: {metTarget}");
Console.WriteLine($"Has Defects: {hasDefects}");
Console.WriteLine($"Needs Review: {needsReview}");
Console.WriteLine($"Line Status: {lineStatus}");
Console.WriteLine($"Gross Profit: {grossProfit:N0} IRR");
Console.WriteLine($"Supervisor: {displaySupervisor}");
Console.WriteLine($"Shift: {shiftDisplay}");
Console.WriteLine($"Overtime Pay: {overtimePay:N0}");
Console.WriteLine($"Percent Target: {percentTarget:F1}");