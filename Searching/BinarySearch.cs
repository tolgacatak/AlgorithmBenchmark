namespace AlgorithmBenchmark.Searching;

public class BinarySearch : ISearchable
{
    public string Name => "Binary Search";
    public string TimeComplexity => "O(log n)";

    public int Search(int[] sortedArr, int target)
    {
        int left = 0, right = sortedArr.Length - 1;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (sortedArr[mid] == target)
                return mid;
            else if (sortedArr[mid] < target)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return -1;
    }
}
