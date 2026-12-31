
using System.Runtime.CompilerServices;

namespace SubverseIM.Calculator;

public static partial class EnumerableExtensions
{
    private const double TinyWThreshold = 7.450580596923828125e-9; // Math.ScaleB(1.0, -27)
    private const double TwoPowMinus53 = 1.11022302462515654042e-16; // Math.ScaleB(1.0, -53)


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double NextOpenUniform(Random rng)
    {
        // NextInt64() returns [0, 2^63). Shifting right by 10 yields a 53-bit integer in [0, 2^53).
        // Adding 0.5 and scaling by 2^-53 produces a uniform double strictly inside (0.0, 1.0).
        return ((rng.NextInt64() >> 10) + 0.5) * TwoPowMinus53;
    }

    public static Memory<T> Sample<T>(this IEnumerable<T> source, Memory<T> reservoir, Random? rng = null)
    {
        rng ??= Random.Shared;
        using IEnumerator<T> enumerator = source.GetEnumerator();

        int count; bool flag = enumerator.MoveNext();
        for (count = 0; flag && count < reservoir.Length; count++)
        {
            reservoir.Span[count] = enumerator.Current;
            flag = enumerator.MoveNext();
        }

        if (flag)
        {
            double invK = 1.0 / count;
            double w = Math.Exp(Math.Log(NextOpenUniform(rng)) * invK);
            while (w > 0.0)
            {
                double denom = w < TinyWThreshold ? -w : double.LogP1(-w);
                double rawSkip = Math.Floor(Math.Log(NextOpenUniform(rng)) / denom) + 1;
                if (rawSkip > long.MaxValue || !enumerator.Skip((long)rawSkip))
                {
                    break;
                }
                else
                {
                    reservoir.Span[rng.Next(count)] = enumerator.Current;
                    w *= Math.Exp(Math.Log(NextOpenUniform(rng)) * invK);
                }
            }
        }

        return reservoir[..count];
    }
}
