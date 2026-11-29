/*
 * Conditions
 * Industrial example: Quality control inspection
 */

// ===== Input data =====
double partWeight = 100.5; // grams
double partLength = 250.0; // mm
int partCode = 3;          // 1=Small, 2=Medium, 3=Large
int defectCount = 2;
int shift = 2;             // 1=Morning, 2=Evening, 3=Night
double temperature = 72.5; // Device temperature

// ===== if / else if / else =====
string weightStatus;
if(partWeight >= 98 && partWeight <= 102)
{
    weightStatus = "OK";
} 
else if (partWeight > 102)
{
    weightStatus = "Too Heavy";
}
else
{
    weightStatus = "Too Light";
}

// ===== Nested if =====
string dimensionStatus;
if (partLength >= 245 && partLength <= 255)
{
    if(partWeight >= 98 && partWeight <= 102)
    {
        dimensionStatus = "Pass";
    }
    else
    {
        dimensionStatus = "Weight Issue";
    }
}
else
{
    dimensionStatus = "Dimension Out of Range";
}

// ===== switch statement (classic) =====
string partSizeLabel;
switch (partCode)
{
    case 1:
        partSizeLabel = "Small";
        break;
    case 2:
        partSizeLabel = "Medium";
        break;
    case 3:
        partSizeLabel = "Large";
        break;
    default:
        partSizeLabel = "Unknown";
        break;
}

string shiftName;
switch (shift)
{
    case 1:
        shiftName = "Morning";
        break;
    case 2:
        shiftName = "Evening";
        break;
    case 3:
        shiftName = "Night";
        break;
    default:
        shiftName = "Unknown";
        break;
}

// ===== switch with pattern matching (C# 7+) =====
string defectSeverity = defectCount switch
{
    0 => "None",
    1 or 2 => "Minor",
    >= 3 and <= 5 => "Major",
    > 5 => "Critical",
    _ => "Unknown"
};

string temperatureStatus = temperature switch
{
    > 80 => "Overheating",
    >= 60 and <= 80 => "Normal",
    < 60 => "Too Cold"
};

// ===== switch expression with when (C# 8+) =====
string qualityGrade = (partWeight, partLength) switch
{
    ( >= 98 and <= 102, >= 245 and <= 255) => "Grade A",
    ( >= 98 and <= 102, _) => "Grade B (dimension)",
    ( _, >= 245 and <= 255) => "Grade C (weight)",
    _ => "Reject"
};

// ===== Ternary =====
bool isPassed = weightStatus == "OK" && dimensionStatus == "Pass";
string finalStatus = isPassed ? "PASS" : "FAIL";

// ===== Output =====
Console.WriteLine("===== Quality Control Report =====");
Console.WriteLine($"Part Weight: {partWeight} g");
Console.WriteLine($"Part Length: {partLength} mm");
Console.WriteLine($"Weight Status: {weightStatus}");
Console.WriteLine($"Dimension Status: {dimensionStatus}");
Console.WriteLine($"Part Size: {partSizeLabel}");
Console.WriteLine($"Defect Count: {defectCount}");
Console.WriteLine($"Defect Severity: {defectSeverity}");
Console.WriteLine($"Quality Grade: {qualityGrade}");
Console.WriteLine($"Final Status: {finalStatus}");
Console.WriteLine($"Shift Name: {shiftName}");
Console.WriteLine($"Temperature Status: {temperatureStatus}");