namespace AlgorithmBenchmark.Searching;

public interface ISearchable
{
    int Search(int[] sortedArr, int target);
    string Name { get; }
    string TimeComplexity { get; }
}
