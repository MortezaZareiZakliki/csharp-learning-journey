/*
 * Loops: while & do-while
 * Industrial example: Production until target is met
 */

// ===== Input Data =====
int targetProduction = 500;  // Shift Production Target
int productionPerCycle = 45; // Production per cycle
int maxCycles = 20;          // Maximum cycles (to prevent an infinite loop)

// ===== while loop: produce until target is met =====
Console.WriteLine("===== Production Until Target (while) =====");
int totalProduced = 0;
int cycle = 0;

while (totalProduced < targetProduction && cycle < maxCycles)
{
    cycle++;
    totalProduced += productionPerCycle;

    // Simulation: One defective part every 3 cycles
    int defectiveInCycle = (cycle % 3 == 0) ? 1 : 0;
    int goodInCycle = productionPerCycle - defectiveInCycle;

    Console.WriteLine($"Cycle {cycle, 2}: Produced +{productionPerCycle}, Good: {goodInCycle}, Total: {totalProduced}");

    // If we reach the goal, exit.
    if (totalProduced >= targetProduction)
    {
        Console.WriteLine($"Target reached after {cycle} cycles!");
        break;
    }
}

Console.WriteLine($"Final Total: {totalProduced} units (Target: {targetProduction})");

// ===== do-while: at least one inspection =====
Console.WriteLine("\n===== Quality Inspection (do-while) =====");
int inspectionCount = 0;
bool defectFound;

do
{
    inspectionCount++;

    // Simulation: One defect is found every 2 inspections.
    defectFound = (inspectionCount % 2 == 0);
    Console.WriteLine($"Inspection #{inspectionCount}: Defect found = {defectFound}");
}
while (!defectFound && inspectionCount < 10);

// ===== while with break: simulate machine breakdown =====
Console.WriteLine("\n===== Machine Breakdown Simulation (while + break) =====");
int runtimeMinutes = 0;
int breakdownAt = 25;

while (true)
{
    runtimeMinutes += 5;
    Console.WriteLine($"Machine running... {runtimeMinutes} minutes");

    if (runtimeMinutes >= breakdownAt)
    {
        Console.WriteLine($"Machine broke down at {runtimeMinutes} minutes!");
        break;
    }
}

// ===== while with continue: skip defective cycles =====
Console.WriteLine("\n===== Skip Defective Cycles (while + continue) =====");
int cycleNumber = 0;
int goodTotal = 0;

while (cycleNumber < 10)
{
    cycleNumber++;

    // Cycles 4 and 7 are defective
    if (cycleNumber == 4 || cycleNumber == 7)
    {
        Console.WriteLine($"Cycle {cycleNumber}: DEFECTIVE - skipped");
        continue;
    }

    goodTotal += productionPerCycle;
    Console.WriteLine($"Cycle {cycleNumber}: Good (+{productionPerCycle}), Good Total: {goodTotal}");
}

// ===== while with counter: count until threshold =====
Console.WriteLine("\n===== Count Defective Units (while) =====");
int sampleSize = 100;
int defectiveCount = 0;
int sampleIndex = 0;

while (sampleIndex < sampleSize)
{
    sampleIndex++;

    // Simulation: 1 defective out of every 7 pieces
    if (sampleIndex % 7 == 0)
    {
        defectiveCount++;
    }
}

decimal defectRate = (decimal)defectiveCount / sampleSize * 100;
Console.WriteLine($"Samples: {sampleSize}, Defective: {defectiveCount}, Defect Rate: {defectRate:F2}%");

// ===== Production with variable rates (while + array) =====
Console.WriteLine("\n===== Variable Production Rates =====");

int target = 1000;
int produced = 0;
cycle = 0;
int[] productionRates = { 50, 60, 45, 70, 55 };

while (produced < target)
{
    cycle++;

    // get rate from array using modulo (cylces repeat)
    int rate = productionRates[(cycle - 1) % productionRates.Length];

    produced += rate;
    Console.WriteLine($"Cycle {cycle}: +{rate}, Total: {produced}");

    // stop if target reached
    if (produced >= target)
    {
        Console.WriteLine($"Target reached after {cycle} cycles! Total: {produced}");
        break;
    }
}