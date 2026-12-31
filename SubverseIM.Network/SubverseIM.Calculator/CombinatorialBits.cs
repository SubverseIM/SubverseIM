
using System.Numerics;

namespace SubverseIM.Calculator;

internal static class CombinatorialBits
{
    // Precomputed Binomial Coefficients C(n, k) for 0 <= n, k <= 64
    private static readonly long[,] Binomial = BuildBinomialTable();

    private static long[,] BuildBinomialTable()
    {
        var table = new long[65, 65];
        for (int n = 0; n <= 64; n++)
        {
            table[n, 0] = 1;
            for (int k = 1; k <= n; k++)
            {
                table[n, k] = table[n - 1, k - 1] + table[n - 1, k];
            }
        }
        return table;
    }

    public static long Choose(int n, int k)
    {
        if (k < 0 || k > n) return 0;
        return Binomial[n, k];
    }

    /// <summary>
    /// Computes the 0-based colexicographical rank of a K-bit mask.
    /// Matches the exact sequence order produced by Gosper's hack.
    /// </summary>
    public static long Rank(ulong mask)
    {
        long rank = 0;
        int i = 1; // 1-based index of the set bit

        while (mask != 0)
        {
            int c = BitOperations.TrailingZeroCount(mask);
            rank += Binomial[c, i];
            mask &= mask - 1; // Clear lowest set bit
            i++;
        }

        return rank;
    }

    /// <summary>
    /// Converts a 0-based colexicographical rank back into a K-bit mask within M bits.
    /// </summary>
    public static ulong Unrank(long rank, int M, int K)
    {
        if (K == 0) return 0UL;

        ulong mask = 0UL;
        int c = M - 1;

        // Scan from highest bit position down to 0
        for (int i = K; i >= 1; i--)
        {
            // Find largest c such that C(c, i) <= rank
            while (Binomial[c, i] > rank)
            {
                c--;
            }

            mask |= 1UL << c;
            rank -= Binomial[c, i];
            c--;
        }

        return mask;
    }
}
