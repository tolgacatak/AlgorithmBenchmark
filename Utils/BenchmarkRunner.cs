using System.Diagnostics;
using AlgorithmBenchmark.Searching;
using AlgorithmBenchmark.Sorting;

namespace AlgorithmBenchmark.Utils;

public class BenchmarkRunner
{
    private static readonly int[] Sizes = [1_000, 10_000, 100_000, 1_000_000];
    private const int Repetitions = 3;
    private const int SearchRepetitions = 1_000_000;
    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(5);

    private readonly List<ISortable> _sorters =
    [
        new MergeSort(),
        new HeapSort(),
        new SelectionSort(),
        new QuickSort(),
        new RadixSort()
    ];

    private readonly List<ISearchable> _searchers =
    [
        new ExponentialSearch(),
        new BinarySearch()
    ];

    public void RunSearchOnly()
    {
        var searchResults = new Dictionary<string, (string complexity, double?[] times)>();
        foreach (var searcher in _searchers)
            searchResults[searcher.Name] = (searcher.TimeComplexity, new double?[Sizes.Length]);

        for (var sizeIdx = 0; sizeIdx < Sizes.Length; sizeIdx++)
        {
            var n = Sizes[sizeIdx];
            Console.WriteLine($"Benchmarking N={n:N0}...");

            var sortedArr = Enumerable.Range(0, n).ToArray();

            foreach (var searcher in _searchers)
            {
                var avgMs = MeasureSearch(searcher, sortedArr, n);
                searchResults[searcher.Name].times[sizeIdx] = avgMs;
            }
        }

        var headers = new[] { "N=1.000", "N=10.000", "N=100.000", "N=1.000.000" };
        Console.WriteLine();
        Console.WriteLine("=== SEARCHING ALGORITHMS ===");
        PrintResultTable(searchResults, headers, 22, "ms", "F6");
    }

    public void Run()
    {
        var sortResults = new Dictionary<string, (string complexity, double?[] times)>();
        var searchResults = new Dictionary<string, (string complexity, double?[] times)>();

        foreach (var sorter in _sorters)
            sortResults[sorter.Name] = (sorter.TimeComplexity, new double?[Sizes.Length]);

        foreach (var searcher in _searchers)
            searchResults[searcher.Name] = (searcher.TimeComplexity, new double?[Sizes.Length]);

        for (var sizeIdx = 0; sizeIdx < Sizes.Length; sizeIdx++)
        {
            var n = Sizes[sizeIdx];
            Console.WriteLine($"Benchmarking N={n:N0}...");

            var original = ArrayGenerator.Generate(n);

            int[]? sortedArr = null;
            foreach (var sorter in _sorters)
            {
                var avgMs = MeasureSort(sorter, original, out int[]? result);
                sortResults[sorter.Name].times[sizeIdx] = avgMs;

                if (sortedArr == null && result != null)
                    sortedArr = result;
            }

            if (sortedArr == null) continue;
            {
                foreach (var searcher in _searchers)
                {
                    var avgMs = MeasureSearch(searcher, sortedArr, int.MaxValue);
                    searchResults[searcher.Name].times[sizeIdx] = avgMs;
                }
            }
        }

        PrintTable(sortResults, searchResults);
    }

    private double? MeasureSort(ISortable sorter, int[] original, out int[]? sortedResult)
    {
        sortedResult = null;
        var totalMs = 0.0;
        var timedOut = false;

        for (var i = 0; i < Repetitions; i++)
        {
            var copy = (int[])original.Clone();
            int[]? result = null;
            var elapsed = 0.0;

            var cts = new CancellationTokenSource(Timeout);
            var task = Task.Run(() =>
            {
                var sw = Stopwatch.StartNew();
                result = sorter.Sort(copy);
                sw.Stop();
                elapsed = sw.Elapsed.TotalMilliseconds;
            }, cts.Token);

            var completed = task.Wait(Timeout);
            if (!completed || cts.IsCancellationRequested)
            {
                timedOut = true;
                break;
            }

            totalMs += elapsed;
            if (sortedResult == null && result != null)
                sortedResult = result;
        }

        if (timedOut) return null;
        return totalMs / Repetitions;
    }

    private double MeasureSearch(ISearchable searcher, int[] sortedArr, int target)
    {
        searcher.Search(sortedArr, target);

        var sw = Stopwatch.StartNew();
        for (var i = 0; i < SearchRepetitions; i++)
            searcher.Search(sortedArr, target);
        sw.Stop();

        return sw.Elapsed.TotalMilliseconds / SearchRepetitions;
    }

    private void PrintTable(
        Dictionary<string, (string complexity, double?[] times)> sortResults,
        Dictionary<string, (string complexity, double?[] times)> searchResults)
    {
        var headers = new[] { "N=1.000", "N=10.000", "N=100.000", "N=1.000.000" };

        Console.WriteLine();
        Console.WriteLine("=== SORTING ALGORITHMS ===");
        PrintResultTable(sortResults, headers, 17, "ms", "F3");

        Console.WriteLine();
        Console.WriteLine("=== SEARCHING ALGORITHMS ===");
        PrintResultTable(searchResults, headers, 22, "ms", "F6");
    }

    private void PrintResultTable(
        Dictionary<string, (string complexity, double?[] times)> results,
        string[] headers,
        int nameColWidth,
        string unit,
        string format)
    {
        var h = $"| {"Algorithm".PadRight(nameColWidth)} | {"Complexity".PadRight(13)} |";
        h = headers.Aggregate(h, (current, hdr) => current + $" {hdr.PadLeft(16)} |");
        Console.WriteLine(h);

        var sep = $"|{new string('-', nameColWidth + 2)}|{new string('-', 15)}|";
        sep = headers.Aggregate(sep, (current, _) => current + $"{new string('-', 18)}|");
        Console.WriteLine(sep);

        foreach (var (name, (complexity, times)) in results)
        {
            var row = $"| {name.PadRight(nameColWidth)} | {complexity.PadRight(13)} |";
            row = times.Select(t => t.HasValue ? $"{t.Value.ToString(format)} {unit}" : "Timeout").Aggregate(row, (current, cell) => current + $" {cell.PadLeft(16)} |");
            Console.WriteLine(row);
        }
    }
}
