namespace AlgorithmBenchmark.Sorting;

public class RadixSort : ISortable
{
    public string Name => "Radix Sort";
    public string TimeComplexity => "O(d * n)";

    public int[] Sort(int[] arr)
    {
        var copy = (int[])arr.Clone();
        if (copy.Length == 0) return copy;

        var max = copy[0];
        foreach (var val in copy)
            if (val > max) max = val;

        for (var exp = 1; max / exp > 0; exp *= 10)
            CountingSortByDigit(copy, exp);

        return copy;
    }

    private void CountingSortByDigit(int[] arr, int exp)
    {
        var n = arr.Length;
        var output = new int[n];
        var count = new int[10];

        foreach (var val in arr)
            count[(val / exp) % 10]++;

        for (var i = 1; i < 10; i++)
            count[i] += count[i - 1];

        for (var i = n - 1; i >= 0; i--)
        {
            var digit = (arr[i] / exp) % 10;
            output[--count[digit]] = arr[i];
        }

        Array.Copy(output, arr, n);
    }
}
