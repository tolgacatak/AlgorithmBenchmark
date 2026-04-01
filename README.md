# AlgorithmBenchmark

A C# console application for benchmarking sorting and searching algorithms with empirical performance measurements across varying input sizes.

## Overview

AlgorithmBenchmark measures and compares the real-world execution time of common algorithms, providing side-by-side results with their theoretical time complexities. It runs each algorithm on multiple input sizes (1K, 10K, 100K, 1M elements) and reports average execution times in a formatted table.

## Algorithms

### Sorting
| Algorithm | Time Complexity |
|-----------|----------------|
| Quick Sort | O(n log n) |
| Merge Sort | O(n log n) |
| Heap Sort | O(n log n) |
| Selection Sort | O(n²) |
| Radix Sort | O(d × n) |

### Searching
| Algorithm | Time Complexity |
|-----------|----------------|
| Binary Search | O(log n) |
| Exponential Search | O(log n) |

## Features

- Benchmarks across 4 input sizes: 1,000 / 10,000 / 100,000 / 1,000,000 elements
- Multiple runs with averaged results (3 repetitions for sorting, 1M iterations for searching)
- 5-minute timeout protection per algorithm
- Deterministic data generation (seeded RNG) for reproducible results
- System info reporting (OS, CPU cores, memory, .NET version)
- CSV export of benchmark results

## Project Structure

```
AlgorithmBenchmark/
├── Program.cs                 # Entry point
├── Sorting/
│   ├── ISortable.cs           # Sorting interface
│   ├── QuickSort.cs
│   ├── MergeSort.cs
│   ├── HeapSort.cs
│   ├── SelectionSort.cs
│   └── RadixSort.cs
├── Searching/
│   ├── ISearchable.cs         # Searching interface
│   ├── BinarySearch.cs
│   └── ExponentialSearch.cs
└── Utils/
    ├── BenchmarkRunner.cs     # Benchmark execution and reporting
    └── ArrayGenerator.cs      # Random array generation
```

## Requirements

- .NET 8.0

## Usage

```bash
dotnet run
```

## License

MIT
