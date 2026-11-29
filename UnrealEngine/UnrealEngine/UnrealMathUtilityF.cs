using System;
using System.Runtime.CompilerServices;

namespace UnrealEngine;

public static class UnrealMathUtilityF
{
	public const float FLOAT_NON_FRACTIONAL = 8388608f;

	public const float KINDA_SMALL_NUMBER = 0.0001f;

	public const float SMALL_NUMBER = 1E-08f;

	public const float THRESH_POINTS_ARE_SAME = 2E-05f;

	public const float THRESH_VECTOR_NORMALIZED = 0.01f;

	public const float THRESH_NORMALS_ARE_PARALLEL = 0.999845f;

	public const float THRESH_NORMALS_ARE_ORTHOGONAL = 0.017455f;

	public const float THRESH_POINT_ON_PLANE = 0.1f;

	public const float ZERO_ANIMWEIGHT_THRESH = 1E-08f;

	public const float BIG_NUMBER = 3.4E+38f;

	public const float INV_PI = 1f / (float)Math.PI;

	public const float PI = (float)Math.PI;

	public const float HALF_PI = (float)Math.PI / 2f;

	public const float DELTA = 1E-05f;

	public const float THRESH_QUAT_NORMALIZED = 0.01f;

	public const float UE_INV_SQRT_2 = 0.70710677f;

	public static readonly uint FloatPositiveInfinityBits = Unsafe.BitCast<float, uint>(float.PositiveInfinity);

	public static readonly ulong DoublePositiveInfinityBits = Unsafe.BitCast<double, ulong>(double.PositiveInfinity);
}
