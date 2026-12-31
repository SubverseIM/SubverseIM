
using SubverseIM.Calculator;
using System.Numerics;

const int MIN_N = 2, MAX_N = 8;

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
    Parallel.For(1, N * (N - 1) + 1, K =>
    {
        IEnumerable<ulong> permuteBits = new PermuteBitsEnumerable(N * N, K, ident);
        ReadOnlyMemory<ulong> V = permuteBits.Sample(new ulong[1 << 24], new());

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
