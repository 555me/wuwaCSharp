using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace UnrealEngine;

public static class FMath
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float GridSnap(float location, float grid)
	{
		if (grid != 0f)
		{
			return MathF.Floor((location + grid * 0.5f) / grid) * grid;
		}
		return location;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double GridSnap(double location, double grid)
	{
		if (grid != 0.0)
		{
			return Math.Floor((location + grid * 0.5) / grid) * grid;
		}
		return location;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static int RoundToInt(float F)
	{
		return (int)MathF.Floor(F + 0.5f);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float RoundToFloat(float F)
	{
		return MathF.Floor(F + 0.5f);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float FloatSelect(float comparand, float valueGeZero, float valueLtZero)
	{
		if (!(comparand >= 0f))
		{
			return valueLtZero;
		}
		return valueGeZero;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double FloatSelect(double comparand, double valueGeZero, double valueLtZero)
	{
		if (!(comparand >= 0.0))
		{
			return valueLtZero;
		}
		return valueGeZero;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float DegreesToRadians(float degVal)
	{
		return degVal * ((float)Math.PI / 180f);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double DegreesToRadians(double degVal)
	{
		return degVal * 0.017453293005625408;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static T Lerp<T>(T a, T b, float alpha) where T : IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, float, T>
	{
		return a + (b - a) * alpha;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static T Lerp<T>(T a, T b, double alpha) where T : IAdditionOperators<T, T, T>, ISubtractionOperators<T, T, T>, IMultiplyOperators<T, double, T>
	{
		return a + (b - a) * alpha;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static FLinearColor Lerp(FLinearColor a, FLinearColor b, float alpha)
	{
		return a + (b - a) * alpha;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static FVector Lerp(FVector a, FVector b, float alpha)
	{
		return a + (b - a) * alpha;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static FVectorDouble Lerp(FVectorDouble a, FVectorDouble b, float alpha)
	{
		return a + (b - a) * alpha;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static T Square<T>(T a) where T : IMultiplyOperators<T, T, T>
	{
		return a * a;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float Max3(float a, float b, float c)
	{
		return Math.Max(Math.Max(a, b), c);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static double Max3(double a, double b, double c)
	{
		return Math.Max(Math.Max(a, b), c);
	}

	public static float ComputeSquaredDistanceFromBoxToPoint(FVector mins, FVector maxs, FVector point)
	{
		float num = 0f;
		if (point.X < mins.X)
		{
			num += (point.X - mins.X) * (point.X - mins.X);
		}
		else if (point.X > maxs.X)
		{
			num += (point.X - maxs.X) * (point.X - maxs.X);
		}
		if (point.Y < mins.Y)
		{
			num += (point.Y - mins.Y) * (point.Y - mins.Y);
		}
		else if (point.Y > maxs.Y)
		{
			num += (point.Y - maxs.Y) * (point.Y - maxs.Y);
		}
		if (point.Z < mins.Z)
		{
			num += (point.Z - mins.Z) * (point.Z - mins.Z);
		}
		else if (point.Z > maxs.Z)
		{
			num += (point.Z - maxs.Z) * (point.Z - maxs.Z);
		}
		return num;
	}

	public static float UnwindDegrees(float a)
	{
		while (a > 180f)
		{
			a -= 360f;
		}
		while (a < -180f)
		{
			a += 360f;
		}
		return a;
	}

	public static float UnwindRadians(float a)
	{
		while (a > (float)Math.PI)
		{
			a -= (float)Math.PI * 2f;
		}
		while (a < -(float)Math.PI)
		{
			a += (float)Math.PI * 2f;
		}
		return a;
	}

	public static (float scalarSin, float scalarCos) SinCos(float value)
	{
		float num = 1f / (2f * (float)Math.PI) * value;
		num = ((!(value >= 0f)) ? ((float)(int)(num - 0.5f)) : ((float)(int)(num + 0.5f)));
		float num2 = value - (float)Math.PI * 2f * num;
		float num3;
		if (num2 > (float)Math.PI / 2f)
		{
			num2 = (float)Math.PI - num2;
			num3 = -1f;
		}
		else if (num2 < -(float)Math.PI / 2f)
		{
			num2 = -(float)Math.PI - num2;
			num3 = -1f;
		}
		else
		{
			num3 = 1f;
		}
		float num4 = num2 * num2;
		float item = (((((-2.3889859E-08f * num4 + 2.7525562E-06f) * num4 - 0.00019840874f) * num4 + 0.008333331f) * num4 - 1f / 6f) * num4 + 1f) * num2;
		float num5 = ((((-2.6051615E-07f * num4 + 2.4760495E-05f) * num4 - 0.0013888378f) * num4 + 0.041666638f) * num4 - 0.5f) * num4 + 1f;
		float item2 = num3 * num5;
		return (scalarSin: item, scalarCos: item2);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static bool IsNearlyZero(float value, float errorTolerance = 1E-08f)
	{
		return Math.Abs(value) <= errorTolerance;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static bool IsNearlyZero(double value, double errorTolerance = 9.99999993922529E-09)
	{
		return Math.Abs(value) <= errorTolerance;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static bool IsNearlyEqual(float a, float b, float errorTolerance = 1E-08f)
	{
		return Math.Abs(a - b) <= errorTolerance;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static bool IsNearlyEqual(double a, double b, double errorTolerance = 9.99999993922529E-09)
	{
		return Math.Abs(a - b) <= errorTolerance;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float Sin(float value)
	{
		return MathF.Sin(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float Sinh(float value)
	{
		return MathF.Sinh(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float Cos(float value)
	{
		return MathF.Cos(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float Cosh(float value)
	{
		return MathF.Cosh(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float Tan(float value)
	{
		return MathF.Tan(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float Tanh(float value)
	{
		return MathF.Tanh(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float Asin(float value)
	{
		return MathF.Asin(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float Asinh(float value)
	{
		return MathF.Asinh(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float Acos(float value)
	{
		return MathF.Acos(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float Acosh(float value)
	{
		return MathF.Acosh(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float Atan(float value)
	{
		return MathF.Atan(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float Atanh(float value)
	{
		return MathF.Atanh(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public static float Atan2(float y, float x)
	{
		return MathF.Atan2(y, x);
	}

	public static bool SphereAABBIntersection(in FSphere sphere, in FBox aabb)
	{
		float radiusSquared = Square(sphere.W);
		return SphereAABBIntersection(sphere.Center, radiusSquared, aabb);
	}

	public static FSphere ComputeBoundingSphereForCone(in FVector coneOrigin, in FVector coneDirection, float coneRadius, float cosConeAngle, float sinConeAngle)
	{
		if (cosConeAngle < 0.70710677f)
		{
			return new FSphere(coneOrigin + coneDirection * coneRadius * cosConeAngle, coneRadius * sinConeAngle);
		}
		float num = coneRadius / (2f * cosConeAngle);
		return new FSphere(coneOrigin + coneDirection * num, num);
	}

	public static bool PointBoxIntersection(in FVector point, in FBox box)
	{
		if (point.X >= box.Min.X && point.X <= box.Max.X && point.Y >= box.Min.Y && point.Y <= box.Max.Y && point.Z >= box.Min.Z && point.Z <= box.Max.Z)
		{
			return true;
		}
		return false;
	}

	public static bool LineBoxIntersection(in FBox box, in FVector start, in FVector end, in FVector startToEnd)
	{
		return LineBoxIntersection(in box, in start, in end, in startToEnd, startToEnd.Reciprocal());
	}

	public static bool LineBoxIntersection(in FBox box, in FVector start, in FVector end, in FVector startToEnd, in FVector oneOverStartToEnd)
	{
		bool flag = false;
		FVector fVector = default;
		if (start.X < box.Min.X)
		{
			flag = true;
			if (!(end.X >= box.Min.X))
			{
				return false;
			}
			fVector.X = (box.Min.X - start.X) * oneOverStartToEnd.X;
		}
		else if (start.X > box.Max.X)
		{
			flag = true;
			if (!(end.X <= box.Max.X))
			{
				return false;
			}
			fVector.X = (box.Max.X - start.X) * oneOverStartToEnd.X;
		}
		else
		{
			fVector.X = 0f;
		}
		if (start.Y < box.Min.Y)
		{
			flag = true;
			if (!(end.Y >= box.Min.Y))
			{
				return false;
			}
			fVector.Y = (box.Min.Y - start.Y) * oneOverStartToEnd.Y;
		}
		else if (start.Y > box.Max.Y)
		{
			flag = true;
			if (!(end.Y <= box.Max.Y))
			{
				return false;
			}
			fVector.Y = (box.Max.Y - start.Y) * oneOverStartToEnd.Y;
		}
		else
		{
			fVector.Y = 0f;
		}
		if (start.Z < box.Min.Z)
		{
			flag = true;
			if (!(end.Z >= box.Min.Z))
			{
				return false;
			}
			fVector.Z = (box.Min.Z - start.Z) * oneOverStartToEnd.Z;
		}
		else if (start.Z > box.Max.Z)
		{
			flag = true;
			if (!(end.Z <= box.Max.Z))
			{
				return false;
			}
			fVector.Z = (box.Max.Z - start.Z) * oneOverStartToEnd.Z;
		}
		else
		{
			fVector.Z = 0f;
		}
		if (flag)
		{
			float num = Max3(fVector.X, fVector.Y, fVector.Z);
			if (num >= 0f && num <= 1f)
			{
				FVector fVector2 = start + startToEnd * num;
				if (fVector2.X > box.Min.X - 0.1f && fVector2.X < box.Max.X + 0.1f && fVector2.Y > box.Min.Y - 0.1f && fVector2.Y < box.Max.Y + 0.1f && fVector2.Z > box.Min.Z - 0.1f && fVector2.Z < box.Max.Z + 0.1f)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public static bool SphereAABBIntersection(FVector sphereCenter, float radiusSquared, FBox aabb)
	{
		float num = 0f;
		if (sphereCenter.X < aabb.Min.X)
		{
			num += Square(sphereCenter.X - aabb.Min.X);
		}
		else if (sphereCenter.X > aabb.Max.X)
		{
			num += Square(sphereCenter.X - aabb.Max.X);
		}
		if (sphereCenter.Y < aabb.Min.Y)
		{
			num += Square(sphereCenter.Y - aabb.Min.Y);
		}
		else if (sphereCenter.Y > aabb.Max.Y)
		{
			num += Square(sphereCenter.Y - aabb.Max.Y);
		}
		if (sphereCenter.Z < aabb.Min.Z)
		{
			num += Square(sphereCenter.Z - aabb.Min.Z);
		}
		else if (sphereCenter.Z > aabb.Max.Z)
		{
			num += Square(sphereCenter.Z - aabb.Max.Z);
		}
		return num <= radiusSquared;
	}

	public static float GetRangePct(this in FVector2D range, float value)
	{
		float num = range.Y - range.X;
		if (IsNearlyZero(num))
		{
			return (value >= range.Y) ? 1 : 0;
		}
		return (value - range.X) / num;
	}

	public static float GetRangeValue(this in FVector2D range, float pct)
	{
		return Lerp(range.X, range.Y, pct);
	}

	public static double GetRangePct(this in FVector2DDouble range, double value)
	{
		double num = range.Y - range.X;
		if (IsNearlyZero(num))
		{
			return (value >= range.Y) ? 1 : 0;
		}
		return (value - range.X) / num;
	}

	public static double GetRangeValue(this in FVector2DDouble range, double pct)
	{
		return Lerp(range.X, range.Y, pct);
	}

	public static FVector LinePlaneIntersection(in FVector point1, in FVector point2, in FVector planeOrigin, in FVector planeNormal)
	{
		return point1 + (point2 - point1) * (((planeOrigin - point1) | planeNormal) / ((point2 - point1) | planeNormal));
	}

	public static bool LineSphereIntersection(in FVector start, in FVector dir, float length, in FVector origin, float radius)
	{
		FVector a = start - origin;
		float num = dir | (origin - start);
		float num2 = radius * radius - ((a | a) - num * num);
		if (num2 >= 0f)
		{
			float num3 = (num - MathF.Sqrt(num2)) / length;
			if (num3 >= 0f && num3 <= 1f)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public static FRotator Lerp(in FRotator a, in FRotator b, float alpha)
	{
		return a + (b - a).GetNormalized() * alpha;
	}

	public static FRotator LerpRange(in FRotator a, in FRotator b, float alpha)
	{
		return (a * (1f - alpha) + b * alpha).GetNormalized();
	}

	public static FQuat Lerp(in FQuat a, in FQuat b, float alpha)
	{
		return FQuat.Slerp(in a, in b, alpha);
	}

	public static FQuat BiLerp(in FQuat p00, in FQuat p10, in FQuat p01, in FQuat p11, float fracX, float fracY)
	{
		return Lerp(FQuat.Slerp_NotNormalized(in p00, in p10, fracX), FQuat.Slerp_NotNormalized(in p01, in p11, fracX), fracY);
	}

	public static FQuat CubicInterp(in FQuat p0, in FQuat t0, in FQuat p1, in FQuat t1, float a)
	{
		return FQuat.Squad(in p0, in t0, in p1, in t1, a);
	}

	public static FVector RayPlaneIntersection(in FVector rayOrigin, in FVector rayDirection, in FPlane plane)
	{
		FVector a = plane.View.V;
		float num = FVector.DotProduct(a * plane.W - rayOrigin, in a) / FVector.DotProduct(in rayDirection, in a);
		return rayOrigin + rayDirection * num;
	}

	public static FVector LinePlaneIntersection(in FVector point1, in FVector point2, in FPlane plane)
	{
		return point1 + (point2 - point1) * ((plane.W - (point1 | (FVector)plane)) / ((point2 - point1) | (FVector)plane));
	}

	public static bool IntersectPlanes3(out FVector i, in FPlane p1, in FPlane p2, in FPlane p3)
	{
		ref FPlaneView view = ref p1.View;
		ref FPlaneView view2 = ref p2.View;
		ref FPlaneView view3 = ref p3.View;
		float num = (view.V ^ view2.V) | view3.V;
		if (Square(num) < Square(0.001f))
		{
			i = FVector.ZeroVector;
			return false;
		}
		i = (p1.W * (view2.V ^ view3.V) + p2.W * (view3.V ^ view.V) + p3.W * (view.V ^ view2.V)) / num;
		return true;
	}

	public static bool IntersectPlanes2(out FVector i, out FVector d, in FPlane p1, in FPlane p2)
	{
		d = p1.View.V ^ p2.View.V;
		float num = d.SizeSquared();
		if (num < Square(0.001f))
		{
			d = (i = FVector.ZeroVector);
			return false;
		}
		i = (p1.W * ((FVector)p2 ^ d) + p2.W * (d ^ (FVector)p1)) / num;
		d.Normalize();
		return true;
	}
}
