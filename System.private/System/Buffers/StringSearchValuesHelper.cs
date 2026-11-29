using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Text;

namespace System.Buffers;

internal static class StringSearchValuesHelper
{
	public interface IValueLength
	{
		static abstract bool AtLeast4Chars { get; }

		static abstract bool AtLeast8CharsOrUnknown { get; }
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public readonly struct ValueLengthLessThan4 : IValueLength
	{
		public static bool AtLeast4Chars => false;

		public static bool AtLeast8CharsOrUnknown => false;
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public readonly struct ValueLength4To7 : IValueLength
	{
		public static bool AtLeast4Chars => true;

		public static bool AtLeast8CharsOrUnknown => false;
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public readonly struct ValueLength8OrLongerOrUnknown : IValueLength
	{
		public static bool AtLeast4Chars => true;

		public static bool AtLeast8CharsOrUnknown => true;
	}

	public interface ICaseSensitivity
	{
		static abstract char TransformInput(char input);

		static abstract Vector128<byte> TransformInput(Vector128<byte> input);

		static abstract Vector256<byte> TransformInput(Vector256<byte> input);

		static abstract Vector512<byte> TransformInput(Vector512<byte> input);

		static abstract bool Equals<TValueLength>(ref char matchStart, string candidate) where TValueLength : struct, IValueLength;
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public readonly struct CaseSensitive : ICaseSensitivity
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static char TransformInput(char input)
		{
			return input;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector128<byte> TransformInput(Vector128<byte> input)
		{
			return input;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector256<byte> TransformInput(Vector256<byte> input)
		{
			return input;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector512<byte> TransformInput(Vector512<byte> input)
		{
			return input;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Equals<TValueLength>(ref char matchStart, string candidate) where TValueLength : struct, IValueLength
		{
			ref byte reference = ref Unsafe.As<char, byte>(ref matchStart);
			ref byte reference2 = ref Unsafe.As<char, byte>(ref candidate.GetRawStringData());
			nuint num = (nuint)(uint)candidate.Length * (nuint)2u;
			if (TValueLength.AtLeast8CharsOrUnknown)
			{
				return SpanHelpers.SequenceEqual(ref reference, ref reference2, num);
			}
			if (TValueLength.AtLeast4Chars)
			{
				nuint elementOffset = num - 8;
				return ((Unsafe.ReadUnaligned<ulong>(in reference) - Unsafe.ReadUnaligned<ulong>(in reference2)) | (Unsafe.ReadUnaligned<ulong>(in Unsafe.Add(ref reference, elementOffset)) - Unsafe.ReadUnaligned<ulong>(in Unsafe.Add(ref reference2, elementOffset)))) == 0;
			}
			nuint elementOffset2 = num - 4;
			return Unsafe.ReadUnaligned<uint>(in Unsafe.Add(ref reference, elementOffset2)) == Unsafe.ReadUnaligned<uint>(in Unsafe.Add(ref reference2, elementOffset2));
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public readonly struct CaseInsensitiveAsciiLetters : ICaseSensitivity
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static char TransformInput(char input)
		{
			return (char)(input & -33);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector128<byte> TransformInput(Vector128<byte> input)
		{
			return input & Vector128.Create((byte)223);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector256<byte> TransformInput(Vector256<byte> input)
		{
			return input & Vector256.Create((byte)223);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector512<byte> TransformInput(Vector512<byte> input)
		{
			return input & Vector512.Create((byte)223);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Equals<TValueLength>(ref char matchStart, string candidate) where TValueLength : struct, IValueLength
		{
			if (TValueLength.AtLeast8CharsOrUnknown)
			{
				return Ascii.EqualsIgnoreCase(ref matchStart, ref candidate.GetRawStringData(), (uint)candidate.Length);
			}
			ref byte source = ref Unsafe.As<char, byte>(ref matchStart);
			ref byte source2 = ref Unsafe.As<char, byte>(ref candidate.GetRawStringData());
			nuint num = (nuint)(uint)candidate.Length * (nuint)2u;
			if (TValueLength.AtLeast4Chars)
			{
				nuint elementOffset = num - 8;
				return (((Unsafe.ReadUnaligned<ulong>(in source) & 0xFFDFFFDFFFDFFFDFuL) - Unsafe.ReadUnaligned<ulong>(in source2)) | ((Unsafe.ReadUnaligned<ulong>(in Unsafe.Add(ref source, elementOffset)) & 0xFFDFFFDFFFDFFFDFuL) - Unsafe.ReadUnaligned<ulong>(in Unsafe.Add(ref source2, elementOffset)))) == 0;
			}
			nuint elementOffset2 = num - 4;
			return (((Unsafe.ReadUnaligned<uint>(in source) & 0xFFDFFFDFu) - Unsafe.ReadUnaligned<uint>(in source2)) | ((Unsafe.ReadUnaligned<uint>(in Unsafe.Add(ref source, elementOffset2)) & 0xFFDFFFDFu) - Unsafe.ReadUnaligned<uint>(in Unsafe.Add(ref source2, elementOffset2)))) == 0;
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public readonly struct CaseInsensitiveAscii : ICaseSensitivity
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static char TransformInput(char input)
		{
			return TextInfo.ToUpperAsciiInvariant(input);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector128<byte> TransformInput(Vector128<byte> input)
		{
			Vector128<byte> vector = Vector128.Create((byte)225);
			Vector128<byte> vector2 = Vector128.Create((byte)154);
			Vector128<byte> vector3 = Vector128.Create((byte)32);
			Vector128<byte> vector4 = Vector128.LessThan((input - vector).AsSByte(), vector2.AsSByte()).AsByte();
			return input ^ (vector4 & vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector256<byte> TransformInput(Vector256<byte> input)
		{
			Vector256<byte> vector = Vector256.Create((byte)225);
			Vector256<byte> vector2 = Vector256.Create((byte)154);
			Vector256<byte> vector3 = Vector256.Create((byte)32);
			Vector256<byte> vector4 = Vector256.LessThan((input - vector).AsSByte(), vector2.AsSByte()).AsByte();
			return input ^ (vector4 & vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector512<byte> TransformInput(Vector512<byte> input)
		{
			Vector512<byte> vector = Vector512.Create((byte)225);
			Vector512<byte> vector2 = Vector512.Create((byte)154);
			Vector512<byte> vector3 = Vector512.Create((byte)32);
			Vector512<byte> vector4 = Vector512.LessThan((input - vector).AsSByte(), vector2.AsSByte()).AsByte();
			return input ^ (vector4 & vector3);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Equals<TValueLength>(ref char matchStart, string candidate) where TValueLength : struct, IValueLength
		{
			if (TValueLength.AtLeast8CharsOrUnknown)
			{
				return Ascii.EqualsIgnoreCase(ref matchStart, ref candidate.GetRawStringData(), (uint)candidate.Length);
			}
			return ScalarEquals<CaseInsensitiveAscii>(ref matchStart, candidate);
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public readonly struct CaseInsensitiveUnicode : ICaseSensitivity
	{
		public static char TransformInput(char input)
		{
			throw new UnreachableException();
		}

		public static Vector128<byte> TransformInput(Vector128<byte> input)
		{
			throw new UnreachableException();
		}

		public static Vector256<byte> TransformInput(Vector256<byte> input)
		{
			throw new UnreachableException();
		}

		public static Vector512<byte> TransformInput(Vector512<byte> input)
		{
			throw new UnreachableException();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool Equals<TValueLength>(ref char matchStart, string candidate) where TValueLength : struct, IValueLength
		{
			if (TValueLength.AtLeast8CharsOrUnknown)
			{
				return Ordinal.EqualsIgnoreCase(ref matchStart, ref candidate.GetRawStringData(), candidate.Length);
			}
			return Ordinal.EqualsIgnoreCase_Scalar(ref matchStart, ref candidate.GetRawStringData(), candidate.Length);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool StartsWith<TCaseSensitivity>(ref char matchStart, int lengthRemaining, string[] candidates) where TCaseSensitivity : struct, ICaseSensitivity
	{
		foreach (string candidate in candidates)
		{
			if (StartsWith<TCaseSensitivity>(ref matchStart, lengthRemaining, candidate))
			{
				return true;
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool StartsWith<TCaseSensitivity>(ref char matchStart, int lengthRemaining, string candidate) where TCaseSensitivity : struct, ICaseSensitivity
	{
		if (lengthRemaining < candidate.Length)
		{
			return false;
		}
		return TCaseSensitivity.Equals<ValueLength8OrLongerOrUnknown>(ref matchStart, candidate);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool ScalarEquals<TCaseSensitivity>(ref char matchStart, string candidate) where TCaseSensitivity : struct, ICaseSensitivity
	{
		for (int i = 0; i < candidate.Length; i++)
		{
			if (TCaseSensitivity.TransformInput(Unsafe.Add(ref matchStart, i)) != candidate[i])
			{
				return false;
			}
		}
		return true;
	}
}
