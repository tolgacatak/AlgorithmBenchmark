namespace AlgorithmBenchmark.Sorting;

public class SelectionSort : ISortable
{
    public string Name => "Selection Sort";
    public string TimeComplexity => "O(n²)";

    public int[] Sort(int[] arr)
    {
        var copy = (int[])arr.Clone();
        var n = copy.Length;

        for (var i = 0; i < n - 1; i++)
        {
            var minIdx = i;
            for (var j = i + 1; j < n; j++)
            {
                if (copy[j] < copy[minIdx])
                    minIdx = j;
            }

            if (minIdx != i)
                (copy[i], copy[minIdx]) = (copy[minIdx], copy[i]);
        }

        return copy;
    }
}
