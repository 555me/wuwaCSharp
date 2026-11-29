using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Aki.Config;
using UnrealEngine;

public class MathUtils : Singleton
{
	public const int PI_DEG = 180;

	public const int PI_DEG_DOUBLE = 360;

	public const long intBit = 32L;

	public const int INT_BIT = 32;

	private const int MAX_INVALID_NUMBER = 999999999;

	public const double MaxFloat = 3.402823466E+38;

	public const int Int32Max = int.MaxValue;

	public const int Int16Max = 32767;

	public const double SmallNumber = 1E-08;

	public const double KindaSmallNumber = 0.0001;

	public const double LargeNumber = 1E+50;

	public const float MillisecondToSecond = 0.001f;

	public const int SecondToMillisecond = 1000;

	public const int CircumradiusRatio = 4;

	public const float RadToDeg = 57.29578f;

	public const float DegToRad = (float)Math.PI / 180f;

	public readonly FTransform DefaultTransform = new FTransform();

	public readonly FTransformDouble DefaultTransformDouble = new FTransformDouble();

	public readonly Transform DefaultTransformProxy = Transform.Create();

	public readonly Random Random = new Random();

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Vector TempVector3 = Vector.Create();

	public Vector CommonTempVector = Vector.Create();

	public Vector CommonTempVector2 = Vector.Create();

	public Rotator CommonTempRotator = Rotator.Create();

	public Quat CommonTempQuat = Quat.Create();

	private double[][]? RotArray;

	private double[]? TmpArray;

	private readonly Quat TmpQuat = Quat.Create();

	private readonly Vector SegTempD1 = Vector.Create();

	private readonly Vector SegTempD2 = Vector.Create();

	private readonly Vector SegTempR = Vector.Create();

	private readonly Vector SegTempC1 = Vector.Create();

	private readonly Vector SegTempC2 = Vector.Create();

	public int MaxCheckTime = 1;

	private int NanCheckCount;

	private readonly Dictionary<Type, FieldInfo[]> NanInstanceFieldCache = new Dictionary<Type, FieldInfo[]>();

	private readonly List<Vector> TmpVectorCache = new List<Vector>();

	private readonly List<Rotator> TmpRotatorCache = new List<Rotator>();

	private static MathUtils? _instance;

	public static MathUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new MathUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool IsNearlyEqual(double a, double b, double? tolerance = null)
	{
		double num = tolerance ?? 1E-08;
		return Math.Abs(a - b) <= num;
	}

	public bool IsNearlyZero(double value, double? tolerance = null)
	{
		double num = tolerance ?? 1E-08;
		return Math.Abs(value) <= num;
	}

	public bool IsAngleNearEqual(double a, double b, double tolerance = 9.999999747378752E-05)
	{
		return Math.Abs(WrapAngle(a - b)) <= tolerance;
	}

	public double Clamp(double currentValue, double min, double max)
	{
		return MathCommon.Clamp(currentValue, min, max);
	}

	public float Clamp(float currentValue, float min, float max)
	{
		return MathCommon.Clamp(currentValue, min, max);
	}

	public int Clamp(int currentValue, int min, int max)
	{
		return MathCommon.Clamp(currentValue, min, max);
	}

	public float GetRangePct(float min, float max, float value)
	{
		float num = max - min;
		if (IsNearlyZero(num))
		{
			return (value >= max) ? 1 : 0;
		}
		return (value - min) / num;
	}

	public double GetRangePct(double min, double max, double value)
	{
		double num = max - min;
		if (IsNearlyZero(num))
		{
			return (value >= max) ? 1 : 0;
		}
		return (value - min) / num;
	}

	public double RangeClamp(double value, double inRangeA, double inRangeB, double outRangeA, double outRangeB)
	{
		double alpha = Clamp(GetRangePct(inRangeA, inRangeB, value), 0.0, 1.0);
		return Lerp(outRangeA, outRangeB, alpha);
	}

	public float RangeClamp(float value, float inRangeA, float inRangeB, float outRangeA, float outRangeB)
	{
		float alpha = Clamp(GetRangePct(inRangeA, inRangeB, value), 0f, 1f);
		return Lerp(outRangeA, outRangeB, alpha);
	}

	public double Lerp(double from, double to, double alpha)
	{
		return from * (1.0 - alpha) + to * alpha;
	}

	public float Lerp(float from, float to, float alpha)
	{
		return from * (1f - alpha) + to * alpha;
	}

	public double InverseLerp(double value, double min, double max)
	{
		double val = (value - min) / (max - min);
		return Math.Max(0.0, Math.Min(1.0, val));
	}

	public double LerpCubic(double p0, double t0, double p1, double t1, double alpha)
	{
		double num = alpha * alpha;
		double num2 = num * alpha;
		return (2.0 * num2 - 3.0 * num + 1.0) * p0 + (num2 - 2.0 * num + alpha) * t0 + (num2 - num) * t1 + (-2.0 * num2 + 3.0 * num) * p1;
	}

	public double LerpSin(double from, double to, double alpha)
	{
		double num = Math.Sin(alpha * Math.PI / 2.0);
		return from * (1.0 - num) + to * num;
	}

