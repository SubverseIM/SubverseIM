// See https://aka.ms/new-console-template for more information
using SubverseIM.Calculator;
using System.Numerics;

const int MIN_N = 2, MAX_N = 8;
const int MIN_K = 1, MAX_K = 64;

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
    Parallel.For(MIN_K, MAX_K + 1, K =>
    {
        if (N * N > K) return;

        IEnumerable<ulong> permuteBits = new PermuteBitsEnumerable(N * N, K, ident);
        ReadOnlyMemory<ulong> V = permuteBits.Shuffle(new ulong[1 << 24], new());

        long totalPopCount = 0, totalPermCount = 0;
        Parallel.For(0, V.Length, i =>
        {
            BitMatrix A = new(N, V.Span[i]);
            BitMatrix R_n = BitMatrix.Warshall(A);

            Interlocked.Add(ref totalPopCount, BitOperations.PopCount(R_n.Bits & ~ident));
            Interlocked.Increment(ref totalPermCount);
        });

        double P = totalPopCount / (double)(totalPermCount * N * (N - 1));
        WriteLine($"{N,3},{K,3},{P,7:F3}");
    });
});
