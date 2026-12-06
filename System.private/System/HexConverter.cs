using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Text.Unicode;

namespace System;

internal static class HexConverter
{
	public enum Casing : uint
	{
		Upper = 0u,
		Lower = 8224u
	}

	public static ReadOnlySpan<byte> CharToHexLookup => new byte[256]
	{
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 0, 1,
		2, 3, 4, 5, 6, 7, 8, 9, 255, 255,
		255, 255, 255, 255, 255, 10, 11, 12, 13, 14,
		15, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 10, 11, 12,
		13, 14, 15, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 255, 255, 255, 255, 255
	};

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ToCharsBuffer(byte value, Span<char> buffer, int startingIndex = 0, Casing casing = Casing.Upper)
	{
		uint num = (uint)(((value & 0xF0) << 4) + (value & 0xF) - 35209);
		uint num2 = ((((0 - num) & 0x7070) >> 4) + num + 47545) | (uint)casing;
		buffer[startingIndex + 1] = (char)(num2 & 0xFF);
		buffer[startingIndex] = (char)(num2 >> 8);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static (Vector128<byte>, Vector128<byte>) AsciiToHexVector128(Vector128<byte> src, Vector128<byte> hexMap)
	{
		Vector128<byte> left = Vector128.ShiftRightLogical(src.AsUInt64(), 4).AsByte();
		Vector128<byte> vector = Vector128.UnpackLow(left, src);
		Vector128<byte> vector2 = Vector128.UnpackHigh(left, src);
		return (Vector128.ShuffleUnsafe(hexMap, vector & Vector128.Create((byte)15)), Vector128.ShuffleUnsafe(hexMap, vector2 & Vector128.Create((byte)15)));
	}

	private static void EncodeToUtf16_Vector128(ReadOnlySpan<byte> bytes, Span<char> chars, Casing casing)
	{
		ref byte reference = ref MemoryMarshal.GetReference(bytes);
		ref ushort destination = ref Unsafe.As<char, ushort>(ref MemoryMarshal.GetReference(chars));
		Vector128<byte> hexMap = ((casing == Casing.Upper) ? Vector128.Create((byte)48, (byte)49, (byte)50, (byte)51, (byte)52, (byte)53, (byte)54, (byte)55, (byte)56, (byte)57, (byte)65, (byte)66, (byte)67, (byte)68, (byte)69, (byte)70) : Vector128.Create((byte)48, (byte)49, (byte)50, (byte)51, (byte)52, (byte)53, (byte)54, (byte)55, (byte)56, (byte)57, (byte)97, (byte)98, (byte)99, (byte)100, (byte)101, (byte)102));
		nuint num = 0u;
		nuint num2 = (nuint)bytes.Length - (nuint)Vector128<int>.Count;
		while (true)
		{
			Vector128.Widen(AsciiToHexVector128(Vector128.CreateScalar(Unsafe.ReadUnaligned<uint>(in Unsafe.Add(ref reference, num))).AsByte(), hexMap).Item1).Lower.StoreUnsafe(ref destination, num * 2);
			num += (nuint)Vector128<int>.Count;
			if (num == (nuint)bytes.Length)
			{
				break;
			}
			if (num > num2)
			{
				num = num2;
			}
		}
	}

	public static void EncodeToUtf16(ReadOnlySpan<byte> bytes, Span<char> chars, Casing casing = Casing.Upper)
	{
		_ = 0;
		if (Ssse3.IsSupported && bytes.Length >= 4)
		{
			EncodeToUtf16_Vector128(bytes, chars, casing);
			return;
		}
		for (int i = 0; i < bytes.Length; i++)
		{
			ToCharsBuffer(bytes[i], chars, i * 2, casing);
		}
	}

	public unsafe static string ToString(ReadOnlySpan<byte> bytes, Casing casing = Casing.Upper)
	{
		return string.Create(bytes.Length * 2, ((nint)(&bytes), casing), (Span<char> chars, (nint RosPtr, Casing casing) args) =>
		{
			EncodeToUtf16(Unsafe.Read<ReadOnlySpan<byte>>((void*)args.RosPtr), chars, args.casing);
		});
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static char ToCharUpper(int value)
	{
		value &= 0xF;
		value += 48;
		if (value > 57)
		{
			value += 7;
		}
		return (char)value;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static char ToCharLower(int value)
	{
		value &= 0xF;
		value += 48;
		if (value > 57)
		{
			value += 39;
		}
		return (char)value;
	}

	public static bool TryDecodeFromUtf16(ReadOnlySpan<char> chars, Span<byte> bytes, out int charsProcessed)
	{
		_ = BitConverter.IsLittleEndian;
		if ((Ssse3.IsSupported ? true : false) && chars.Length >= Vector128<ushort>.Count * 2)
		{
			return TryDecodeFromUtf16_Vector128(chars, bytes, out charsProcessed);
		}
		return TryDecodeFromUtf16_Scalar(chars, bytes, out charsProcessed);
	}

	public static bool TryDecodeFromUtf16_Vector128(ReadOnlySpan<char> chars, Span<byte> bytes, out int charsProcessed)
	{
		nuint num = 0u;
		nuint num2 = (nuint)(chars.Length - (nint)Vector128<ushort>.Count * (nint)2);
		ref ushort source = ref Unsafe.As<char, ushort>(ref MemoryMarshal.GetReference(chars));
		ref byte reference = ref MemoryMarshal.GetReference(bytes);
		while (true)
		{
			Vector128<ushort> vector = Vector128.LoadUnsafe(in source, num);
			Vector128<ushort> vector2 = Vector128.LoadUnsafe(in source, num + (nuint)Vector128<ushort>.Count);
			Vector128<byte> vector3 = Ascii.ExtractAsciiVector(vector, vector2);
			Vector128<byte> vector4 = Vector128.SubtractSaturate(vector3 + Vector128.Create((byte)198), Vector128.Create((byte)6));
			Vector128<byte> right = Vector128.AddSaturate((vector3 & Vector128.Create((byte)223)) - Vector128.Create((byte)65), Vector128.Create((byte)10));
			Vector128<byte> left = Vector128.Min(vector4 - Vector128.Create((byte)240), right);
			if (!Utf16Utility.AllCharsInVectorAreAscii(vector | vector2) || Vector128.AddSaturate(left, Vector128.Create((byte)112)).ExtractMostSignificantBits() != 0)
			{
				break;
			}
			Vector128<byte> vector5;
			if (Ssse3.IsSupported)
			{
				vector5 = Ssse3.MultiplyAddAdjacent(left, Vector128.Create((short)272).AsSByte()).AsByte();
			}
			else
			{
				Vector128<short> value = AdvSimd.Arm64.TransposeEven(left, Vector128<byte>.Zero).AsInt16();
				Vector128<short> right2 = AdvSimd.Arm64.TransposeOdd(left, Vector128<byte>.Zero).AsInt16();
				value = AdvSimd.ShiftLeftLogical(value, 4).AsInt16();
				vector5 = AdvSimd.AddSaturate(value, right2).AsByte();
			}
			vector5 = Vector128.Shuffle(vector5, Vector128.Create((byte)0, (byte)2, (byte)4, (byte)6, (byte)8, (byte)10, (byte)12, (byte)14, (byte)0, (byte)0, (byte)0, (byte)0, (byte)0, (byte)0, (byte)0, (byte)0));
			Unsafe.WriteUnaligned(ref Unsafe.Add(ref reference, num / 2), vector5.AsUInt64().ToScalar());
			num += (nuint)((nint)Vector128<ushort>.Count * (nint)2);
			if (num == (nuint)chars.Length)
			{
				charsProcessed = chars.Length;
				return true;
			}
			if (num > num2)
			{
				num = num2;
			}
		}
		bool result = TryDecodeFromUtf16_Scalar(chars.Slice((int)num), bytes.Slice((int)(num / 2)), out var charsProcessed2);
		charsProcessed = (int)num + charsProcessed2;
		return result;
	}

	private static bool TryDecodeFromUtf16_Scalar(ReadOnlySpan<char> chars, Span<byte> bytes, out int charsProcessed)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		while (num2 < bytes.Length)
		{
			num3 = FromChar(chars[num + 1]);
			num4 = FromChar(chars[num]);
			if ((num3 | num4) == 255)
			{
				break;
			}
			bytes[num2++] = (byte)((num4 << 4) | num3);
			num += 2;
		}
		if (num3 == 255)
		{
			num++;
		}
		charsProcessed = num;
		return (num3 | num4) != 255;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int FromChar(int c)
	{
		if (c < CharToHexLookup.Length)
		{
			return CharToHexLookup[c];
		}
		return 255;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsHexChar(int c)
	{
		_ = 8;
		ulong num = (uint)(c - 48);
		long num2 = -17875860044349952L << (int)num;
		ulong num3 = num - 64;
		return (long)((ulong)num2 & num3) < 0L;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsHexUpperChar(int c)
	{
		if ((uint)(c - 48) > 9u)
		{
			return (uint)(c - 65) <= 5u;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsHexLowerChar(int c)
	{
		if ((uint)(c - 48) > 9u)
		{
			return (uint)(c - 97) <= 5u;
		}
		return true;
	}
}
