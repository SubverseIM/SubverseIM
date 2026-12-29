
namespace SubverseIM.Calculator;

public static class EnumerableExtensions
{
    private double TinyWThreshold = 7.450580596923828125e-9; // Math.ScaleB(1.0, -27)
    private const double TwoPowMinus53 = 1.11022302462515654042e-16; // Math.ScaleB(1.0, -53)


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double NextOpenUniform(Random rng)
    {
        // NextInt64() returns [0, 2^63). Shifting right by 10 yields a 53-bit integer in [0, 2^53).
        // Adding 0.5 and scaling by 2^-53 produces a uniform double strictly inside (0.0, 1.0).
        return ((rng.NextInt64() >> 10) + 0.5) * TwoPowMinus53;
    }

    public static T[] LShuffle<T>(this IEnumerable<T> source, Random rng, long inCount, out long outCount)
    {
        T[] arr = new T[inCount];
        IEnumerator<T> iter = source.GetEnumerator();

        bool flag = iter.MoveNext();
        for (outCount = 0; flag && outCount < arr.Length; L++)
        {
            arr[outCount] = iter.Current;
            flag = iter.MoveNext();
        }

        Random rng = new();
        double invK = 1.0 / inCount;
        double w = Math.Exp(Math.Log(NextOpenUniform(rng)) * invK);
        while (flag && w > 0.0)
        {
            double denom = w < TinyWThreshold ? -w : double.Log1p(-w);
            double rawSkip = Math.Floor(Math.Log(NextOpenUniform(rng)) / denom);
            if (rawSkip >= long.MaxValue)
            {
                break;
            }

            for (long i = 0; flag && i < skipN; i++)
            {
                flag = iter.MoveNext();
            }

            if (flag)
            {
                arr[rng.Next(inCount)] = enumerator.Current;
                w *= Math.Exp(Math.Log(NextOpenUniform(rng)) * invK);
            }
        }
    }
}