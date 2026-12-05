using System;

namespace C;

public static class math
{
	public const long DBL_EXP_MASK = 9218868437227405312L;

	public const int DBL_MANT_BITS = 52;

	public const long DBL_EXP_CLR_MASK = -9218868437227405313L;

	public const long DBL_SGN_MASK = long.MinValue;

	public const long DBL_MANT_MASK = 4503599627370495L;

	public const int FLT_EXP_MASK = 2139095040;

	public const int FLT_MANT_BITS = 23;

	public const int FLT_MANT_MASK = 8388607;

	public const int FLT_EXP_CLR_MASK = -2139095041;

	public const int FLT_SGN_MASK = int.MinValue;

	public const long DBL_SGN_CLR_MASK = long.MaxValue;

	public const int FLT_SGN_CLR_MASK = int.MaxValue;

	public unsafe static int SingleToInt32Bits(float value)
	{
		return *(int*)(&value);
	}

	public unsafe static float Int32BitsToSingle(int value)
	{
		return *(float*)(&value);
	}

	private static int _leadingZeroesCount(int x)
	{
		int num = 32;
		int num2 = x >> 16;
		if (num2 != 0)
		{
			num -= 16;
			x = num2;
		}
		num2 = x >> 8;
		if (num2 != 0)
		{
			num -= 8;
			x = num2;
		}
		num2 = x >> 4;
		if (num2 != 0)
		{
			num -= 4;
			x = num2;
		}
		num2 = x >> 2;
		if (num2 != 0)
		{
			num -= 2;
			x = num2;
		}
		if (x >> 1 != 0)
		{
			return num - 2;
		}
		return num - x;
	}

	private static int _leadingZeroesCount(long x)
	{
		int num = 64;
		long num2 = x >> 32;
		if (num2 != 0L)
		{
			num -= 32;
			x = num2;
		}
		num2 = x >> 16;
		if (num2 != 0L)
		{
			num -= 16;
			x = num2;
		}
		num2 = x >> 8;
		if (num2 != 0L)
		{
			num -= 8;
			x = num2;
		}
		num2 = x >> 4;
		if (num2 != 0L)
		{
			num -= 4;
			x = num2;
		}
		num2 = x >> 2;
		if (num2 != 0L)
		{
			num -= 2;
			x = num2;
		}
		num2 = x >> 1;
		if (num2 != 0L)
		{
			return num - 2;
		}
		return num - (int)x;
	}

	public static int signbit(double number)
	{
		if (double.IsNaN(number))
		{
			return ((BitConverter.DoubleToInt64Bits(number) & long.MinValue) == 0) ? 1 : 0;
		}
		return ((BitConverter.DoubleToInt64Bits(number) & long.MinValue) != 0) ? 1 : 0;
	}

	public static int signbit(float number)
	{
		if (double.IsNaN(number))
		{
			return ((SingleToInt32Bits(number) & int.MinValue) == 0) ? 1 : 0;
		}
		return ((SingleToInt32Bits(number) & int.MinValue) != 0) ? 1 : 0;
	}

	public static double frexp(double number, ref int exponent)
	{
		long num = BitConverter.DoubleToInt64Bits(number);
		int num2 = (int)((num & 0x7FF0000000000000L) >> 52);
		exponent = 0;
		if (num2 == 2047 || number == 0.0)
		{
			number += number;
		}
		else
		{
			exponent = num2 - 1022;
			if (num2 == 0)
			{
				number *= BitConverter.Int64BitsToDouble(4850376798678024192L);
				num = BitConverter.DoubleToInt64Bits(number);
				num2 = (int)((num & 0x7FF0000000000000L) >> 52);
				exponent = num2 - 1022 - 54;
			}
			number = BitConverter.Int64BitsToDouble((num & -9218868437227405313L) | 0x3FE0000000000000L);
		}
		return number;
	}

