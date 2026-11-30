/*
 * Number Formatting
 * Industrial example: Financial & quality report
 */

using System.Globalization;

// ===== Input Data =====
decimal unitPrice = 1250000.50m;
decimal totalRevenue = 156250625.75m;
decimal costPerUnit = 850000.25m;
int producedUnits = 1250;
int defectiveUnits = 37;
decimal defectRate = (decimal)defectiveUnits / producedUnits * 100;
double hourlyRate = 156.2567;
int serialNumber = 45;

// ===== Standard Numeric Formats =====
Console.WriteLine("===== Standard Numeric Formats =====");
Console.WriteLine($"N0 (no decimals):     {totalRevenue:N0}");
Console.WriteLine($"N2 (2 decimals):      {totalRevenue:N2}");
Console.WriteLine($"N3 (3 decimals):      {totalRevenue:N3}");
Console.WriteLine($"F0 (fixed, no dec):   {totalRevenue:F0}");
Console.WriteLine($"F2 (fixed, 2 dec):    {totalRevenue:F2}");
Console.WriteLine($"C0 (currency):        {totalRevenue.ToString("C0", new CultureInfo("en-US"))}");
Console.WriteLine($"P2 (percent):         {(defectRate / 100):P2}");
Console.WriteLine($"E2 (scientific):      {totalRevenue:E2}");

// ===== Custom Formats =====
Console.WriteLine("\n===== Custom Formats =====");
Console.WriteLine($"#,##0:                {totalRevenue:#,##0}");
Console.WriteLine($"#,##0.00:             {totalRevenue:#,##0.00}");
Console.WriteLine($"0.00:                 {totalRevenue:0.00}");
Console.WriteLine($"00000 (zero-padded):  {serialNumber:00000}");
Console.WriteLine($"D4 (decimal pad):     {serialNumber:D4}");
Console.WriteLine($"X (hex):              {serialNumber:X}");
Console.WriteLine($"X4 (hex pad):         {serialNumber:X4}");

// ===== Rounding =====
Console.WriteLine("\n===== Rounding =====");
Console.WriteLine($"Original hourlyRate:  {hourlyRate}");
Console.WriteLine($"Math.Round(2):        {Math.Round(hourlyRate, 2, MidpointRounding.AwayFromZero)}");
Console.WriteLine($"Math.Round(1):        {Math.Round(hourlyRate, 1)}");
Console.WriteLine($"Math.Floor:           {Math.Floor(hourlyRate)}");
Console.WriteLine($"Math.Ceiling:         {Math.Ceiling(hourlyRate)}");
Console.WriteLine($"Math.Truncate:        {Math.Truncate(hourlyRate)}");

// ===== Financial Report =====
Console.WriteLine("\n===== Financial Report =====");
Console.WriteLine($"Unit Price:           {unitPrice:N2} IRR");
Console.WriteLine($"Cost per Unit:        {costPerUnit:N2} IRR");
Console.WriteLine($"Total Revenue:        {totalRevenue:N0} IRR");
Console.WriteLine($"Total Cost:           {(costPerUnit * producedUnits):N0} IRR");
Console.WriteLine($"Gross Profit:         {(totalRevenue - costPerUnit * producedUnits):N0} IRR");
Console.WriteLine($"Profit Margin:        {((totalRevenue - costPerUnit * producedUnits) / totalRevenue):P1}");

// ===== Quality Report =====
Console.WriteLine("\n===== Quality Report =====");
Console.WriteLine($"Produced Units:       {producedUnits:N0}");
Console.WriteLine($"Defective Units:      {defectiveUnits:N0}");
Console.WriteLine($"Defect Rate:          {defectRate:F2}%");
Console.WriteLine($"Defect Rate (P):      {(defectRate / 100):P2}");
Console.WriteLine($"Hourly Rate:          {hourlyRate:F2} units/hour");

// ===== Alignment with Padding =====
Console.WriteLine("\n===== Aligned Output =====");
Console.WriteLine($"{"Item",-20} | {"Value",15}");
Console.WriteLine(new string('-', 40));
Console.WriteLine($"{"Unit Price",-20} | {unitPrice,15:N2}");
Console.WriteLine($"{"Total Revenue",-20} | {totalRevenue,15:N0}");
Console.WriteLine($"{"Defect Rate",-20} | {defectRate,15:F2}%");
Console.WriteLine($"{"Hourly Rate",-20} | {hourlyRate,15:F2}");

// ===== Culture-Aware Formatting =====
Console.WriteLine("\n===== Culture-Aware Formatting =====");
Console.WriteLine($"en-US: {totalRevenue.ToString("N2", new CultureInfo("en-US"))}");
Console.WriteLine($"de-DE: {totalRevenue.ToString("N2", new CultureInfo("de-DE"))}");
Console.WriteLine($"fa-IR: {totalRevenue.ToString("N2", new CultureInfo("fa-IR"))}");

// ===== Parsing Numbers =====
Console.WriteLine("\n===== Parsing Numbers =====");
string rawPrice = "1,250,000.50";
if (decimal.TryParse(rawPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal parsedPrice))
{
    Console.WriteLine($"Parsed: {parsedPrice:N2}");
}
else
{
    Console.WriteLine($"Invalid: {rawPrice}");
}