using System.Runtime.InteropServices;
using AlgorithmBenchmark.Utils;

Console.WriteLine("=== HARDWARE INFO ===");
Console.WriteLine($"OS: {Environment.OSVersion}");
Console.WriteLine($"CPU: {Environment.ProcessorCount} cores");
Console.WriteLine($"Framework: {RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"Memory: {GC.GetTotalMemory(false) / 1024.0 / 1024.0:F2} MB");
Console.WriteLine();

var runner = new BenchmarkRunner();
runner.RunSearchOnly();
//runner.Run();
