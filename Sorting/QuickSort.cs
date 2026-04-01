namespace AlgorithmBenchmark.Sorting;

public class QuickSort : ISortable
{
    public string Name => "Quick Sort";
    public string TimeComplexity => "O(n log n)";

    public int[] Sort(int[] arr)
    {
        var copy = (int[])arr.Clone();
        QuickSortRecursive(copy, 0, copy.Length - 1);
        return copy;
    }

    private void QuickSortRecursive(int[] arr, int low, int high)
    {
        if (low >= high) return;

        var pivotIndex = Partition(arr, low, high);
        QuickSortRecursive(arr, low, pivotIndex - 1);
        QuickSortRecursive(arr, pivotIndex + 1, high);
    }

    private int Partition(int[] arr, int low, int high)
    {
        var mid = low + (high - low) / 2;

        if (arr[low] > arr[mid])
            (arr[low], arr[mid]) = (arr[mid], arr[low]);
        if (arr[low] > arr[high])
            (arr[low], arr[high]) = (arr[high], arr[low]);
        if (arr[mid] > arr[high])
            (arr[mid], arr[high]) = (arr[high], arr[mid]);

        (arr[mid], arr[high]) = (arr[high], arr[mid]);
        var pivot = arr[high];

        var i = low - 1;
        for (var j = low; j < high; j++)
        {
            if (arr[j] <= pivot)
            {
                i++;
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
        }

        (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);
        return i + 1;
    }
}
