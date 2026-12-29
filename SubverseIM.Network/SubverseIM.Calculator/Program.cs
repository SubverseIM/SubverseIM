// See https://aka.ms/new-console-template for more information
using SubverseIM.Calculator;
using System.Numerics;

const int MIN_N = 2, MAX_N = 8;
const int MIN_K = 1, MAX_K = 16;

using StreamWriter writer = File.CreateText("results.csv");
writer.AutoFlush = true;

void WriteLine(string? s)
{
    Console.WriteLine(s);
    lock (writer)
    {
        writer.WriteLine(s);
    }
}

WriteLine("  N,  K, P(N:K)");
Parallel.For(MIN_N, MAX_N + 1, N =>
{
    ulong ident = BitMatrix.Identity(N).Bits;
    IEnumerable<ulong> PermuteBits(int M, int K)
    {
        if (K == 0)
        {
            yield return 0UL;
            yield break;
        }

        for (int i = K - 1; i < M; i++)
        {
            foreach (ulong v in PermuteBits(i, K - 1))
            {
                ulong r = (1UL << i) | v;
                if ((r & ident) == 0)
                {
                    yield return r;
                }
            }
        }
    }

    Parallel.For(MIN_K, MAX_K + 1, K =>
    {
        int L; ulong[] V = new ulong[1 << 24];
        IEnumerator<ulong> I = PermuteBits(N * N, K).GetEnumerator();

        bool flag = I.MoveNext();
        for (L = 0; flag && L < V.Length; L++)
        {
            V[L] = I.Current;
            flag = I.MoveNext();
        }

        Random rng = new();
        float W = MathF.Exp(MathF.Log(rng.NextSingle()) / L);
        while (flag)
        {
            float skipN = MathF.Floor(MathF.Log(rng.NextSingle()) / float.LogP1(-W)) + 1f;
            for (int i = 0; flag && i < skipN; i++)
            {
                flag = I.MoveNext();
            }

            if (flag)
            {
                V[rng.Next(L)] = I.Current;
                W *= MathF.Exp(MathF.Log(rng.NextSingle()) / L);
            }
        }

        long totalPopCount = 0, totalPermCount = 0;
        Parallel.For(0, L, i =>
        {
            BitMatrix A = new(N, V[i]);
            BitMatrix R_n = BitMatrix.Warshall(A);

            Interlocked.Add(ref totalPopCount, BitOperations.PopCount(R_n.Bits & ~ident));
            Interlocked.Increment(ref totalPermCount);
        });

        double P = totalPopCount / (double)(totalPermCount * N * (N - 1));
        WriteLine($"{N,3},{K,3},{P,7:F3}");
    });
});
