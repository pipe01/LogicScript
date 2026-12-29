using System;

namespace LogicScript.Data
{
    /// <summary>
    /// An unsigned integer of up to <see cref="BitSize"/> bits, along with its length in bits.
    /// </summary>
    public readonly struct BitsValue
    {
        /// <summary>
        /// The maximum length of a value, in bits.
        /// </summary>
        public const int BitSize = 64;

        /// <summary>
        /// A single bit set to 0.
        /// </summary>
        public static readonly BitsValue Zero = new BitsValue(0, 1);

        /// <summary>
        /// A single bit set to 1.
        /// </summary>
        public static readonly BitsValue One = new BitsValue(1, 1);

        /// <summary>
        /// The numeric value.
        /// </summary>
        public readonly ulong Number;

        /// <summary>
        /// The length of this value, in bits.
        /// </summary>
        public readonly int Length;

        /// <summary>
        /// Whether all of the bits within <see cref="Length"/> are set.
        /// </summary>
        public bool AreAllBitsSet => Number == OneMask;

        /// <summary>
        /// A value of the same length with all of its bits flipped.
        /// </summary>
        public BitsValue Negated => new BitsValue(OneMask ^ Number, Length);

        /// <summary>
        /// The same number, with the minimum length needed to represent it. The length will be 0 if the number is 0.
        /// </summary>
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

        /// <summary>
        /// The number of bits that are set.
        /// </summary>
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

        private ulong OneMask => MaskOf(Length);

        internal static ulong MaskOf(int length) => length >= BitSize ? ulong.MaxValue : (1UL << length) - 1;

        /// <summary>
        /// A new array containing each of the bits in this value, starting from the least significant one.
        /// </summary>
        public bool[] Bits
        {
            get
            {
                var bits = new bool[Length];
                FillBits(bits);
                return bits;
            }
        }

        /// <summary>
        /// A span over a new array containing each of the bits in this value, starting from the least significant one.
        /// </summary>
        public Span<bool> BitsSpan
        {
            get
            {
                return Bits;
            }
        }

        /// <summary>
        /// Gets whether a bit is set.
        /// </summary>
        /// <param name="bitIndex">The index of the bit, where 0 is the least significant one.</param>
        public bool this[int bitIndex] => ((Number >> bitIndex) & 1) == 1;

        /// <summary>
        /// Creates a value with an explicit length.
        /// </summary>
        /// <remarks><paramref name="number"/> is not truncated to fit <paramref name="length"/>.</remarks>
        /// <param name="number">The numeric value.</param>
        /// <param name="length">The length of the value, in bits.</param>
        public BitsValue(ulong number, int length)
        {
            this.Number = number;
            this.Length = length;
        }

        /// <summary>
        /// Creates a value whose length is determined by <see cref="BitsToFit"/>.
        /// </summary>
        /// <param name="number">The numeric value.</param>
        public BitsValue(ulong number) : this(number, BitsToFit(number))
        {
        }

        /// <summary>
        /// Creates a value from individual bits.
        /// </summary>
        /// <param name="bits">The bits that make up the value, starting from the least significant one.</param>
        /// <exception cref="ArgumentException">There are more than <see cref="BitSize"/> bits.</exception>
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

        /// <summary>
        /// Returns the numeric value in decimal.
        /// </summary>
        public override string ToString() => Number.ToString();

        /// <summary>
        /// Returns the numeric value in binary, padded with zeros on the left.
        /// </summary>
        /// <param name="length">The minimum number of digits to return.</param>
        public string ToStringBinary(int length) => Convert.ToString((long)Number, 2).PadLeft(length, '0');

        /// <summary>
        /// Returns the numeric value in binary, padded with zeros on the left up to <see cref="Length"/>.
        /// </summary>
        public string ToStringBinary() => ToStringBinary(Length);

        /// <summary>
        /// Returns the numeric value in uppercase hexadecimal, without any prefix or padding.
        /// </summary>
        public string ToStringHex() => $"{Number:X}";

        /// <summary>
        /// Returns whether <paramref name="obj"/> is a <see cref="BitsValue"/> with the same numeric value, regardless of its length.
        /// </summary>
        public override bool Equals(object? obj)
        {
            if (obj is not BitsValue other)
                return false;

            return other == this;
        }

        /// <summary>
        /// Copies all of the bits in this value into a span, starting from the least significant one.
        /// </summary>
        /// <param name="span">The span to write to.</param>
        /// <exception cref="ArgumentException">The span is shorter than <see cref="Length"/>.</exception>
        public void FillBits(Span<bool> span)
        {
            if (span.Length < this.Length)
                throw new ArgumentException("Span is smaller than bit size");

            for (int i = 0; i < Length; i++)
            {
                span[i] = this[i];
            }
        }

        /// <summary>
        /// Copies a range of bits into the beginning of a span, starting from the least significant one.
        /// </summary>
        /// <param name="span">The span to write to.</param>
        /// <param name="start">The index of the first bit to copy.</param>
        /// <param name="end">The index of the bit after the last one to copy.</param>
        public void FillBits(Span<bool> span, int start, int end)
        {
            for (int i = 0; i < end - start; i++)
            {
                span[i] = this[i + start];
            }
        }

        /// <summary>
        /// Extracts a range of bits.
        /// </summary>
        /// <param name="start">The index of the first bit to extract, where 0 is the least significant one.</param>
        /// <param name="size">The number of bits to extract.</param>
        /// <returns>A value of length <paramref name="size"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The range is not contained within this value.</exception>
        public BitsValue Slice(int start, int size)
        {
            if (start < 0 || start >= Length)
                throw new ArgumentOutOfRangeException(nameof(start));

            if (size < 0 || start + size > Length)
                throw new ArgumentOutOfRangeException(nameof(size));

            return new BitsValue((Number >> start) & MaskOf(size), size);
        }

        /// <inheritdoc/>
        public override int GetHashCode() => Number.GetHashCode();

        /// <summary>
        /// Changes the length of this value, discarding the most significant bits if the new length is shorter.
        /// </summary>
        /// <param name="newLength">The new length, in bits.</param>
        public BitsValue Resize(int newLength)
        {
            if (newLength > Length)
                return new BitsValue(Number, newLength);
            else if (newLength < Length)
                return new BitsValue(Number & MaskOf(newLength), newLength);

            return this;
        }

        /// <summary>
        /// Calculates the minimum number of bits needed to represent a number.
        /// </summary>
        /// <param name="x">The number to measure.</param>
        public static int BitsToFit(ulong x)
        {
#if NETCOREAPP3_0_OR_GREATER || NET5_0_OR_GREATER
            return 64 - System.Numerics.BitOperations.LeadingZeroCount(x);
#else
            int count = 0;
            while (x != 0)
            {
                x >>= 1;
                count++;
            }
            return count;
#endif
        }

        /// <summary>
        /// Converts a boolean into a single bit.
        /// </summary>
        /// <param name="b">The boolean to convert.</param>
        /// <returns><see cref="One"/> if <paramref name="b"/> is true, <see cref="Zero"/> otherwise.</returns>
        public static BitsValue FromBool(bool b) => b ? One : Zero;

        /// <summary>
        /// Converts a number into a value whose length is determined by <see cref="BitsToFit"/>.
        /// </summary>
        public static implicit operator BitsValue(ulong n) => new BitsValue(n);

        /// <summary>
        /// Reinterprets a number as unsigned and converts it into a value whose length is determined by <see cref="BitsToFit"/>.
        /// </summary>
        public static implicit operator BitsValue(long n) => new BitsValue((ulong)n);

        /// <summary>
        /// Converts a number into a value whose length is determined by <see cref="BitsToFit"/>.
        /// </summary>
        public static implicit operator BitsValue(uint n) => new BitsValue(n);

        /// <summary>
        /// Sign-extends a number to 64 bits, reinterprets it as unsigned and converts it into a value whose length is determined by <see cref="BitsToFit"/>.
        /// </summary>
        public static implicit operator BitsValue(int n) => new BitsValue((ulong)n);

        /// <summary>
        /// Converts a boolean into a single bit.
        /// </summary>
        public static implicit operator BitsValue(bool n) => n ? One : Zero;

        /// <summary>
        /// Gets the numeric value.
        /// </summary>
        public static implicit operator ulong(BitsValue v) => v.Number;

        /// <summary>
        /// Returns whether two values are numerically equal, regardless of their length.
        /// </summary>
        public static bool operator ==(BitsValue left, BitsValue right) => left.Number == right.Number;

        /// <summary>
        /// Returns whether two values are numerically different, regardless of their length.
        /// </summary>
        public static bool operator !=(BitsValue left, BitsValue right) => left.Number != right.Number;

        /// <summary>
        /// Returns whether a value is numerically equal to an integer.
        /// </summary>
        public static bool operator ==(BitsValue left, int right) => left.Number == (ulong)right;

        /// <summary>
        /// Returns whether a value is numerically different to an integer.
        /// </summary>
        public static bool operator !=(BitsValue left, int right) => left.Number != (ulong)right;

        /// <summary>
        /// Returns whether the left value is numerically greater than the right one.
        /// </summary>
        public static bool operator >(BitsValue left, BitsValue right) => left.Number > right.Number;

        /// <summary>
        /// Returns whether the left value is numerically lesser than the right one.
        /// </summary>
        public static bool operator <(BitsValue left, BitsValue right) => left.Number < right.Number;

        /// <summary>
        /// Gets the numeric value as a signed integer, discarding any bits that don't fit.
        /// </summary>
        public static explicit operator int(BitsValue v) => (int)v.Number;
    }
}
