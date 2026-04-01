namespace AlgorithmBenchmark.Sorting;

public class MergeSort : ISortable
{
    public string Name => "Merge Sort";
    public string TimeComplexity => "O(n log n)";

    public int[] Sort(int[] arr)
    {
        var copy = (int[])arr.Clone();
        MergeSortRecursive(copy, 0, copy.Length - 1);
        return copy;
    }

    private void MergeSortRecursive(int[] arr, int left, int right)
    {
        if (left >= right) return;

        var mid = left + (right - left) / 2;
        MergeSortRecursive(arr, left, mid);
        MergeSortRecursive(arr, mid + 1, right);
        Merge(arr, left, mid, right);
    }

    private void Merge(int[] arr, int left, int mid, int right)
    {
        var n1 = mid - left + 1;
        var n2 = right - mid;

        var leftArr = new int[n1];
        var rightArr = new int[n2];

        Array.Copy(arr, left, leftArr, 0, n1);
        Array.Copy(arr, mid + 1, rightArr, 0, n2);

        int i = 0, j = 0, k = left;
        while (i < n1 && j < n2)
        {
            if (leftArr[i] <= rightArr[j])
                arr[k++] = leftArr[i++];
            else
                arr[k++] = rightArr[j++];
        }

        while (i < n1) arr[k++] = leftArr[i++];
        while (j < n2) arr[k++] = rightArr[j++];
    }
}
