using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

namespace System;

internal static class PackedSpanHelpers
{
	private interface ITransform
	{
		static abstract short TransformInput(short input);

		static abstract Vector128<byte> TransformInput(Vector128<byte> input);

		static abstract Vector256<byte> TransformInput(Vector256<byte> input);

		static abstract Vector512<byte> TransformInput(Vector512<byte> input);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private readonly struct NopTransform : ITransform
	{
		public static short TransformInput(short input)
		{
			return input;
		}

		public static Vector128<byte> TransformInput(Vector128<byte> input)
		{
			return input;
		}

		public static Vector256<byte> TransformInput(Vector256<byte> input)
		{
			return input;
		}

		public static Vector512<byte> TransformInput(Vector512<byte> input)
		{
			return input;
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private readonly struct Or20Transform : ITransform
	{
		public static short TransformInput(short input)
		{
			return (short)(input | 0x20);
		}

		public static Vector128<byte> TransformInput(Vector128<byte> input)
		{
			return input | Vector128.Create((byte)32);
		}

		public static Vector256<byte> TransformInput(Vector256<byte> input)
		{
			return input | Vector256.Create((byte)32);
		}

		public static Vector512<byte> TransformInput(Vector512<byte> input)
		{
			return input | Vector512.Create((byte)32);
		}
	}

	public static bool PackedIndexOfIsSupported => Sse2.IsSupported;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool CanUsePackedIndexOf<T>(T value)
	{
		return (uint)(Unsafe.BitCast<T, ushort>(value) - 1) < 254u;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOf(ref char searchSpace, char value, int length)
	{
		return IndexOf<SpanHelpers.DontNegate<short>, NopTransform>(ref Unsafe.As<char, short>(ref searchSpace), (short)value, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOfAnyExcept(ref char searchSpace, char value, int length)
	{
		return IndexOf<SpanHelpers.Negate<short>, NopTransform>(ref Unsafe.As<char, short>(ref searchSpace), (short)value, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOfAny(ref char searchSpace, char value0, char value1, int length)
	{
		return IndexOfAny<SpanHelpers.DontNegate<short>, NopTransform>(ref Unsafe.As<char, short>(ref searchSpace), (short)value0, (short)value1, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOfAnyExcept(ref char searchSpace, char value0, char value1, int length)
	{
		return IndexOfAny<SpanHelpers.Negate<short>, NopTransform>(ref Unsafe.As<char, short>(ref searchSpace), (short)value0, (short)value1, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOfAny(ref char searchSpace, char value0, char value1, char value2, int length)
	{
		return IndexOfAny<SpanHelpers.DontNegate<short>>(ref Unsafe.As<char, short>(ref searchSpace), (short)value0, (short)value1, (short)value2, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOfAnyExcept(ref char searchSpace, char value0, char value1, char value2, int length)
	{
		return IndexOfAny<SpanHelpers.Negate<short>>(ref Unsafe.As<char, short>(ref searchSpace), (short)value0, (short)value1, (short)value2, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOfAnyIgnoreCase(ref char searchSpace, char value, int length)
	{
		return IndexOf<SpanHelpers.DontNegate<short>, Or20Transform>(ref Unsafe.As<char, short>(ref searchSpace), (short)value, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOfAnyExceptIgnoreCase(ref char searchSpace, char value, int length)
	{
		return IndexOf<SpanHelpers.Negate<short>, Or20Transform>(ref Unsafe.As<char, short>(ref searchSpace), (short)value, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOfAnyIgnoreCase(ref char searchSpace, char value0, char value1, int length)
	{
		return IndexOfAny<SpanHelpers.DontNegate<short>, Or20Transform>(ref Unsafe.As<char, short>(ref searchSpace), (short)value0, (short)value1, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOfAnyExceptIgnoreCase(ref char searchSpace, char value0, char value1, int length)
	{
		return IndexOfAny<SpanHelpers.Negate<short>, Or20Transform>(ref Unsafe.As<char, short>(ref searchSpace), (short)value0, (short)value1, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOfAnyInRange(ref char searchSpace, char lowInclusive, char rangeInclusive, int length)
	{
		return IndexOfAnyInRange<SpanHelpers.DontNegate<short>>(ref Unsafe.As<char, short>(ref searchSpace), (short)lowInclusive, (short)rangeInclusive, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOfAnyExceptInRange(ref char searchSpace, char lowInclusive, char rangeInclusive, int length)
	{
		return IndexOfAnyInRange<SpanHelpers.Negate<short>>(ref Unsafe.As<char, short>(ref searchSpace), (short)lowInclusive, (short)rangeInclusive, length);
	}

	public static bool Contains(ref short searchSpace, short value, int length)
	{
		if (length < Vector128<short>.Count)
		{
			nuint num = 0u;
			if (length >= 4)
			{
				length -= 4;
				if (searchSpace == value || Unsafe.Add(ref searchSpace, 1) == value || Unsafe.Add(ref searchSpace, 2) == value || Unsafe.Add(ref searchSpace, 3) == value)
				{
					return true;
				}
				num = 4u;
			}
			while (length > 0)
			{
				length--;
				if (Unsafe.Add(ref searchSpace, num) == value)
				{
					return true;
				}
				num++;
			}
		}
		else
		{
			ref short reference = ref searchSpace;
			if (false)
			{
			}
			if (false)
			{
			}
			Vector128<byte> left = Vector128.Create((byte)value);
			_ = 0;
			if (length > 2 * Vector128<short>.Count)
			{
				ref short right = ref Unsafe.Add(ref searchSpace, length - 2 * Vector128<short>.Count);
				do
				{
					Vector128<short> source = Vector128.LoadUnsafe(in reference);
					Vector128<short> source2 = Vector128.LoadUnsafe(in reference, (nuint)Vector128<short>.Count);
					Vector128<byte> right2 = PackSources(source, source2);
					if (Vector128.Equals(left, right2) != Vector128<byte>.Zero)
					{
						return true;
					}
					reference = ref Unsafe.Add(ref reference, 2 * Vector128<short>.Count);
				}
				while (Unsafe.IsAddressLessThan(in reference, in right));
			}
			ref short reference2 = ref Unsafe.Add(ref searchSpace, length - Vector128<short>.Count);
			Vector128<short> source3 = Vector128.LoadUnsafe(in Unsafe.IsAddressGreaterThan(in reference, in reference2) ? ref reference2 : ref reference);
			Vector128<short> source4 = Vector128.LoadUnsafe(in reference2);
			Vector128<byte> right3 = PackSources(source3, source4);
			if (Vector128.Equals(left, right3) != Vector128<byte>.Zero)
			{
				return true;
			}
		}
		return false;
	}

	private static int IndexOf<TNegator, TTransform>(ref short searchSpace, short value, int length) where TNegator : struct, SpanHelpers.INegator<short> where TTransform : struct, ITransform
	{
		if (length < Vector128<short>.Count)
		{
			nuint num = 0u;
			if (length >= 4)
			{
				length -= 4;
				if (TNegator.NegateIfNeeded(TTransform.TransformInput(searchSpace) == value))
				{
					return 0;
				}
				if (TNegator.NegateIfNeeded(TTransform.TransformInput(Unsafe.Add(ref searchSpace, 1)) == value))
				{
					return 1;
				}
				if (TNegator.NegateIfNeeded(TTransform.TransformInput(Unsafe.Add(ref searchSpace, 2)) == value))
				{
					return 2;
				}
				if (TNegator.NegateIfNeeded(TTransform.TransformInput(Unsafe.Add(ref searchSpace, 3)) == value))
				{
					return 3;
				}
				num = 4u;
			}
			while (length > 0)
			{
				length--;
				if (TNegator.NegateIfNeeded(TTransform.TransformInput(Unsafe.Add(ref searchSpace, num)) == value))
				{
					return (int)num;
				}
				num++;
			}
		}
		else
		{
			ref short reference = ref searchSpace;
			if (false)
			{
			}
			if (false)
			{
			}
			Vector128<byte> left = Vector128.Create((byte)value);
			_ = 0;
			if (length > 2 * Vector128<short>.Count)
			{
				ref short right = ref Unsafe.Add(ref searchSpace, length - 2 * Vector128<short>.Count);
				do
				{
					Vector128<short> source = Vector128.LoadUnsafe(in reference);
					Vector128<short> source2 = Vector128.LoadUnsafe(in reference, (nuint)Vector128<short>.Count);
					Vector128<byte> right2 = TTransform.TransformInput(PackSources(source, source2));
					Vector128<byte> result = Vector128.Equals(left, right2);
					result = NegateIfNeeded<TNegator>(result);
					if (result != Vector128<byte>.Zero)
					{
						return ComputeFirstIndex(ref searchSpace, ref reference, result);
					}
					reference = ref Unsafe.Add(ref reference, 2 * Vector128<short>.Count);
				}
				while (Unsafe.IsAddressLessThan(in reference, in right));
			}
			ref short reference2 = ref Unsafe.Add(ref searchSpace, length - Vector128<short>.Count);
			ref short reference3 = ref Unsafe.IsAddressGreaterThan(in reference, in reference2) ? ref reference2 : ref reference;
			Vector128<short> source3 = Vector128.LoadUnsafe(in reference3);
			Vector128<short> source4 = Vector128.LoadUnsafe(in reference2);
			Vector128<byte> right3 = TTransform.TransformInput(PackSources(source3, source4));
			Vector128<byte> result2 = Vector128.Equals(left, right3);
			result2 = NegateIfNeeded<TNegator>(result2);
			if (result2 != Vector128<byte>.Zero)
			{
				return ComputeFirstIndexOverlapped(ref searchSpace, ref reference3, ref reference2, result2);
			}
		}
		return -1;
	}

	private static int IndexOfAny<TNegator, TTransform>(ref short searchSpace, short value0, short value1, int length) where TNegator : struct, SpanHelpers.INegator<short> where TTransform : struct, ITransform
	{
		if (length < Vector128<short>.Count)
		{
			nuint num = 0u;
			if (length >= 4)
			{
				length -= 4;
				short num2 = TTransform.TransformInput(searchSpace);
				if (TNegator.NegateIfNeeded(num2 == value0 || num2 == value1))
				{
					return 0;
				}
				num2 = TTransform.TransformInput(Unsafe.Add(ref searchSpace, 1));
				if (TNegator.NegateIfNeeded(num2 == value0 || num2 == value1))
				{
					return 1;
				}
				num2 = TTransform.TransformInput(Unsafe.Add(ref searchSpace, 2));
				if (TNegator.NegateIfNeeded(num2 == value0 || num2 == value1))
				{
					return 2;
				}
				num2 = TTransform.TransformInput(Unsafe.Add(ref searchSpace, 3));
				if (TNegator.NegateIfNeeded(num2 == value0 || num2 == value1))
				{
					return 3;
				}
				num = 4u;
			}
			while (length > 0)
			{
				length--;
				short num2 = TTransform.TransformInput(Unsafe.Add(ref searchSpace, num));
				if (TNegator.NegateIfNeeded(num2 == value0 || num2 == value1))
				{
					return (int)num;
				}
				num++;
			}
		}
		else
		{
			ref short reference = ref searchSpace;
			if (false)
			{
			}
			if (false)
			{
			}
			Vector128<byte> left = Vector128.Create((byte)value0);
			Vector128<byte> left2 = Vector128.Create((byte)value1);
			_ = 0;
			if (length > 2 * Vector128<short>.Count)
			{
				ref short right = ref Unsafe.Add(ref searchSpace, length - 2 * Vector128<short>.Count);
				do
				{
					Vector128<short> source = Vector128.LoadUnsafe(in reference);
					Vector128<short> source2 = Vector128.LoadUnsafe(in reference, (nuint)Vector128<short>.Count);
					Vector128<byte> right2 = TTransform.TransformInput(PackSources(source, source2));
					Vector128<byte> result = Vector128.Equals(left, right2) | Vector128.Equals(left2, right2);
					result = NegateIfNeeded<TNegator>(result);
					if (result != Vector128<byte>.Zero)
					{
						return ComputeFirstIndex(ref searchSpace, ref reference, result);
					}
					reference = ref Unsafe.Add(ref reference, 2 * Vector128<short>.Count);
				}
				while (Unsafe.IsAddressLessThan(in reference, in right));
			}
			ref short reference2 = ref Unsafe.Add(ref searchSpace, length - Vector128<short>.Count);
			ref short reference3 = ref Unsafe.IsAddressGreaterThan(in reference, in reference2) ? ref reference2 : ref reference;
			Vector128<short> source3 = Vector128.LoadUnsafe(in reference3);
			Vector128<short> source4 = Vector128.LoadUnsafe(in reference2);
			Vector128<byte> right3 = TTransform.TransformInput(PackSources(source3, source4));
			Vector128<byte> result2 = Vector128.Equals(left, right3) | Vector128.Equals(left2, right3);
			result2 = NegateIfNeeded<TNegator>(result2);
			if (result2 != Vector128<byte>.Zero)
			{
				return ComputeFirstIndexOverlapped(ref searchSpace, ref reference3, ref reference2, result2);
			}
		}
		return -1;
	}

	private static int IndexOfAny<TNegator>(ref short searchSpace, short value0, short value1, short value2, int length) where TNegator : struct, SpanHelpers.INegator<short>
	{
		if (length < Vector128<short>.Count)
		{
			nuint num = 0u;
			if (length >= 4)
			{
				length -= 4;
				short num2 = searchSpace;
				if (TNegator.NegateIfNeeded(num2 == value0 || num2 == value1 || num2 == value2))
				{
					return 0;
				}
				num2 = Unsafe.Add(ref searchSpace, 1);
				if (TNegator.NegateIfNeeded(num2 == value0 || num2 == value1 || num2 == value2))
				{
					return 1;
				}
				num2 = Unsafe.Add(ref searchSpace, 2);
				if (TNegator.NegateIfNeeded(num2 == value0 || num2 == value1 || num2 == value2))
				{
					return 2;
				}
				num2 = Unsafe.Add(ref searchSpace, 3);
				if (TNegator.NegateIfNeeded(num2 == value0 || num2 == value1 || num2 == value2))
				{
					return 3;
				}
				num = 4u;
			}
			while (length > 0)
			{
				length--;
				short num2 = Unsafe.Add(ref searchSpace, num);
				if (TNegator.NegateIfNeeded(num2 == value0 || num2 == value1 || num2 == value2))
				{
					return (int)num;
				}
				num++;
			}
		}
		else
		{
			ref short reference = ref searchSpace;
			if (false)
			{
			}
			if (false)
			{
			}
			Vector128<byte> left = Vector128.Create((byte)value0);
			Vector128<byte> left2 = Vector128.Create((byte)value1);
			Vector128<byte> left3 = Vector128.Create((byte)value2);
			_ = 0;
			if (length > 2 * Vector128<short>.Count)
			{
				ref short right = ref Unsafe.Add(ref searchSpace, length - 2 * Vector128<short>.Count);
				do
				{
					Vector128<short> source = Vector128.LoadUnsafe(in reference);
					Vector128<short> source2 = Vector128.LoadUnsafe(in reference, (nuint)Vector128<short>.Count);
					Vector128<byte> right2 = PackSources(source, source2);
					Vector128<byte> result = Vector128.Equals(left, right2) | Vector128.Equals(left2, right2) | Vector128.Equals(left3, right2);
					result = NegateIfNeeded<TNegator>(result);
					if (result != Vector128<byte>.Zero)
					{
						return ComputeFirstIndex(ref searchSpace, ref reference, result);
					}
					reference = ref Unsafe.Add(ref reference, 2 * Vector128<short>.Count);
				}
				while (Unsafe.IsAddressLessThan(in reference, in right));
			}
			ref short reference2 = ref Unsafe.Add(ref searchSpace, length - Vector128<short>.Count);
			ref short reference3 = ref Unsafe.IsAddressGreaterThan(in reference, in reference2) ? ref reference2 : ref reference;
			Vector128<short> source3 = Vector128.LoadUnsafe(in reference3);
			Vector128<short> source4 = Vector128.LoadUnsafe(in reference2);
			Vector128<byte> right3 = PackSources(source3, source4);
			Vector128<byte> result2 = Vector128.Equals(left, right3) | Vector128.Equals(left2, right3) | Vector128.Equals(left3, right3);
			result2 = NegateIfNeeded<TNegator>(result2);
			if (result2 != Vector128<byte>.Zero)
			{
				return ComputeFirstIndexOverlapped(ref searchSpace, ref reference3, ref reference2, result2);
			}
		}
		return -1;
	}

	private static int IndexOfAnyInRange<TNegator>(ref short searchSpace, short lowInclusive, short rangeInclusive, int length) where TNegator : struct, SpanHelpers.INegator<short>
	{
		if (length < Vector128<short>.Count)
		{
			for (int i = 0; i < length; i++)
			{
				if (TNegator.NegateIfNeeded((uint)(Unsafe.Add(ref searchSpace, i) - lowInclusive) <= (uint)rangeInclusive))
				{
					return i;
				}
			}
		}
		else
		{
			ref short reference = ref searchSpace;
			if (false)
			{
			}
			if (false)
			{
			}
			Vector128<byte> vector = Vector128.Create((byte)lowInclusive);
			Vector128<byte> right = Vector128.Create((byte)rangeInclusive);
			_ = 0;
			if (length > 2 * Vector128<short>.Count)
			{
				ref short right2 = ref Unsafe.Add(ref searchSpace, length - 2 * Vector128<short>.Count);
				do
				{
					Vector128<short> source = Vector128.LoadUnsafe(in reference);
					Vector128<short> source2 = Vector128.LoadUnsafe(in reference, (nuint)Vector128<short>.Count);
					Vector128<byte> result = Vector128.LessThanOrEqual(PackSources(source, source2) - vector, right);
					result = NegateIfNeeded<TNegator>(result);
					if (result != Vector128<byte>.Zero)
					{
						return ComputeFirstIndex(ref searchSpace, ref reference, result);
					}
					reference = ref Unsafe.Add(ref reference, 2 * Vector128<short>.Count);
				}
				while (Unsafe.IsAddressLessThan(in reference, in right2));
			}
			ref short reference2 = ref Unsafe.Add(ref searchSpace, length - Vector128<short>.Count);
			ref short reference3 = ref Unsafe.IsAddressGreaterThan(in reference, in reference2) ? ref reference2 : ref reference;
			Vector128<short> source3 = Vector128.LoadUnsafe(in reference3);
			Vector128<short> source4 = Vector128.LoadUnsafe(in reference2);
			Vector128<byte> result2 = Vector128.LessThanOrEqual(PackSources(source3, source4) - vector, right);
			result2 = NegateIfNeeded<TNegator>(result2);
			if (result2 != Vector128<byte>.Zero)
			{
				return ComputeFirstIndexOverlapped(ref searchSpace, ref reference3, ref reference2, result2);
			}
		}
		return -1;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static Vector128<byte> PackSources(Vector128<short> source0, Vector128<short> source1)
	{
		return Sse2.PackUnsignedSaturate(source0, source1).AsByte();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static Vector128<byte> NegateIfNeeded<TNegator>(Vector128<byte> result) where TNegator : struct, SpanHelpers.INegator<short>
	{
		if (!(typeof(TNegator) == typeof(SpanHelpers.DontNegate<short>)))
		{
			return ~result;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int ComputeFirstIndex(ref short searchSpace, ref short current, Vector128<byte> equals)
	{
		return BitOperations.TrailingZeroCount(equals.ExtractMostSignificantBits()) + (int)((nuint)Unsafe.ByteOffset(in searchSpace, in current) / (nuint)2u);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int ComputeFirstIndexOverlapped(ref short searchSpace, ref short current0, ref short current1, Vector128<byte> equals)
	{
		int num = BitOperations.TrailingZeroCount(equals.ExtractMostSignificantBits());
		if (num >= Vector128<short>.Count)
		{
			current0 = ref current1;
			num -= Vector128<short>.Count;
		}
		return num + (int)((nuint)Unsafe.ByteOffset(in searchSpace, in current0) / (nuint)2u);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static Vector256<byte> FixUpPackedVector256Result(Vector256<byte> result)
	{
		return Avx2.Permute4x64(result.AsInt64(), 216).AsByte();
	}
}