	public void LerpVectorOld(FVector from, FVector to, float alpha, ref FVector refVector)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		float alpha2 = Clamp(alpha, 0f, 1f);
		refVector.X = Lerp(from.X, to.X, alpha2);
		refVector.Y = Lerp(from.Y, to.Y, alpha2);
		refVector.Z = Lerp(from.Z, to.Z, alpha2);
	}

	public void LerpVector(FVectorDouble from, FVectorDouble to, float alpha, ref FVectorDouble refVector)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		float num = Clamp(alpha, 0f, 1f);
		refVector.X = Lerp(from.X, to.X, num);
		refVector.Y = Lerp(from.Y, to.Y, num);
		refVector.Z = Lerp(from.Z, to.Z, num);
	}

	public void LerpDirect2dByMaxAngle(Vector from, Vector to, double zAngleScale, double maxAngle, bool invertYaw, Vector @out)
	{
		double angleByVector2D = GetAngleByVector2D((IVector)(object)from);
		double angleByVector2D2 = GetAngleByVector2D((IVector)(object)to);
		double num = Math.Asin(from.Z) * 57.295780181884766;
		double num2 = Math.Asin(to.Z) * 57.295780181884766 * zAngleScale;
		double num3;
		for (num3 = angleByVector2D2 - angleByVector2D; num3 > 180.0; num3 -= 360.0)
		{
		}
		for (; 0.0 - num3 > 180.0; num3 += 360.0)
		{
		}
		if (invertYaw)
		{
			num3 = ((num3 > 0.0) ? (num3 - 360.0) : (num3 + 360.0));
		}
		double num4 = num2 - num;
		double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
		if (num5 > maxAngle)
		{
			num3 *= maxAngle / num5;
			num4 *= maxAngle / num5;
		}
		double num6 = angleByVector2D + num3;
		double num7 = (num + num4) * 0.01745329238474369;
		@out.Z = Math.Sin(num7);
		double num8 = Math.Cos(num7);
		@out.X = Math.Cos(num6 * 0.01745329238474369) * num8;
		@out.Y = Math.Sin(num6 * 0.01745329238474369) * num8;
	}

	public double InterpTo(double from, double to, double deltaTime, double interpSpeed)
	{
		double num = to - from;
		if (Math.Abs(num) < 9.999999747378752E-05)
		{
			return to;
		}
		return from + num * Clamp(deltaTime * interpSpeed, 0.0, 1.0);
	}

	public double InterpConstantTo(double from, double to, double deltaTime, double interpSpeed)
	{
		double num = to - from;
		if (Math.Abs(num) < 9.999999747378752E-05)
		{
			return to;
		}
		double num2 = deltaTime * interpSpeed;
		return from + Clamp(num, 0.0 - num2, num2);
	}

	public float InterpConstantTo(float from, float to, float deltaTime, float interpSpeed)
	{
		float num = to - from;
		if (Math.Abs(num) < 0.0001f)
		{
			return to;
		}
		float num2 = deltaTime * interpSpeed;
		return from + Clamp(num, 0f - num2, num2);
	}

	public void VectorInterpTo(Vector from, Vector to, double deltaTime, double interpSpeed, Vector outResult)
	{
		to.Subtraction(from, TempVector);
		TempVector.MultiplyEqual(Clamp(deltaTime * interpSpeed, 0.0, 1.0));
		TempVector.Addition(from, outResult);
	}

	public void RotatorInterpTo(Rotator from, Rotator to, double deltaTime, double interpSpeed, Rotator res)
	{
		if (interpSpeed <= 0.0)
		{
			res.DeepCopy(to);
			return;
		}
		double num = interpSpeed * deltaTime;
		res.Pitch = to.Pitch - from.Pitch;
		res.Yaw = to.Yaw - from.Yaw;
		res.Roll = to.Roll - from.Roll;
		MathCommon.VectorNormalizeRotator((IRotator)(object)res);
		res.Pitch = (float)((num >= 1.0) ? ((double)res.Pitch) : ((double)res.Pitch * num));
		res.Yaw = (float)((num >= 1.0) ? ((double)res.Yaw) : ((double)res.Yaw * num));
		res.Roll = (float)((num >= 1.0) ? ((double)res.Roll) : ((double)res.Roll * num));
		res.Pitch += from.Pitch;
		res.Yaw += from.Yaw;
		res.Roll += from.Roll;
		MathCommon.VectorNormalizeRotator((IRotator)(object)res);
	}

	public float RotatorAxisInterpTo(float from, float to, float deltaTime, float interpSpeed)
	{
		if (interpSpeed <= 0f)
		{
			return to;
		}
		float num = interpSpeed * deltaTime;
		float num2 = MathCommon.WrapAngle(to - from);
		num2 = ((num >= 1f) ? num2 : (num2 * num));
		num2 += from;
		return MathCommon.WrapAngle(num2);
	}

	public double RotatorAxisInterpTo(double from, double to, double deltaTime, double interpSpeed)
	{
		if (interpSpeed <= 0.0)
		{
			return to;
		}
		double num = interpSpeed * deltaTime;
		double num2 = MathCommon.WrapAngle(to - from);
		num2 = ((num >= 1.0) ? num2 : (num2 * num));
		num2 += from;
		return MathCommon.WrapAngle(num2);
	}

	[Obsolete("请改用 RotatorInterpConstantTo(FRotator, FRotator, float, float, out FRotator)")]
	public void RotatorInterpConstantTo(Rotator from, Rotator to, float deltaTime, float interpSpeed, Rotator res)
	{
		if (deltaTime <= 0f || interpSpeed <= 0f)
		{
			res.DeepCopy(from);
			return;
		}
		float num = interpSpeed * deltaTime;
		res.Pitch = to.Pitch - from.Pitch;
		res.Yaw = to.Yaw - from.Yaw;
		res.Roll = to.Roll - from.Roll;
		MathCommon.VectorNormalizeRotator((IRotator)(object)res);
		res.Pitch = Clamp(res.Pitch, 0f - num, num);
		res.Yaw = Clamp(res.Yaw, 0f - num, num);
		res.Roll = Clamp(res.Roll, 0f - num, num);
		res.Pitch += from.Pitch;
		res.Yaw += from.Yaw;
		res.Roll += from.Roll;
		MathCommon.VectorNormalizeRotator((IRotator)(object)res);
	}

	public void RotatorInterpConstantToAvoid(Rotator from, Rotator to, float avoidYaw, float deltaTime, float interpSpeed, Rotator res)
	{
		if (deltaTime <= 0f || interpSpeed <= 0f)
		{
			res.DeepCopy(from);
			return;
		}
		float num = interpSpeed * deltaTime;
		res.Pitch = to.Pitch - from.Pitch;
		res.Yaw = to.Yaw - from.Yaw;
		res.Roll = to.Roll - from.Roll;
		MathCommon.VectorNormalizeRotator((IRotator)(object)res);
		res.Pitch = Clamp(res.Pitch, 0f - num, num);
		res.Yaw = Clamp(res.Yaw, 0f - num, num);
		res.Roll = Clamp(res.Roll, 0f - num, num);
		res.Pitch += from.Pitch;
		res.Yaw += from.Yaw;
		res.Roll += from.Roll;
		MathCommon.VectorNormalizeRotator((IRotator)(object)res);
	}

	public float GetRandomFloatNumber(float min, float max)
	{
		return (float)((double)min + (double)(max - min) * Random.NextDouble());
	}

	public double GetRandomDoubleNumber(double min, double max)
	{
		return min + (max - min) * Random.NextDouble();
	}

	public FVector GetRandomVector(float min, float max)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		FVector result = new FVector();
		result.X = GetRandomFloatNumber(min, max);
		result.Y = GetRandomFloatNumber(min, max);
		result.Z = GetRandomFloatNumber(min, max);
		return result;
	}

	public FVectorDouble GetRandomVector(double min, double max)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble result = new FVectorDouble();
		result.X = GetRandomDoubleNumber(min, max);
		result.Y = GetRandomDoubleNumber(min, max);
		result.Z = GetRandomDoubleNumber(min, max);
		return result;
	}

	public FVector2D GetRandomVector2d(float min, float max)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		FVector2D result = new FVector2D();
		result.X = GetRandomFloatNumber(min, max);
		result.Y = GetRandomFloatNumber(min, max);
		return result;
	}

	public double GetAngleByVector2D(IVector vector)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		if (vector is FVector inV)
		{
			TempVector.FromUeVector(in inV);
			num = TempVector.HeadingAngle();
		}
		else if (vector is FVectorDouble val)
		{
			num = val.HeadingAngle();
		}
		else if (vector is Vector vector2)
		{
			num = vector2.HeadingAngle();
		}
		return num * 57.295780181884766;
	}

	public FVector GetUeVector2dByAngle(double angle)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		double num = angle * 0.01745329238474369;
		return new FVector((float)Math.Cos(num), (float)Math.Sin(num), 0f);
	}

	public void GetVector2dByAngle(double angle, Vector refVector)
	{
		double num = angle * 0.01745329238474369;
		refVector.X = Math.Cos(num);
		refVector.Y = Math.Sin(num);
	}

	public bool InRange(double value, FloatRange range)
	{
		if (value >= (double)range.Min)
		{
			return value <= (double)range.Max;
		}
		return false;
	}

	public bool InRangeArray(double value, double[] range)
	{
		if (value >= range[0])
		{
			return value <= range[1];
		}
		return false;
	}

	public bool InRangeAngle(double value, FloatRange range)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		double num;
		for (num = value; num + 360.0 <= (double)range.Max; num += 360.0)
		{
		}
		while (num - 360.0 >= (double)range.Min)
		{
			num -= 360.0;
		}
		return InRange(num, range);
	}

	public bool InRangeAngleArray(double value, double[] range)
	{
		double num;
		for (num = value; num + 360.0 <= range[1]; num += 360.0)
		{
		}
		while (num - 360.0 >= range[0])
		{
			num -= 360.0;
		}
		return InRangeArray(num, range);
	}

	public bool InUeRange(double value, FFloatRange range)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if ((range.LowerBound.Type == TEnumAsByte<ERangeBoundTypes>.op_Implicit((ERangeBoundTypes)0)) ? (value > (double)range.LowerBound.Value) : (value >= (double)range.LowerBound.Value))
		{
			if (!(range.UpperBound.Type == TEnumAsByte<ERangeBoundTypes>.op_Implicit((ERangeBoundTypes)0)))
			{
				return value <= (double)range.UpperBound.Value;
			}
			return value < (double)range.UpperBound.Value;
		}
		return false;
	}

	public bool InFastUeRange(double value, FastUeFloatRange range)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (((int)range.LowerBoundType == 0) ? (value > range.LowerBoundValue) : (value >= range.LowerBoundValue))
		{
			if ((int)range.UpperBoundType != 0)
			{
				return value <= range.UpperBoundValue;
			}
			return value < range.UpperBoundValue;
		}
		return false;
	}

	public bool InUeRangeAngle(double value, FFloatRange range)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		double num;
		for (num = value; num + 360.0 <= (double)range.UpperBound.Value; num += 360.0)
		{
		}
		while (num - 360.0 >= (double)range.LowerBound.Value)
		{
			num -= 360.0;
		}
		return InUeRange(num, range);
	}

	public bool InFastUeRangeAngle(double value, FastUeFloatRange range)
	{
		double num;
		for (num = value; num + 360.0 <= range.UpperBoundValue; num += 360.0)
		{
		}
		while (num - 360.0 >= range.LowerBoundValue)
		{
			num -= 360.0;
		}
		return InFastUeRange(num, range);
	}

	[Obsolete("请改用 LocationInRangeArray(FVectorDouble, FRotator, FVectorDouble, ...)")]
	public bool LocationInRangeArray(Vector transformLocation, Rotator transformRotator, Vector location, double radius, double[] distanceRange, double[] angleRange, double[] heightRange)
	{
		InverseTransformPositionNoScale(transformLocation, transformRotator, location, TempVector);
		double z = TempVector.Z;
		if (!InRangeArray(z, heightRange))
		{
			return false;
		}
		double value = TempVector.Size2D() - radius;
		if (!InRangeArray(value, distanceRange))
		{
			return false;
		}
		double angleByVector2D = GetAngleByVector2D((IVector)(object)TempVector);
		return InRangeAngleArray(angleByVector2D, angleRange);
	}

	public bool LocationInUeRange(Vector transformLocation, Rotator transformRotator, Vector location, double radius, FFloatRange distanceRange, FFloatRange angleRange, FFloatRange heightRange)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		InverseTransformPositionNoScale(transformLocation, transformRotator, location, TempVector);
		double z = TempVector.Z;
		if (!InUeRange(z, heightRange))
		{
			return false;
		}
		double value = TempVector.Size2D() - radius;
		if (!InUeRange(value, distanceRange))
		{
			return false;
		}
		double angleByVector2D = GetAngleByVector2D((IVector)(object)TempVector);
		return InUeRangeAngle(angleByVector2D, angleRange);
	}

	[Obsolete("请改用 LocationInFastUeRange(FVectorDouble, FRotator, FVectorDouble, ...)")]
	public bool LocationInFastUeRange(Vector transformLocation, Rotator transformRotator, Vector location, double radius, FastUeFloatRange distanceRange, FastUeFloatRange angleRange, FastUeFloatRange heightRange)
	{
		InverseTransformPositionNoScale(transformLocation, transformRotator, location, TempVector);
		double z = TempVector.Z;
		if (!InFastUeRange(z, heightRange))
		{
			return false;
		}
		double value = Math.Max(1E-08, TempVector.Size2D() - radius);
		if (!InFastUeRange(value, distanceRange))
		{
			return false;
		}
		double angleByVector2D = GetAngleByVector2D((IVector)(object)TempVector);
		return InFastUeRangeAngle(angleByVector2D, angleRange);
	}

	public float GetFloatPointFloor(float value, int digits = 0)
	{
		float num = (float)Math.Pow(10.0, digits);
		return (float)Math.Floor(value * num) / num;
	}

	public double GetFloatPointFloor(double value, int digits = 0)
	{
		double num = Math.Pow(10.0, digits);
		return Math.Floor(value * num) / num;
	}

	public double GetFloatPointCeil(double value, int digits = 0)
	{
		double num = Math.Pow(10.0, digits);
		return Math.Ceiling(value * num) / num;
	}

	public double GetRoundToNDecimalPlaces(double value, int n)
	{
		double num = Math.Pow(10.0, n);
		return Math.Round(value * num) / num;
	}

	public Vector RoundVector(Vector inVector, int digits)
	{
		return Vector.Create(GetRoundToNDecimalPlaces(inVector.X, digits), GetRoundToNDecimalPlaces(inVector.Y, digits), GetRoundToNDecimalPlaces(inVector.Z, digits));
	}

	public string GetFloatPointFloorString(double value, int digits = 0)
	{
		return GetFloatPointFloor(value, digits).ToString($"F{digits}");
	}

	public double SafeDivide(double a, double b)
	{
		if (b == 0.0)
		{
			return 0.0;
		}
		return a / b;
	}

	[Obsolete("直接强转即可")]
	public long LongToBigInt(int value)
	{
		return value;
	}

	[Obsolete("直接使用即可")]
	public long LongToBigInt(long value)
	{
		return value;
	}

	[Obsolete("直接使用即可")]
	public long LongToNumber(long value)
	{
		return value;
	}

	[Obsolete("直接使用即可")]
	public long NumberToLong(long value)
	{
		return value;
	}

	[Obsolete("直接使用即可")]
	public long BigIntToLong(long value)
	{
		return value;
	}

	public Number? StringToNumber(string s)
	{
		if (string.IsNullOrWhiteSpace(s))
		{
			return null;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		if (int.TryParse(s, NumberStyles.Integer, invariantCulture, out var result))
		{
			return Number.FromInt(result);
		}
		if (double.TryParse(s, NumberStyles.Float, invariantCulture, out var result2))
		{
			return Number.FromDouble(result2);
		}
		return null;
	}

	public double GetRandomRange(double min, double max)
	{
		double num = max - min;
		double num2 = Random.NextDouble();
		return min + num2 * num;
	}

	public T? GetRandomItem<T>(IReadOnlyList<T> array)
	{
		if (array.Count == 0)
		{
			return default;
		}
		int index = (int)Math.Floor(Random.NextDouble() * (double)array.Count);
		return array[index];
	}

	public double BlendEaseIn(double from, double to, float alpha, double exp)
	{
		double num = Lerp(0.0, 1.0, Math.Pow(alpha, exp));
		return from + (to - from) * num;
	}

	public double StandardizingPitch(double pitch)
	{
		if (pitch > 180.0)
		{
			return pitch - 360.0;
		}
		if (pitch < -180.0)
		{
			return pitch + 360.0;
		}
		return pitch;
	}

	public float WrapAngle(float angle)
	{
		return MathCommon.WrapAngle(angle);
	}

	public double WrapAngle(double angle)
	{
		return MathCommon.WrapAngle(angle);
	}

	[Obsolete("请改用 GetAngleByVectorDot(FVectorDouble, FVectorDouble)")]
	public double GetAngleByVectorDot(IVector inA, IVector inB)
	{
		double num = Math.Sqrt(((IVector2D)inA).X * ((IVector2D)inA).X + ((IVector2D)inA).Y * ((IVector2D)inA).Y + inA.Z * inA.Z);
		double num2 = Math.Sqrt(((IVector2D)inB).X * ((IVector2D)inB).X + ((IVector2D)inB).Y * ((IVector2D)inB).Y + inB.Z * inB.Z);
		return Math.Acos(MathCommon.Clamp(DotProduct(inA, inB) / (num * num2), -1.0, 1.0)) * 57.295780181884766;
	}

	public double SignedAngleDeg(IVector inA, IVector inB, bool yDown = false)
	{
		double y = ((IVector2D)inA).X * ((IVector2D)inB).Y - ((IVector2D)inA).Y * ((IVector2D)inB).X;
		double x = ((IVector2D)inA).X * ((IVector2D)inB).X + ((IVector2D)inA).Y * ((IVector2D)inB).Y;
		double num = Math.Atan2(y, x) * 57.295780181884766;
		if (yDown)
		{
			num = 0.0 - num;
		}
		return num;
	}

	public double SignedAngleOnPlaneDeg(IVector inA, IVector inB, IVector inN)
	{
		double num = Math.Sqrt(((IVector2D)inN).X * ((IVector2D)inN).X + ((IVector2D)inN).Y * ((IVector2D)inN).Y + inN.Z * inN.Z);
		if (num < 9.999999747378752E-05)
		{
			return 0.0;
		}
		double num2 = ((IVector2D)inN).X / num;
		double num3 = ((IVector2D)inN).Y / num;
		double num4 = inN.Z / num;
		double num5 = ((IVector2D)inA).X * num2 + ((IVector2D)inA).Y * num3 + inA.Z * num4;
		double num6 = ((IVector2D)inB).X * num2 + ((IVector2D)inB).Y * num3 + inB.Z * num4;
		double num7 = ((IVector2D)inA).X - num5 * num2;
		double num8 = ((IVector2D)inA).Y - num5 * num3;
		double num9 = inA.Z - num5 * num4;
		double num10 = ((IVector2D)inB).X - num6 * num2;
		double num11 = ((IVector2D)inB).Y - num6 * num3;
		double num12 = inB.Z - num6 * num4;
		double x = num7 * num10 + num8 * num11 + num9 * num12;
		double num13 = num8 * num12 - num9 * num11;
		double num14 = num9 * num10 - num7 * num12;
		double num15 = num7 * num11 - num8 * num10;
		return Math.Atan2(num2 * num13 + num3 * num14 + num4 * num15, x) * 57.295780181884766;
	}

	public double DotProduct(IVector inA, IVector inB)
	{
		return ((IVector2D)inA).X * ((IVector2D)inB).X + ((IVector2D)inA).Y * ((IVector2D)inB).Y + inA.Z * inB.Z;
	}

	public void ComposeRotator(Rotator a, Rotator b, object @out)
	{
		Quat inQ = a.Quaternion();
		Quat quat = b.Quaternion();
		if (@out is Quat outQ)
		{
			quat.Multiply(inQ, outQ);
		}
		else if (@out is Rotator outR)
		{
			quat.Multiply(inQ, TmpQuat);
			TmpQuat.Rotator(outR);
		}
	}

	[Obsolete("请改用 VectorToRotator(FVectorDouble)")]
	public IRotator VectorToRotator(IVector inA, IRotator @out)
	{
		@out.Yaw = (float)(Math.Atan2(((IVector2D)inA).Y, ((IVector2D)inA).X) * 57.295780181884766);
		@out.Pitch = (float)(Math.Atan2(inA.Z, Math.Sqrt(((IVector2D)inA).X * ((IVector2D)inA).X + ((IVector2D)inA).Y * ((IVector2D)inA).Y)) * 57.295780181884766);
		@out.Roll = 0f;
		return @out;
	}

	public IVector RotatorToVector(IRotator inA, IVector @out)
	{
		double degVal = MathCommon.WrapAngle(inA.Pitch);
		double degVal2 = MathCommon.WrapAngle(inA.Yaw);
		double num = MathCommon.DegreeToRadian(degVal);
		double num2 = MathCommon.DegreeToRadian(degVal2);
		double num3 = Math.Cos(num);
		double z = Math.Sin(num);
		double num4 = Math.Cos(num2);
		double num5 = Math.Sin(num2);
		((IVector2D)@out).X = num3 * num4;
		((IVector2D)@out).Y = num3 * num5;
		@out.Z = z;
		return @out;
	}

	public double Bisection(TCheck<double> check, double left, double right, double limit)
	{
		double num = left;
		double num2 = right;
		while (num2 - num > limit)
		{
			double num3 = (num + num2) / 2.0;
			if (check(num3))
			{
				num2 = num3;
			}
			else
			{
				num = num3 + limit;
			}
		}
		return num;
	}

	public double Square(double v)
	{
		return v * v;
	}

	public void TransformPosition(Vector translation, Rotator rotation, Vector scale3D, Vector v, Vector @out)
	{
		scale3D.Multiply(v, @out);
		rotation.Quaternion().RotateVector(@out, @out);
		translation.Addition(@out, @out);
	}

	public void TransformPosition(FVectorDouble translation, FRotator rotation, FVectorDouble scale3D, FVectorDouble v, out FVectorDouble @out)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		FQuat val = rotation.Quaternion();
		FVectorDouble val2 = (ref scale3D) * (ref v);
		FVector val3 = FVectorDouble.op_Implicit(ref val2);
		FVector val4 = val.RotateVector(ref val3);
		FVectorDouble val5 = new FVectorDouble(ref val4);
		@out = (ref val5) + (ref translation);
	}

	public void LookRotationUpFirst(FVectorDouble forward, FVectorDouble up, out FQuat @out)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		FVector val = FVectorDouble.op_Implicit(ref forward);
		FVector val2 = FVectorDouble.op_Implicit(ref up);
		@out = UKuroAnimMathLibrary.LookQuat_UpFirst(ref val, ref val2);
	}

	public void LookRotationForwardFirst(FVectorDouble forward, FVectorDouble up, out FQuat @out)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		FVector val = FVectorDouble.op_Implicit(ref forward);
		FVector val2 = FVectorDouble.op_Implicit(ref up);
		@out = UKuroAnimMathLibrary.LookQuat_ForwardFirst(ref val, ref val2);
	}

	public void TransformPositionNoScale(Vector translation, Rotator rotation, Vector v, Vector @out)
	{
		rotation.Quaternion().RotateVector(v, @out);
		translation.Addition(@out, @out);
	}

	public void InverseTransformPosition(Vector translation, Rotator rotation, Vector scale3D, Vector v, Vector @out)
	{
		v.Subtraction(translation, @out);
		rotation.Quaternion(TmpQuat);
		TmpQuat.Inverse(TmpQuat);
		TmpQuat.RotateVector(@out, @out);
		scale3D.Multiply(@out, @out);
	}

	public void InverseTransformPosition(FVectorDouble translation, FRotator rotation, FVectorDouble scale3D, FVectorDouble v, out FVectorDouble @out)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		FQuat val = rotation.Quaternion();
		val = val.Inverse();
		FVectorDouble val2 = (ref v) - (ref translation);
		FVector val3 = FVectorDouble.op_Implicit(ref val2);
		FVector val4 = val.RotateVector(ref val3);
		FVectorDouble val5 = new FVectorDouble(ref val4);
		@out = (ref scale3D) * (ref val5);
	}

	[Obsolete("请改用 InverseTransformPositionNoScale(FVectorDouble, FRotator, FVectorDouble, out FVectorDouble)")]
	public void InverseTransformPositionNoScale(Vector translation, Rotator rotation, Vector v, Vector @out)
	{
		v.Subtraction(translation, @out);
		rotation.Quaternion(TmpQuat);
		TmpQuat.Inverse(TmpQuat);
		TmpQuat.RotateVector(@out, @out);
	}

	private double[][] GetRotArray()
	{
		if (RotArray == null)
		{
			int num = 3;
			RotArray = new double[num][];
			RotArray[0] = new double[num];
			RotArray[1] = new double[num];
			RotArray[2] = new double[num];
		}
		return RotArray;
	}

	private double[] GetTmpArray()
	{
		if (TmpArray == null)
		{
			int num = 3;
			TmpArray = new double[num];
		}
		return TmpArray;
	}

	public void LookRotation(Vector forward, Vector right, Vector up, Quat @out)
	{
		double num = forward.X + right.Y + up.Z;
		if (num > 0.0)
		{
			num++;
			double num2 = 0.5 / Math.Sqrt(num);
			double inW = num2 * num;
			double inX = (right.Z - up.Y) * num2;
			double inY = (up.X - forward.Z) * num2;
			double inZ = (forward.Y - right.X) * num2;
			@out.Set(inX, inY, inZ, inW);
			@out.Normalize();
			return;
		}
		double[][] rotArray = GetRotArray();
		rotArray[0][0] = forward.X;
		rotArray[0][1] = right.X;
		rotArray[0][2] = up.X;
		rotArray[1][0] = forward.Y;
		rotArray[1][1] = right.Y;
		rotArray[1][2] = up.Y;
		rotArray[2][0] = forward.Z;
		rotArray[2][1] = right.Z;
		rotArray[2][2] = up.Z;
		double[] tmpArray = GetTmpArray();
		int num3 = 0;
		if (right.Y > forward.Y)
		{
			num3 = 1;
		}
		if (up.Z > rotArray[num3][num3])
		{
			num3 = 2;
		}
		int num4 = 3;
		int num5 = (num3 + 1) % num4;
		int num6 = (num5 + 1) % num4;
		num = rotArray[num3][num3] - rotArray[num5][num5] - rotArray[num6][num6] + 1.0;
		double num7 = 0.5 / Math.Sqrt(num);
		tmpArray[num3] = num7 * num;
		double inW2 = (rotArray[num6][num5] - rotArray[num5][num6]) * num7;
		tmpArray[num5] = (rotArray[num5][num3] + rotArray[num3][num5]) * num7;
		tmpArray[num6] = (rotArray[num6][num3] + rotArray[num3][num6]) * num7;
		@out.Set(tmpArray[0], tmpArray[1], tmpArray[2], inW2);
		@out.Normalize();
	}

	public void LookRotationUpFirst(Vector forward, Vector up, object? @out)
	{
		Vector tempVector = TempVector;
		tempVector.FromUeVector(up);
		tempVector.Normalize();
		Vector tempVector2 = TempVector2;
		tempVector.CrossProduct(forward, tempVector2);
		tempVector2.Normalize();
		Vector tempVector3 = TempVector3;
		tempVector2.CrossProduct(tempVector, tempVector3);
		if (@out is Quat quat)
		{
			LookRotation(tempVector3, tempVector2, tempVector, quat);
		}
		else if (@out is Rotator outR)
		{
			LookRotation(tempVector3, tempVector2, tempVector, TmpQuat);
			TmpQuat.Rotator(outR);
		}
	}

	[Obsolete("请改用 LookRotationForwardFirst(FVectorDouble, FVectorDouble, out FRotator)")]
	public void LookRotationForwardFirst(Vector forward, Vector up, object @out)
	{
		Vector tempVector = TempVector;
		tempVector.FromUeVector(forward);
		tempVector.Normalize();
		Vector tempVector2 = TempVector2;
		up.CrossProduct(tempVector, tempVector2);
		tempVector2.Normalize();
		Vector tempVector3 = TempVector3;
		tempVector.CrossProduct(tempVector2, tempVector3);
		if (@out is Quat quat)
		{
			LookRotation(tempVector, tempVector2, tempVector3, quat);
		}
		else if (@out is Rotator outR)
		{
			LookRotation(tempVector, tempVector2, tempVector3, TmpQuat);
			TmpQuat.Rotator(outR);
		}
	}

	public double GetCubicValue(double t)
	{
		return (-2.0 * t + 3.0) * t * t;
	}

	public string DecimalToBinary(int inDecimal)
	{
		int num = inDecimal;
		string text = "";
		if (num < 0)
		{
			text = "-";
			num = -num;
		}
		else
		{
			if (num == 0)
			{
				return "0";
			}
			text = "+";
		}
		Stack<int> stack = new Stack<int>();
		while (num > 0)
		{
			stack.Push((int)Math.Floor((double)(num % 2)));
			num = (int)Math.Floor((double)(num / 2));
		}
		int size = stack.Size;
		for (int i = 0; i < size; i++)
		{
			text += stack.Pop();
		}
		return text;
	}

	public double GetObliqueTriangleAngle(double a, double b, double c)
	{
		return Math.Acos((a * a + b * b - c * c) / (2.0 * a * b));
	}

	public double GetTriangleCircumradius(double a, double b, double c)
	{
		double num = (a + b + c) / 2.0;
		return a * b * c / (4.0 * Math.Sqrt(num * (num - a) * (num - b) * (num - c)));
	}

	public double VerticalFovToHorizontally(double verticalFov, double aspectRatio)
	{
		return Math.Atan(Math.Tan(verticalFov / 2.0 * 0.01745329238474369) * aspectRatio) * 2.0 * 57.295780181884766;
	}

	public double HorizontalFovToVertically(double horizontalFov, double aspectRatio)
	{
		return Math.Atan(Math.Tan(horizontalFov / 2.0 * 0.01745329238474369) / aspectRatio) * 2.0 * 57.295780181884766;
	}

	public bool IsValidNumber(double num)
	{
		if (double.IsNaN(num))
		{
			return false;
		}
		if (!double.IsFinite(num))
		{
			return false;
		}
		return true;
	}

	public bool IsValidNumbers(double x, double y, double z, int maxAbs = 100000000)
	{
		if (double.IsNaN(x) || double.IsNaN(y) || double.IsNaN(z))
		{
			return false;
		}
		if (!double.IsFinite(x) || !double.IsFinite(y) || !double.IsFinite(z))
		{
			return false;
		}
		if ((Math.Abs(x) >= (double)maxAbs && Math.Abs(x) != double.MaxValue) || (Math.Abs(y) >= (double)maxAbs && Math.Abs(y) != double.MaxValue) || (Math.Abs(z) >= (double)maxAbs && Math.Abs(z) != double.MaxValue))
		{
			return false;
		}
		return true;
	}

	public bool IsValidVector(IVector? vector, int maxAbs = 100000000)
	{
		if (vector == null)
		{
			return false;
		}
		double x = ((IVector2D)vector).X;
		double y = ((IVector2D)vector).Y;
		double z = vector.Z;
		if (double.IsNaN(x) || double.IsNaN(y) || double.IsNaN(z))
		{
			return false;
		}
		if (!double.IsFinite(x) || !double.IsFinite(y) || !double.IsFinite(z))
		{
			return false;
		}
		if ((Math.Abs(x) >= (double)maxAbs && Math.Abs(x) != double.MaxValue) || (Math.Abs(y) >= (double)maxAbs && Math.Abs(y) != double.MaxValue) || (Math.Abs(z) >= (double)maxAbs && Math.Abs(z) != double.MaxValue))
		{
			return false;
		}
		return true;
	}

	public bool IsValidRotator(IRotator? rotator, int maxAbs = 100000000)
	{
		if (rotator == null)
		{
			return false;
		}
		double num = rotator.Roll;
		double num2 = rotator.Pitch;
		double num3 = rotator.Yaw;
		if (double.IsNaN(num) || double.IsNaN(num2) || double.IsNaN(num3))
		{
			return false;
		}
		if (!double.IsFinite(num) || !double.IsFinite(num2) || !double.IsFinite(num3))
		{
			return false;
		}
		if ((Math.Abs(num) >= (double)maxAbs && Math.Abs(num) != double.MaxValue) || (Math.Abs(num2) >= (double)maxAbs && Math.Abs(num2) != double.MaxValue) || (Math.Abs(num3) >= (double)maxAbs && Math.Abs(num3) != double.MaxValue))
		{
			return false;
		}
		return true;
	}

	public bool IsValidQuat(IQuat? quat, int maxAbs = 100000000)
	{
		if (quat == null)
		{
			return false;
		}
		double x = quat.X;
		double y = quat.Y;
		double z = quat.Z;
		double w = quat.W;
		if (double.IsNaN(x) || double.IsNaN(y) || double.IsNaN(z) || double.IsNaN(w))
		{
			return false;
		}
		if (!double.IsFinite(x) || !double.IsFinite(y) || !double.IsFinite(z) || !double.IsFinite(w))
		{
			return false;
		}
		if ((Math.Abs(x) >= (double)maxAbs && Math.Abs(x) != double.MaxValue) || (Math.Abs(y) >= (double)maxAbs && Math.Abs(y) != double.MaxValue) || (Math.Abs(z) >= (double)maxAbs && Math.Abs(z) != double.MaxValue) || (Math.Abs(w) >= (double)maxAbs && Math.Abs(w) != double.MaxValue))
		{
			return false;
		}
		return true;
	}

	public bool LinePlaneIntersectionOriginNormal(Vector lineStart, Vector lineEnd, Vector planeOrigin, Vector planeNormal, Vector outIntersection)
	{
		double num = 0.0;
		lineEnd.Subtraction(lineStart, TempVector);
		Vector tempVector = TempVector;
		double num2 = tempVector.DotProduct(planeNormal);
		if (num2 == 0.0)
		{
			num = -1.0;
			outIntersection.Reset();
			return false;
		}
		planeOrigin.Subtraction(lineStart, TempVector2);
		num = TempVector2.DotProduct(planeNormal) / num2;
		if (num < 0.0 || num > 1.0)
		{
			outIntersection.Reset();
			return false;
		}
		lineStart.Addition(tempVector.Multiply(num, TempVector3), outIntersection);
		return true;
	}

	public bool IsLocationInsideCone(Vector coneLocation, Vector coneDirection, double coneHeight, double coneRadius, Vector point)
	{
		point.Subtraction(coneLocation, TempVector);
		double num = DotProduct((IVector)(object)TempVector, (IVector)(object)coneDirection);
		if (num < 0.0 || num > coneHeight)
		{
			return false;
		}
		double num2 = num / coneHeight * coneRadius;
		coneDirection.Multiply(num, TempVector2);
		TempVector.Subtraction(TempVector2, TempVector2);
		return TempVector2.SizeSquared() <= num2 * num2;
	}

	public double SegmentToSegmentDistance(Vector p1, Vector q1, Vector p2, Vector q2)
	{
		q1.Subtraction(p1, SegTempD1);
		q2.Subtraction(p2, SegTempD2);
		p1.Subtraction(p2, SegTempR);
		double num = SegTempD1.SizeSquared();
		double num2 = SegTempD2.SizeSquared();
		double num3 = DotProduct((IVector)(object)SegTempD2, (IVector)(object)SegTempR);
		double num4 = 0.0;
		double num5 = 0.0;
		if (num <= 9.999999747378752E-05 && num2 <= 9.999999747378752E-05)
		{
			return Vector.Dist(p1, p2);
		}
		if (num <= 9.999999747378752E-05)
		{
			num4 = 0.0;
			num5 = Clamp(num3 / num2, 0.0, 1.0);
		}
		else
		{
			double num6 = DotProduct((IVector)(object)SegTempD1, (IVector)(object)SegTempR);
			if (num2 <= 9.999999747378752E-05)
			{
				num5 = 0.0;
				num4 = Clamp((0.0 - num6) / num, 0.0, 1.0);
			}
			else
			{
				double num7 = DotProduct((IVector)(object)SegTempD1, (IVector)(object)SegTempD2);
				double num8 = num * num2 - num7 * num7;
				num4 = ((!(num8 > 9.999999747378752E-05)) ? 0.0 : Clamp((num7 * num3 - num6 * num2) / num8, 0.0, 1.0));
				num5 = (num7 * num4 + num3) / num2;
				if (num5 < 0.0)
				{
					num5 = 0.0;
					num4 = Clamp((0.0 - num6) / num, 0.0, 1.0);
				}
				else if (num5 > 1.0)
				{
					num5 = 1.0;
					num4 = Clamp((num7 - num6) / num, 0.0, 1.0);
				}
			}
		}
		SegTempD1.Multiply(num4, SegTempC1);
		SegTempC1.AdditionEqual(p1);
		SegTempD2.Multiply(num5, SegTempC2);
		SegTempC2.AdditionEqual(p2);
		return Vector.Dist(SegTempC1, SegTempC2);
	}

	public void SqInterpToVector(Vector from, Vector to, float maxAngle, Vector @out)
	{
		float num = (float)(Math.Acos(from.DotProduct(to)) * 57.295780181884766);
		if (num < maxAngle)
		{
			@out.DeepCopy(to);
			return;
		}
		Quat.FindBetween(from, to, TmpQuat);
		Quat.Slerp(Quat.IdentityProxy, TmpQuat, maxAngle / num, TmpQuat);
		TmpQuat.RotateVector(from, @out);
	}

	public void SqLerpVector(Vector from, Vector to, float alpha, Vector @out)
	{
		Quat.FindBetween(from, to, TmpQuat);
		Quat.Slerp(Quat.IdentityProxy, TmpQuat, alpha, TmpQuat);
		TmpQuat.RotateVector(from, @out);
	}

	public double ClampAngle(double angleDeg, double minAngleDeg, double maxAngleDeg)
	{
		double num = Rotator.ClampAxis(maxAngleDeg - minAngleDeg) * 0.5;
		double num2 = Rotator.ClampAxis(minAngleDeg + num);
		double num3 = Rotator.NormalizeAxis(angleDeg - num2);
		if (num3 > num)
		{
			return Rotator.NormalizeAxis(num2 + num);
		}
		if (num3 < 0.0 - num)
		{
			return Rotator.NormalizeAxis(num2 - num);
		}
		return Rotator.NormalizeAxis(angleDeg);
	}

	public void CheckNanObject(object obj, ref bool outHasNan, ref List<string>? outPaths, int maxDepth = 100)
	{
		outHasNan = false;
		outPaths = null;
		HashSet<object> visited;
		bool hasNan;
		List<string> paths;
		List<string> currentPath;
		if (NanCheckCount < MaxCheckTime)
		{
			NanCheckCount++;
			visited = new HashSet<object>(ReferenceEqualityComparer.Instance);
			hasNan = false;
			paths = new List<string>();
			currentPath = new List<string>();
			Traverse(obj, 0);
			outHasNan = hasNan;
			outPaths = paths;
		}
		void Traverse(object? value, int depth)
		{
			if (depth < maxDepth && value != null)
			{
				if (value is double num)
				{
					if (!IsValidNumber(num))
					{
						hasNan = true;
						paths.Add(string.Join(".", currentPath) + ": " + num);
					}
				}
				else if (value is float num2)
				{
					if (!IsValidNumber(num2))
					{
						hasNan = true;
						paths.Add(string.Join(".", currentPath) + ": " + num2);
					}
				}
				else
				{
					Type type = value.GetType();
					if (!type.IsPrimitive && !type.IsEnum && !(value is string) && !(value is decimal) && (type.IsValueType || visited.Add(value)))
					{
						if (value is Vector vector)
						{
							if (!IsValidVector((IVector?)(object)vector, 999999999))
							{
								hasNan = true;
								paths.Add(string.Join(".", currentPath) + ": " + vector.ToString());
							}
						}
						else if (value is Rotator rotator)
						{
							if (!IsValidRotator((IRotator?)(object)rotator, 999999999))
							{
								hasNan = true;
								paths.Add(string.Join(".", currentPath) + ": " + rotator.ToString());
							}
						}
						else if (value is Quat quat && !IsValidQuat((IQuat?)(object)quat, 999999999))
						{
							hasNan = true;
							paths.Add(string.Join(".", currentPath) + ": " + quat.ToString());
						}
						if (value is Array array)
						{
							int[] array2 = new int[array.Rank];
							for (int i = 0; i < array2.Length; i++)
							{
								array2[i] = array.GetLowerBound(i);
							}
							for (int j = 0; j < array.Length; j++)
							{
								currentPath.Add("[" + string.Join(",", array2) + "]");
								Traverse(array.GetValue(array2), depth + 1);
								currentPath.RemoveAt(currentPath.Count - 1);
								for (int num3 = array2.Length - 1; num3 >= 0; num3--)
								{
									if (array2[num3] < array.GetUpperBound(num3))
									{
										array2[num3]++;
										break;
									}
									array2[num3] = array.GetLowerBound(num3);
								}
							}
						}
						else
						{
							if (!NanInstanceFieldCache.TryGetValue(type, out FieldInfo[] value2))
							{
								value2 = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
								NanInstanceFieldCache.Add(type, value2);
							}
							FieldInfo[] array3 = value2;
							foreach (FieldInfo fieldInfo in array3)
							{
								currentPath.Add(fieldInfo.Name);
								Traverse(fieldInfo.GetValue(value), depth + 1);
								currentPath.RemoveAt(currentPath.Count - 1);
							}
						}
					}
				}
			}
		}
	}

	public T[] Shuffle<T>(T[] array)
	{
		for (int num = array.Length - 1; num > 0; num--)
		{
			int num2 = (int)Math.Floor(Random.NextDouble() * (double)(num + 1));
			int num3 = num;
			int num4 = num2;
			T val = array[num2];
			T val2 = array[num];
			array[num3] = val;
			array[num4] = val2;
		}
		return array;
	}

	public FBox BoxUnion(FBox a, FVector b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (a.IsValid != 0)
		{
			a.Min = new FVector(Math.Min(a.Min.X, b.X), Math.Min(a.Min.Y, b.Y), Math.Min(a.Min.Z, b.Z));
			a.Max = new FVector(Math.Max(a.Max.X, b.X), Math.Max(a.Max.Y, b.Y), Math.Max(a.Max.Z, b.Z));
		}
		else
		{
			a.Min = b;
			a.Max = b;
			a.IsValid = 1;
		}
		return a;
	}

	public FBoxSphereBounds BoxSphereBoundsUnion(FBoxSphereBounds a, FBoxSphereBounds b)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		FBox a2 = new FBox();
		a2 = BoxUnion(a2, (ref a.Origin) - (ref a.BoxExtent));
		a2 = BoxUnion(a2, (ref a.Origin) + (ref a.BoxExtent));
		a2 = BoxUnion(a2, (ref b.Origin) - (ref b.BoxExtent));
		a2 = BoxUnion(a2, (ref b.Origin) + (ref b.BoxExtent));
		FBoxSphereBounds val = new FBoxSphereBounds();
		FVector val2 = (ref a2.Max) - (ref a2.Min);
		val.BoxExtent = (ref val2) * 0.5f;
		val.Origin = (ref a2.Min) + (ref val.BoxExtent);
		val.SphereRadius = val.BoxExtent.Size();
		float sphereRadius = val.SphereRadius;
		val2 = (ref a.Origin) - (ref val.Origin);
		float val3 = val2.Size() + a.SphereRadius;
		val2 = (ref b.Origin) - (ref val.Origin);
		val.SphereRadius = Math.Min(sphereRadius, Math.Max(val3, val2.Size() + b.SphereRadius));
		return val;
	}

	public bool IsInSideBox(FBox box, FVector point)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (point.X > box.Min.X && point.X < box.Max.X && point.Y > box.Min.Y && point.Y < box.Max.Y && point.Z > box.Min.Z)
		{
			return point.Z < box.Max.Z;
		}
		return false;
	}

	public FBox BoxSphereBoundsGetBox(FBoxSphereBounds bounds)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		FVector val = (ref bounds.Origin) - (ref bounds.BoxExtent);
		FVector val2 = (ref bounds.Origin) + (ref bounds.BoxExtent);
		return new FBox(ref val, ref val2);
	}

	public bool IsInsideSphere(FVector center, double radius, FVector point, double tolerance = 9.999999747378752E-05)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		FVector val = (ref center) - (ref point);
		return (double)val.SizeSquared() <= Math.Pow(radius + tolerance, 2.0);
	}

	public bool IsInsideBoxSphereBounds(FBoxSphereBounds bounds, FVector point)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInsideSphere(bounds.Origin, bounds.SphereRadius, point))
		{
			return false;
		}
		return IsInSideBox(BoxSphereBoundsGetBox(bounds), point);
	}

	public bool IsAngleInRange(double angle, double left, double right)
	{
		if (left <= right)
		{
			if (angle >= left)
			{
				return angle <= right;
			}
			return false;
		}
		if (!(angle >= left))
		{
			return angle <= right;
		}
		return true;
	}

	public double NormalizeDeg180(double a)
	{
		double num = a % 360.0;
		if (num > 180.0)
		{
			num -= 360.0;
		}
		else if (num < -180.0)
		{
			num += 360.0;
		}
		return num;
	}

	public double VectorDistanceSquared(IVector v1, IVector v2)
	{
		return Math.Pow(((IVector2D)v2).X - ((IVector2D)v1).X, 2.0) + Math.Pow(((IVector2D)v2).Y - ((IVector2D)v1).Y, 2.0) + Math.Pow(v2.Z - v1.Z, 2.0);
	}

	public double VectorDistance(IVector v1, IVector v2)
	{
		return Math.Sqrt(VectorDistanceSquared(v1, v2));
	}

	private Vector GetTmpVector()
	{
		Vector vector = null;
		if (TmpVectorCache.Count > 0)
		{
			vector = TmpVectorCache[TmpVectorCache.Count - 1];
			TmpVectorCache.RemoveAt(TmpVectorCache.Count - 1);
			vector?.Reset();
		}
		if (vector == null)
		{
			vector = Vector.Create();
		}
		return vector;
	}

	private void PutTmpVector(Vector tmpVec)
	{
		tmpVec.Reset();
		TmpVectorCache.Add(tmpVec);
	}

	private Rotator GetTmpRotator()
	{
		Rotator rotator = null;
		if (TmpRotatorCache.Count > 0)
		{
			rotator = TmpRotatorCache[TmpRotatorCache.Count - 1];
			TmpRotatorCache.RemoveAt(TmpRotatorCache.Count - 1);
			rotator?.Reset();
		}
		if (rotator == null)
		{
			rotator = Rotator.Create();
		}
		return rotator;
	}

	private void PutTmpRotator(Rotator tmpRot)
	{
		tmpRot.Reset();
		TmpRotatorCache.Add(tmpRot);
	}

	public void ExecWithTmpVectorAndRotator(int vectorNum, int rotatorNum, Action<List<Vector>, List<Rotator>> func)
	{
		List<Vector> list = new List<Vector>();
		List<Rotator> list2 = new List<Rotator>();
		for (int i = 0; i < vectorNum; i++)
		{
			list.Add(GetTmpVector());
		}
		for (int j = 0; j < rotatorNum; j++)
		{
			list2.Add(GetTmpRotator());
		}
		func(list, list2);
		for (int k = 0; k < vectorNum; k++)
		{
			PutTmpVector(list[k]);
		}
		for (int l = 0; l < rotatorNum; l++)
		{
			PutTmpRotator(list2[l]);
		}
	}

	public Vector2D GetSpiralGrid(int testIndex, int totalN)
	{
		int num = testIndex;
		if (num >= totalN)
		{
			num %= totalN;
		}
		int num2 = (int)Math.Ceiling((Math.Sqrt(totalN) + 1.0) / 2.0);
		int i = 0;
		int num3 = 0;
		for (; i < num2; i++)
		{
			int num4 = 0;
			num4 = ((i == 0) ? 1 : (8 * i));
			if (num < num3 + num4)
			{
				break;
			}
			num3 += num4;
		}
		int num5 = num - num3;
		int num6 = 0;
		int num7 = 0;
		if (i == 0)
		{
			num6 = 0;
			num7 = 0;
		}
		else
		{
			int num8 = i * 2;
			int num9 = (int)Math.Floor((double)num5 / (double)num8);
			int num10 = num5 % num8;
			switch (num9)
			{
			case 0:
				num6 = -i + num10;
				num7 = -i;
				break;
			case 1:
				num6 = i;
				num7 = -i + num10;
				break;
			case 2:
				num6 = i - num10;
				num7 = i;
				break;
			case 3:
				num6 = -i;
				num7 = i - num10;
				break;
			}
		}
		return new Vector2D(num6, num7);
	}

	public Vector2D GetSequentialGrid(int testIndex, int totalN = 25, int xMax = 5)
	{
		int num = testIndex % totalN;
		if (num < 0)
		{
			num += totalN;
		}
		return new Vector2D(num % xMax, (int)Math.Floor((double)num / (double)xMax));
	}

	public int[] GenerateUniqueRandomNumbers(int min = 0, int max = 30)
	{
		if (min > max)
		{
			int num = max;
			max = min;
			min = num;
		}
		List<int> list = new List<int>();
		for (int i = min; i <= max; i++)
		{
			list.Add(i);
		}
		for (int num2 = list.Count - 1; num2 > 0; num2--)
		{
			int num3 = (int)Math.Floor(Random.NextDouble() * (double)(num2 + 1));
			List<int> list2 = list;
			int index = num2;
			List<int> list3 = list;
			int index2 = num3;
			int value = list[num3];
			int value2 = list[num2];
			list2[index] = value;
			list3[index2] = value2;
		}
		return list.ToArray();
	}

	public Vector GetGravityPointOfPoints(Vector[] points)
	{
		if (points.Length == 0)
		{
			return Vector.Create(0.0, 0.0, 0.0);
		}
		Vector vector = Vector.Create(0.0, 0.0, 0.0);
		foreach (Vector vector2 in points)
		{
			vector.X += vector2.X;
			vector.Y += vector2.Y;
			vector.Z += vector2.Z;
		}
		vector.X /= points.Length;
		vector.Y /= points.Length;
		vector.Z /= points.Length;
		return vector;
	}

	public Vector GetCenterOfPoints(Vector[] points)
	{
		TempVector.DeepCopy(points[0]);
		TempVector2.DeepCopy(points[0]);
		Vector tempVector = TempVector;
		Vector tempVector2 = TempVector2;
		foreach (Vector vector in points)
		{
			tempVector.X = Math.Min(tempVector.X, vector.X);
			tempVector.Y = Math.Min(tempVector.Y, vector.Y);
			tempVector.Z = Math.Min(tempVector.Z, vector.Z);
			tempVector2.X = Math.Max(tempVector2.X, vector.X);
			tempVector2.Y = Math.Max(tempVector2.Y, vector.Y);
			tempVector2.Z = Math.Max(tempVector2.Z, vector.Z);
		}
		return Vector.Create((tempVector.X + tempVector2.X) / 2.0, (tempVector.Y + tempVector2.Y) / 2.0, (tempVector.Z + tempVector2.Z) / 2.0);
	}

	public Vector GetNextPointWithDistance(Vector p0, Vector p1, double distance)
	{
		Vector vector = Vector.Create((IVector?)(object)p0);
		Vector tempVector = TempVector;
		tempVector.DeepCopy(p1);
		tempVector.SubtractionEqual(vector).Normalize();
		return vector.AdditionEqual(tempVector.MultiplyEqual(distance));
	}

	public double ClampedAsin(double d)
	{
		return Math.Asin(MathCommon.Clamp(d, -1.0, 1.0));
	}

	public double ClampedAcos(double d)
	{
		return Math.Acos(MathCommon.Clamp(d, -1.0, 1.0));
	}

	public bool LocationInFastUeRange(FVectorDouble transformLocation, FRotator transformRotator, FVectorDouble location, double radius, FastUeFloatRange distanceRange, FastUeFloatRange angleRange, FastUeFloatRange heightRange)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		FQuat val = transformRotator.Quaternion();
		val = val.Inverse();
		FVectorDouble val2 = (ref location) - (ref transformLocation);
		FVector val3 = FVectorDouble.op_Implicit(ref val2);
		FVector val4 = val.RotateVector(ref val3);
		double value = val4.Z;
		if (!InFastUeRange(value, heightRange))
		{
			return false;
		}
		double value2 = Math.Max(1E-08, (double)val4.Size2D() - radius);
		if (!InFastUeRange(value2, distanceRange))
		{
			return false;
		}
		double angleByVector2D = GetAngleByVector2D((IVector)(object)val4);
		return InFastUeRangeAngle(angleByVector2D, angleRange);
	}

	public bool LocationInRangeArray(FVectorDouble transformLocation, FRotator transformRotator, FVectorDouble location, double radius, double[] distanceRange, double[] angleRange, double[] heightRange)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		FQuat val = transformRotator.Quaternion();
		val = val.Inverse();
		FVectorDouble val2 = (ref location) - (ref transformLocation);
		FVector val3 = FVectorDouble.op_Implicit(ref val2);
		FVector val4 = val.RotateVector(ref val3);
		double value = val4.Z;
		if (!InRangeArray(value, heightRange))
		{
			return false;
		}
		double value2 = (double)val4.Size2D() - radius;
		if (!InRangeArray(value2, distanceRange))
		{
			return false;
		}
		double angleByVector2D = GetAngleByVector2D((IVector)(object)val4);
		return InRangeAngleArray(angleByVector2D, angleRange);
	}

	public double GetAngleByVectorDot(FVectorDouble inA, FVectorDouble inB)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Sqrt(inA.X * inA.X + inA.Y * inA.Y + inA.Z * inA.Z);
		double num2 = Math.Sqrt(inB.X * inB.X + inB.Y * inB.Y + inB.Z * inB.Z);
		return Math.Acos(MathCommon.Clamp((inA.X * inB.X + inA.Y * inB.Y + inA.Z * inB.Z) / (num * num2), -1.0, 1.0)) * 57.295780181884766;
	}

	public FRotator VectorToRotator(FVectorDouble inA)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		return new FRotator((float)(Math.Atan2(inA.Z, Math.Sqrt(inA.X * inA.X + inA.Y * inA.Y)) * 57.295780181884766), (float)(Math.Atan2(inA.Y, inA.X) * 57.295780181884766), 0f);
	}

	public void InverseTransformPositionNoScale(FVectorDouble translation, FRotator rotation, FVectorDouble v, out FVectorDouble @out)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		FQuat val = rotation.Quaternion();
		val = val.Inverse();
		FVectorDouble val2 = (ref v) - (ref translation);
		FVector val3 = FVectorDouble.op_Implicit(ref val2);
		FVector val4 = val.RotateVector(ref val3);
		@out = FVectorDouble.op_Implicit(ref val4);
	}

	public void LookRotationForwardFirst(FVectorDouble forward, FVectorDouble up, out FRotator @out)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		FVector val = FVectorDouble.op_Implicit(ref forward);
		FVector val2 = FVectorDouble.op_Implicit(ref up);
		@out = UKuroAnimMathLibrary.LookRotation_ForwardFirst(ref val, ref val2);
	}

	public void RotatorInterpConstantTo(FRotator from, FRotator to, float deltaTime, float interpSpeed, out FRotator res)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (deltaTime <= 0f || interpSpeed <= 0f)
		{
			res = from;
			return;
		}
		float num = interpSpeed * deltaTime;
		res = WrapRotator(new FRotator(to.Pitch - from.Pitch, to.Yaw - from.Yaw, to.Roll - from.Roll));
		res = new FRotator(Clamp(res.Pitch, 0f - num, num) + from.Pitch, Clamp(res.Yaw, 0f - num, num) + from.Yaw, Clamp(res.Roll, 0f - num, num) + from.Roll);
		res = WrapRotator(res);
	}

	private static FRotator WrapRotator(FRotator rotator)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		return new FRotator(MathCommon.WrapAngle(rotator.Pitch), MathCommon.WrapAngle(rotator.Yaw), MathCommon.WrapAngle(rotator.Roll));
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		MathUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static MathUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public MathUtils()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
