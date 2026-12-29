using System;

namespace LogicScript.Data
{
    public readonly struct BitsValue
    {
        public const int BitSize = 64;
        public static readonly BitsValue Zero = new BitsValue(0, 1);
        public static readonly BitsValue One = new BitsValue(1, 1);

        public readonly ulong Number;
        public readonly int Length;

        public bool IsSingleBit => Number == 0 || Number == 1;
        public bool IsOne => Number == 1;
        public bool AreAllBitsSet => Number == OneMask;
        public bool IsAnyBitSet => Number != 0;
        public BitsValue Negated => new BitsValue(OneMask ^ Number, Length);
        public BitsValue Truncated
        {
            get
            {
                ulong n = Number;
                int len = 0;

                while (n > 0)
                {
                    n >>= 1;
                    len++;
                }

                return new BitsValue(Number, len);
            }
        }
        public int PopulationCount
        {
            get
            {
#if NETCOREAPP3_0_OR_GREATER || NET5_0_OR_GREATER
                return System.Numerics.BitOperations.PopCount(Number);
#else
                const ulong m1 = 0x5555555555555555;
                const ulong m2 = 0x3333333333333333;
                const ulong m4 = 0x0f0f0f0f0f0f0f0f;
                const ulong h01 = 0x0101010101010101;

                ulong x = Number;
                x -= (x >> 1) & m1;
                x = (x & m2) + ((x >> 2) & m2);
                x = (x + (x >> 4)) & m4;
                return (int)((x * h01) >> 56);
#endif
            }
        }

        private ulong OneMask => (1UL << Length) - 1;

        public bool[] Bits
        {
            get
            {
                var bits = new bool[Length];
                FillBits(bits);
                return bits;
            }
        }

        public Span<bool> BitsSpan
        {
            get
            {
                return Bits;
            }
        }

        public bool this[int bitIndex] => ((Number >> bitIndex) & 1) == 1;

        public BitsValue(ulong number, int length)
        {
            this.Number = number;
            this.Length = length;
        }

        public BitsValue(ulong number) : this(number, BitsToFit(number))
        {
        }

        public BitsValue(Span<bool> bits)
        {
            if (bits.Length > BitSize)
                throw new ArgumentException($"Maximum bit size is {BitSize}");

            ulong n = 0;

            for (int i = 0; i < bits.Length; i++)
            {
                if (bits[i])
                    n |= 1UL << i;
            }

            this.Number = n;
            this.Length = bits.Length;
        }

        public override string ToString() => Number.ToString();

        public string ToStringBinary(int length) => Convert.ToString((long)Number, 2).PadLeft(length, '0');
        public string ToStringBinary() => ToStringBinary(Length);
        public string ToStringHex() => $"{Number:X}";

        public override bool Equals(object? obj)
        {
            if (obj is not BitsValue other)
                return false;

            return other == this;
        }

        public void FillBits(Span<bool> span)
        {
            if (span.Length < this.Length)
                throw new ArgumentException("Span is smaller than bit size");

            for (int i = 0; i < Length; i++)
            {
                span[i] = this[i];
            }
        }

        public void FillBits(Span<bool> span, int start, int end)
        {
            for (int i = 0; i < end - start; i++)
            {
                span[i] = this[i + start];
            }
        }

        public BitsValue Slice(int start, int size)
        {
            if (start < 0 || start >= Length)
                throw new ArgumentOutOfRangeException(nameof(start));

            if (size < 0 || start + size > Length)
                throw new ArgumentOutOfRangeException(nameof(size));

            return new BitsValue((Number >> start) & ((1UL << size) - 1), size);
        }

        public override int GetHashCode() => Number.GetHashCode();

        public BitsValue Resize(int newLength)
        {
            if (newLength > Length)
                return new BitsValue(Number, newLength);
            else if (newLength < Length)
                return new BitsValue(Number & ((1ul << newLength) - 1), newLength);

            return this;
        }

        public static int BitsToFit(ulong x)
        {
#if NETCOREAPP3_0_OR_GREATER || NET5_0_OR_GREATER
            return 64 - System.Numerics.BitOperations.LeadingZeroCount(x);
#else
            int count = 0;
            while (x != 0)
            {
                x &= x - 1;
                count++;
            }
            return 64 - count;
#endif
        }

        public static BitsValue FromBool(bool b) => b ? One : Zero;

        public static implicit operator BitsValue(ulong n) => new BitsValue(n);
        public static implicit operator BitsValue(long n) => new BitsValue((ulong)n);
        public static implicit operator BitsValue(uint n) => new BitsValue(n);
        public static implicit operator BitsValue(int n) => new BitsValue((ulong)n);
        public static implicit operator BitsValue(bool n) => n ? One : Zero;

        public static implicit operator ulong(BitsValue v) => v.Number;

        public static bool operator ==(BitsValue left, BitsValue right) => left.Number == right.Number;
        public static bool operator !=(BitsValue left, BitsValue right) => left.Number != right.Number;
        public static bool operator ==(BitsValue left, int right) => left.Number == (ulong)right;
        public static bool operator !=(BitsValue left, int right) => left.Number != (ulong)right;
        public static bool operator >(BitsValue left, BitsValue right) => left.Number > right.Number;
        public static bool operator <(BitsValue left, BitsValue right) => left.Number < right.Number;

        public static explicit operator int(BitsValue v) => (int)v.Number;
    }
}