	public static float frexp(float number, ref int exponent)
	{
		int num = SingleToInt32Bits(number);
		int num2 = (num & 0x7F800000) >> 23;
		exponent = 0;
		if (num2 == 255 || number == 0f)
		{
			number += number;
		}
		else
		{
			exponent = num2 - 126;
			if (num2 == 0)
			{
				number *= Int32BitsToSingle(1275068416);
				num = SingleToInt32Bits(number);
				num2 = (num & 0x7F800000) >> 23;
				exponent = num2 - 126 - 25;
			}
			number = Int32BitsToSingle((num & -2139095041) | 0x3F000000);
		}
		return number;
	}

	public static double ldexp(double number, int exponent)
	{
		return scalbn(number, exponent);
	}

	public static float ldexp(float number, int exponent)
	{
		return scalbn(number, exponent);
	}

	public static double scalbn(double number, int exponent)
	{
		return scalbln(number, exponent);
	}

	public static float scalbn(float number, int exponent)
	{
		return scalbln(number, exponent);
	}

	public static double scalbln(double number, long exponent)
	{
		long num = BitConverter.DoubleToInt64Bits(number);
		int num2 = (int)((num & 0x7FF0000000000000L) >> 52);
		switch (num2)
		{
		case 2047:
			return number;
		case 0:
			if ((num & 0xFFFFFFFFFFFFFL) == 0L)
			{
				return number;
			}
			number *= BitConverter.Int64BitsToDouble(4850376798678024192L);
			num = BitConverter.DoubleToInt64Bits(number);
			num2 = (int)((num & 0x7FF0000000000000L) >> 52) - 54;
			break;
		}
		if (exponent < -50000)
		{
			return copysign(0.0, number);
		}
		if (exponent > 50000 || num2 + exponent > 2046)
		{
			return copysign(double.PositiveInfinity, number);
		}
		num2 += (int)exponent;
		if (num2 > 0)
		{
			return BitConverter.Int64BitsToDouble((num & -9218868437227405313L) | ((long)num2 << 52));
		}
		if (num2 <= -54)
		{
			return copysign(0.0, number);
		}
		num2 += 54;
		number = BitConverter.Int64BitsToDouble((num & -9218868437227405313L) | ((long)num2 << 52));
		return number * BitConverter.Int64BitsToDouble(4363988038922010624L);
	}

	public static float scalbln(float number, long exponent)
	{
		int num = SingleToInt32Bits(number);
		int num2 = (num & 0x7F800000) >> 23;
		switch (num2)
		{
		case 255:
			return number;
		case 0:
			if ((num & 0x7FFFFF) == 0)
			{
				return number;
			}
			number *= Int32BitsToSingle(1275068416);
			num = SingleToInt32Bits(number);
			num2 = ((num & 0x7F800000) >> 23) - 25;
			break;
		}
		if (exponent < -50000)
		{
			return copysign(0f, number);
		}
		if (exponent > 50000 || num2 + exponent > 254)
		{
			return copysign(float.PositiveInfinity, number);
		}
		num2 += (int)exponent;
		if (num2 > 0)
		{
			return Int32BitsToSingle((num & -2139095041) | (num2 << 23));
		}
		if (num2 <= -25)
		{
			return copysign(0f, number);
		}
		num2 += 25;
		number = Int32BitsToSingle((num & -2139095041) | (num2 << 23));
		return number * Int32BitsToSingle(855638016);
	}

	public static double copysign(double number1, double number2)
	{
		long num = ((signbit(number2) == 1) ? long.MinValue : 0) ^ (double.IsNaN(number1) ? long.MinValue : 0);
		return BitConverter.Int64BitsToDouble((BitConverter.DoubleToInt64Bits(number1) & 0x7FFFFFFFFFFFFFFFL) | num);
	}

	public static float copysign(float number1, float number2)
	{
		int num = ((signbit(number2) == 1) ? int.MinValue : 0) ^ (double.IsNaN(number1) ? int.MinValue : 0);
		return Int32BitsToSingle((SingleToInt32Bits(number1) & 0x7FFFFFFF) | num);
	}
}
