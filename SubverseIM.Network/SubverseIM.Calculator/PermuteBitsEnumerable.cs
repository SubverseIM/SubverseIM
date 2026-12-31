
using System.Collections;
using System.Numerics;
using System.Runtime.Intrinsics.X86;

namespace SubverseIM.Calculator;

public sealed class PermuteBitsEnumerable : IEnumerable<ulong>
{
    private readonly int _freeCount;
    private readonly int _k;
    private readonly ulong _allowedMask;
    private readonly int[]? _allowedBits;

    public PermuteBitsEnumerable(int M, int K, ulong excludeMask = 0UL)
    {
        if (M < 0 || M > 64) throw new ArgumentOutOfRangeException(nameof(M));
        if (K < 0 || K > M) throw new ArgumentOutOfRangeException(nameof(K));

        _k = K;
        ulong domainMask = M == 64 ? ulong.MaxValue : (1UL << M) - 1UL;
        _allowedMask = domainMask & ~excludeMask;
        _freeCount = BitOperations.PopCount(_allowedMask);

        // Only build index map if BMI2 hardware PDEP is unavailable
        if (!Bmi2.X64.IsSupported)
        {
            _allowedBits = new int[_freeCount];
            ulong temp = _allowedMask;
            int idx = 0;
            while (temp != 0)
            {
                _allowedBits[idx++] = BitOperations.TrailingZeroCount(temp);
                temp &= temp - 1;
            }
        }
    }

    public long TotalCount => CombinatorialBits.Choose(_freeCount, _k);

    public Enumerator GetEnumerator() => new(this);
    IEnumerator<ulong> IEnumerable<ulong>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public struct Enumerator : ISkipEnumerator<ulong>
    {
        private readonly PermuteBitsEnumerable _parent;
        private readonly long _total;
        private ulong _compactMask;
        private long _rank;
        private bool _started;

        internal Enumerator(PermuteBitsEnumerable parent)
        {
            _parent = parent;
            _total = parent.TotalCount;
            _compactMask = 0;
            _rank = -1;
            _started = false;
        }

        public ulong Current { get; private set; }
        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            if (_total == 0) return false;

            if (!_started)
            {
                _started = true;
                _rank = 0;
                _compactMask = _parent._k == 0 ? 0UL : (1UL << _parent._k) - 1UL;
                Current = Scatter(_compactMask);
                return true;
            }

            _rank++;
            if (_rank >= _total) return false;

            // Advance 1 step in O(1) using Gosper's hack
            ulong c = _compactMask & (ulong)-(long)_compactMask;
            ulong r = _compactMask + c;
            _compactMask = (((r ^ _compactMask) >> 2) / c) | r;

            Current = Scatter(_compactMask);
            return true;
        }

        /// <summary>
        /// Skips `count` combinations in O(M) time without iterating intermediate masks.
        /// Mirrors standard IEnumerator behavior: call MoveNext() afterward to read the next item.
        /// </summary>
        public bool Skip(long count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            if (count == 0) return _started ? _rank < _total : _total > 0;

            long targetRank = _started ? _rank + count : count - 1;
            if (targetRank >= _total)
            {
                _rank = _total;
                _started = true;
                return false;
            }

            _started = true;
            _rank = targetRank;
            _compactMask = CombinatorialBits.Unrank(_rank, _parent._freeCount, _parent._k);
            Current = Scatter(_compactMask);
            return true;
        }

        private ulong Scatter(ulong compactMask)
        {
            if (compactMask == 0) return 0UL;

            // Single-cycle hardware scatter on modern x86-64 CPUs
            if (Bmi2.X64.IsSupported)
            {
                return Bmi2.X64.ParallelBitDeposit(compactMask, _parent._allowedMask);
            }

            ulong result = 0UL;
            int[] map = _parent._allowedBits!;
            while (compactMask != 0)
            {
                int tz = BitOperations.TrailingZeroCount(compactMask);
                result |= 1UL << map[tz];
                compactMask &= compactMask - 1;
            }
            return result;
        }

        public void Reset()
        {
            _started = false;
            _rank = -1;
            _compactMask = 0;
            Current = 0;
        }

        public void Dispose() { }
    }
}
