namespace AlgorithmBenchmark.Utils;

public static class ArrayGenerator
{
    private const int Seed = 42;
    private const int MinValue = 0;
    private const int MaxValue = 1_000_000;

    public static int[] Generate(int size)
    {
        var rng = new Random(Seed);
        var arr = new int[size];
        for (var i = 0; i < size; i++)
            arr[i] = rng.Next(MinValue, MaxValue + 1);
        return arr;
    }
}
