namespace AlgorithmBenchmark.Sorting;

public class HeapSort : ISortable
{
    public string Name => "Heap Sort";
    public string TimeComplexity => "O(n log n)";

    public int[] Sort(int[] arr)
    {
        var copy = (int[])arr.Clone();
        var n = copy.Length;

        for (var i = n / 2 - 1; i >= 0; i--)
            Heapify(copy, n, i);

        for (var i = n - 1; i > 0; i--)
        {
            (copy[0], copy[i]) = (copy[i], copy[0]);
            Heapify(copy, i, 0);
        }

        return copy;
    }

    private void Heapify(int[] arr, int n, int i)
    {
        var largest = i;
        var left = 2 * i + 1;
        var right = 2 * i + 2;

        if (left < n && arr[left] > arr[largest])
            largest = left;

        if (right < n && arr[right] > arr[largest])
            largest = right;

        if (largest != i)
        {
            (arr[i], arr[largest]) = (arr[largest], arr[i]);
            Heapify(arr, n, largest);
        }
    }
}
