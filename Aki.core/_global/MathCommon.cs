using System;
using UnrealEngine;

public class MathCommon
{
	public const float ThreshPointOnPlane = 0.1f;

	public const float ThreshVectorNormalized = 0.01f;

	public const float ThreshPointAreSame = 2E-05f;

	public const float ThreshNormalsAreParallel = 0.999845f;

	public const float ThreshNormalsAreOrthogonal = 0.017455f;

	public const float SmallNumber = 1E-08f;

	public const float KindaSmallNumber = 0.0001f;

	public const float BigNumber = 3.4E+38f;

	public const float Delta = 1E-05f;

	public const int MaxInt16 = 32767;

	public const float Sqrt2 = 1.4142135f;

	public const int RightAngle = 90;

	public const int FlatAngle = 180;

	public const int RoundAngle = 360;

	public const int ProgressTotalValue = 100;

	public const float DegToRad = (float)Math.PI / 180f;

	public const float RadDividedBy2 = (float)Math.PI / 360f;

	public const float RadToDeg = 57.29578f;

	public const float MinNormalFloat = 1.1754944E-38f;

	public const double MinNormalDouble = 2.2250738585072014E-308;

	public const float MachineEpsilonFloat = 1.1920929E-07f;

	public const double MachineEpsilonDouble = 2.220446049250313E-16;

	private MathCommon()
	{
	}

	public static float Clamp(float x, float min, float max)
	{
		if (!(x < min))
		{
			if (!(x < max))
			{
				return max;
			}
			return x;
		}
		return min;
	}

	public static int Clamp(int x, int min, int max)
	{
		if (x >= min)
		{
			if (x >= max)
			{
				return max;
			}
			return x;
		}
		return min;
	}

	public static double Clamp(double x, double min, double max)
	{
		if (!(x < min))
		{
			if (!(x < max))
			{
				return max;
			}
			return x;
		}
		return min;
	}

	public static float UnwindDegrees(float a)
	{
		float num;
		for (num = a; num > 180f; num -= 360f)
		{
		}
		for (; num < -180f; num += 360f)
		{
		}
		return num;
	}

	public static double UnwindDegrees(double a)
	{
		double num;
		for (num = a; num > 180.0; num -= 360.0)
		{
		}
		for (; num < -180.0; num += 360.0)
		{
		}
		return num;
	}

	public static float FloatSelect(float compared, float valueGeZero, float valueLtZero)
	{
		if (!(compared >= 0f))
		{
			return valueLtZero;
		}
		return valueGeZero;
	}

	public static double DoubleSelect(double compared, double valueGeZero, double valueLtZero)
	{
		if (!(compared >= 0.0))
		{
			return valueLtZero;
		}
		return valueGeZero;
	}

	public static float DegreeToRadian(float degVal)
	{
		return (float)Math.PI / 180f * degVal;
	}

	public static double DegreeToRadian(double degVal)
	{
		return 0.01745329238474369 * degVal;
	}

	public static float RadianToDegree(float radVal)
	{
		return 57.29578f * radVal;
	}

	public static float Lerp(float from, float to, float alpha)
	{
		return from * (1f - alpha) + to * alpha;
	}

	public static double Lerp(double from, double to, float alpha)
	{
		return from * (double)(1f - alpha) + to * (double)alpha;
	}

	public static float LerpSin(float from, float to, float alpha)
	{
		float num = (float)Math.Sin((double)alpha * Math.PI / 2.0);
		return from * (1f - num) + to * num;
	}

	public static double LerpSin(double from, double to, float alpha)
	{
		double num = Math.Sin((double)alpha * Math.PI / 2.0);
		return from * (1.0 - num) + to * num;
	}

	public static void VectorNormalizeRotator(IRotator rotator)
	{
		float pitch = rotator.Pitch;
		float yaw = rotator.Yaw;
		float roll = rotator.Roll;
		pitch = WrapAngle(pitch);
		yaw = WrapAngle(yaw);
		roll = WrapAngle(roll);
		rotator.Pitch = pitch;
		rotator.Yaw = yaw;
		rotator.Roll = roll;
	}

	public static float WrapAngle(float angle)
	{
		return (angle % 360f + 360f + 180f) % 360f - 180f;
	}

	public static double WrapAngle(double angle)
	{
		return (angle % 360.0 + 360.0 + 180.0) % 360.0 - 180.0;
	}

	public static float Warp(float x, float lower, float upper)
	{
		if (upper < lower)
		{
			float num = upper;
			upper = lower;
			lower = num;
		}
		float num2 = upper - lower;
		if (num2 < 1E-08f)
		{
			return lower;
		}
		return (x % num2 + num2 - lower) % num2 + lower;
	}
}
