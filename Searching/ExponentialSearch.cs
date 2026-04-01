namespace AlgorithmBenchmark.Searching;

public class ExponentialSearch : ISearchable
{
    public string Name => "Exponential Search";
    public string TimeComplexity => "O(log n)";

    public int Search(int[] sortedArr, int target)
    {
        var n = sortedArr.Length;
        if (n == 0) return -1;

        if (sortedArr[0] == target) return 0;

        var bound = 1;
        while (bound < n && sortedArr[bound] <= target)
            bound *= 2;

        return BinarySearch(sortedArr, target, bound / 2, Math.Min(bound, n - 1));
    }

    private int BinarySearch(int[] arr, int target, int left, int right)
    {
        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (arr[mid] == target)
                return mid;
            else if (arr[mid] < target)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return -1;
    }
}
