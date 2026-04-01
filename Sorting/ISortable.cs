namespace AlgorithmBenchmark.Sorting;

public interface ISortable
{
    int[] Sort(int[] arr);
    string Name { get; }
    string TimeComplexity { get; }
}
