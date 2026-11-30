/*
 * String Operations
 * Industrial example: Part code parsing & text report
 */

// ===== Input Data =====
string partCode = "PRD-2026-0045";
string operatorName = " Morteza Zarei Zakliki ";
string rawQuantity = "123450";
string invalidQuantity = "12A0";

// ===== Basic String Operations =====
Console.WriteLine("===== Basic String Operations =====");
Console.WriteLine($"Original code: '{partCode}'");
Console.WriteLine($"Length: {partCode.Length}");
Console.WriteLine($"Upper: {partCode.ToUpper()}");
Console.WriteLine($"Lower: {partCode.ToLower()}");

// Trim whitespace
string cleanOperator = operatorName.Trim();
Console.WriteLine($"\nOperator raw: '{operatorName}'");
Console.WriteLine($"Operator trimmed: '{cleanOperator}'");

// Replace
string replaced = partCode.Replace("PRD", "PRODUCT");
Console.WriteLine($"\nReplaced: {replaced}");

// Contains / StartsWith / EndsWith
Console.WriteLine($"\nContains '2026': {partCode.Contains("2026")}");
Console.WriteLine($"StartsWith 'PRD': {partCode.StartsWith("PRD")}");
Console.WriteLine($"EndsWith '0045': {partCode.EndsWith("0045")}");

// Substring
string yearPart = partCode.Substring(4, 4); // start at index 4, length 4
Console.WriteLine($"\nYear part: {yearPart}");

// ===== Split: parse part code =====
Console.WriteLine("\n===== Parse Part Code (Split) =====");
string[] parts = partCode.Split('-');
Console.WriteLine($"Parts count: {parts.Length}");
for (int i = 0; i < parts.Length; i++)
{
    Console.WriteLine($" parts[{i}] = '{parts[i]}'");
}

string prefix = parts[0]; // "PRD"
string year = parts[1];   // "2026"
string serial = parts[2]; // "0045"

// Convert serial to int
if (int.TryParse(serial, out int serialNumber))
{
    Console.WriteLine($"\nSerial number (int): {serialNumber}");
    Console.WriteLine($"Next serial: {serialNumber + 1:D4}");
}
else
{
    Console.WriteLine($"\nInvalid serial: '{serial}'");
}

// ===== Join: build a new code =====
Console.WriteLine("\n===== Build New Code (Join) =====");
string newCode = string.Join("-", prefix, "2027", "0123");
Console.WriteLine($"New code: {newCode}");

// ===== TryParse: safe conversion =====
Console.WriteLine("\n===== Safe Number Parsing (TryParse) =====");
if (int.TryParse(rawQuantity, out int qty))
{
    Console.WriteLine($"'{rawQuantity}' -> {qty} (valid)");
}
else
{
    Console.WriteLine($"'{rawQuantity}' -> invalid");
}

if (int.TryParse(invalidQuantity, out int badQty))
{
    Console.WriteLine($"'{invalidQuantity}' -> {badQty} (valid)");
}
else
{
    Console.WriteLine($"'{invalidQuantity}' -> invalid");
}

// ===== String Interpolation vs Concatenation
Console.WriteLine("\n===== Interpolation vs Concatenation =====");
string line = "Line A";
int produced = 1250;

string concat = "Line: " + line + ", Produced: " + produced;
string interpolated = $"Line: {line}, Produced: {produced}";

Console.WriteLine($"Concat: {concat}");
Console.WriteLine($"Interpolated: {interpolated}");

// ===== Parsing a production report line =====
Console.WriteLine("\n===== Parse Report Line =====");
string reportLine = "Gear|120|85000";
string[] fields = reportLine.Split('|');

if (fields.Length == 3)
{
    string productName = fields[0];
    int quantity = int.Parse(fields[1]);

    if (decimal.TryParse(fields[2], out decimal unitPrice))
    {
        decimal total = quantity * unitPrice;
        Console.WriteLine($"Product: {productName}");
        Console.WriteLine($"Quantity: {quantity}");
        Console.WriteLine($"Unit Price: {unitPrice:N0} IRR");
        Console.WriteLine($"Total: {total:N0} IRR");
    }
    else
    {
        Console.WriteLine($"Invalid price: '{fields[2]}'");
    }
}
else
{
    Console.WriteLine($"Invalid report line: '{reportLine}'");
}