using System;
using Aki.Common.Common;
using UnrealEngine;
using UnrealEngine.Bulitin.Utils;
using UnrealEngine.Extension;

[Obsolete("手写数学库已废弃，请改用 UnrealEngine.FQuat")]
public class Quat : IQuat, IClearable, ILogFormattedPrint
{
	public const double FindBetweenConst = 9.999999974752427E-07;

	public const double SlerpConst = 0.9998999834060669;

	public const double SingularityThreshold = 0.4999994933605194;

	public double X;

	public double Y;

	public double Z;

	public double W;

	[StaticVariableRuleIgnore]
	public static readonly FQuat Identity = new FQuat(0f, 0f, 0f, 1f);

	[StaticVariableRuleIgnore]
	public static readonly Quat IdentityProxy = new Quat(0.0, 0.0, 0.0, 1.0);

	private Rotator? RotatorInternal;

	[StaticVariableRuleIgnore]
	private static readonly Quat QuatMultiSignMask0 = new Quat(1.0, -1.0, 1.0, -1.0);

	[StaticVariableRuleIgnore]
	private static readonly Quat QuatMultiSignMask1 = new Quat(1.0, 1.0, -1.0, -1.0);

	[StaticVariableRuleIgnore]
	private static readonly Quat QuatMultiSignMask2 = new Quat(-1.0, 1.0, 1.0, -1.0);

	[StaticVariableRuleIgnore]
	private static readonly Quat OriginQuat1 = new Quat();

	[StaticVariableRuleIgnore]
	private static readonly Quat OriginQuat2 = new Quat();

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat1 = new Quat();

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat2 = new Quat();

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat3 = new Quat();

	double IQuat.X
	{
		get
		{
			return X;
		}
		set
		{
			X = value;
		}
	}

	double IQuat.Y
	{
		get
		{
			return Y;
		}
		set
		{
			Y = value;
		}
	}

	double IQuat.Z
	{
		get
		{
			return Z;
		}
		set
		{
			Z = value;
		}
	}

	double IQuat.W
	{
		get
		{
			return W;
		}
		set
		{
			W = value;
		}
	}

	public double this[int index] => index switch
	{
		0 => X, 
		1 => Y, 
		2 => Z, 
		3 => W, 
		_ => throw new IndexOutOfRangeException(), 
	};

	[Obsolete("迁移期隐式转换：请确认不在每帧热点路径上")]
	public static implicit operator FQuat(Quat v)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (v != null)
		{
			return new FQuat((float)v.X, (float)v.Y, (float)v.Z, (float)v.W);
		}
		return FQuat.Identity;
	}

	[Obsolete("迁移期隐式转换：请确认不在每帧热点路径上")]
	public static implicit operator Quat(FQuat v)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		return Create(v.X, v.Y, v.Z, v.W);
	}

	public override string ToString()
	{
		return $"X={X}, Y={Y}, Z={Z}, W={W}";
	}

	public string ToFormattedString()
	{
		return ToString();
	}

	public void ToFormattedString(UnsafeStringBuilder sb)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		AppendInterpolatedStringHandler val = new AppendInterpolatedStringHandler(14, 4, sb);
		val.AppendLiteral("X=");
		val.AppendFormatted<double>(X);
		val.AppendLiteral(", Y=");
		val.AppendFormatted<double>(Y);
		val.AppendLiteral(", Z=");
		val.AppendFormatted<double>(Z);
		val.AppendLiteral(", W=");
		val.AppendFormatted<double>(W);
		sb.Append(ref val);
	}

	public void Clear()
	{
		Reset();
	}

	public FQuat ToUeQuat()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		return new FQuat((float)X, (float)Y, (float)Z, (float)W);
	}

	public void FromUeQuat(IQuat inQ)
	{
		X = inQ.X;
		Y = inQ.Y;
		Z = inQ.Z;
		W = inQ.W;
	}

	public void FromUeQuat(Quat inQ)
	{
		X = inQ.X;
		Y = inQ.Y;
		Z = inQ.Z;
		W = inQ.W;
	}

	public void FromUeQuat(FQuat inQ)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		X = inQ.X;
		Y = inQ.Y;
		Z = inQ.Z;
		W = inQ.W;
	}

	public static Quat Create(double x = 0.0, double y = 0.0, double z = 0.0, double w = 1.0)
	{
		return new Quat(x, y, z, w);
	}

	public static Quat Create(IQuat inQ)
	{
		return new Quat(inQ.X, inQ.Y, inQ.Z, inQ.W);
	}

	public static Quat Create(Quat inQ)
	{
		return new Quat(inQ.X, inQ.Y, inQ.Z, inQ.W);
	}

	public static Quat Create(FQuat inQ)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		return new Quat(inQ.X, inQ.Y, inQ.Z, inQ.W);
	}

	public Quat()
	{
		W = 1.0;
	}

	public Quat(double inX = 0.0, double inY = 0.0, double inZ = 0.0, double inW = 1.0)
	{
		X = inX;
		Y = inY;
		Z = inZ;
		W = inW;
	}

	public void DeepCopy(Quat inQ)
	{
		Set(inQ.X, inQ.Y, inQ.Z, inQ.W);
	}

	public void DeepCopy(FQuat inQ)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Set(inQ.X, inQ.Y, inQ.Z, inQ.W);
	}

	public void Set(double inX, double inY, double inZ, double inW)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		X = inX;
		Y = inY;
		Z = inZ;
		W = inW;
		ToUeQuat();
	}

	public void Multiply(Quat inQ, Quat outQ)
	{
		VectorQuaternionMultiply(this, inQ, outQ);
		outQ.Inverse2(outQ);
	}

	public void Multiply(float inQ, Quat outQ)
	{
		outQ.X *= inQ;
		outQ.Y *= inQ;
		outQ.Z *= inQ;
		outQ.W *= inQ;
	}

	private static void FindBetweenHelper(Vector aV, Vector bV, float normAvBv, Quat outQ)
	{
		double num = (double)normAvBv + Vector.DotProduct(aV, bV);
		if (num > 9.999999974752427E-07 * (double)normAvBv)
		{
			outQ.X = aV.Y * bV.Z - aV.Z * bV.Y;
			outQ.Y = aV.Z * bV.X - aV.X * bV.Z;
			outQ.Z = aV.X * bV.Y - aV.Y * bV.X;
			outQ.W = num;
		}
		else
		{
			bool flag = Math.Abs(aV.X) > Math.Abs(aV.Y);
			outQ.X = (flag ? (0.0 - aV.Z) : 0.0);
			outQ.Y = (flag ? 0.0 : (0.0 - aV.Z));
			outQ.Z = (flag ? aV.X : aV.Y);
			outQ.W = 0.0;
		}
		outQ.Normalize();
	}

	private static void SlerpNotNormalized(Quat quat1, Quat quat2, float slerp, Quat outR)
	{
		double num = quat1.X * quat2.X + quat1.Y * quat2.Y + quat1.Z * quat2.Z + quat1.W * quat2.W;
		double num2 = Math.Abs(num);
		double num5;
		double num6;
		if (num2 < 0.9998999834060669)
		{
			double num3 = Math.Acos(num2);
			double num4 = 1.0 / Math.Sin(num3);
			num5 = Math.Sin((double)(1f - slerp) * num3) * num4;
			num6 = Math.Sin((double)slerp * num3) * num4;
		}
		else
		{
			num5 = 1f - slerp;
			num6 = slerp;
		}
		num6 = ((num < 0.0) ? (0.0 - num6) : num6);
		outR.X = num5 * quat1.X + num6 * quat2.X;
		outR.Y = num5 * quat1.Y + num6 * quat2.Y;
		outR.Z = num5 * quat1.Z + num6 * quat2.Z;
		outR.W = num5 * quat1.W + num6 * quat2.W;
	}

	public static void Squad(Quat quat1, Quat tang1, Quat quat2, Quat tang2, float alpha, Quat outQ)
	{
		SlerpNotNormalized(quat1, quat2, alpha, TmpQuat1);
		SlerpNotNormalized(tang1, tang2, alpha, TmpQuat2);
		Slerp(TmpQuat1, TmpQuat2, 2f * alpha * (1f - alpha), outQ);
	}

	public static void FindBetween(Vector from, Vector to, Quat outQ)
	{
		FindBetweenVectors(from, to, outQ);
	}

	public static double AngularDistance(Quat q1, Quat q2)
	{
		double value = q1.X * q2.X + q1.Y * q2.Y + q1.Z * q2.Z + q1.W * q2.W;
		return 2.0 * Math.Acos(Math.Min(Math.Abs(value), 1.0));
	}

	public static void FindBetweenVectors(Vector aV, Vector bV, Quat outQ)
	{
		float normAvBv = (float)Math.Sqrt(aV.SizeSquared() * bV.SizeSquared());
		FindBetweenHelper(aV, bV, normAvBv, outQ);
	}

	public static void Slerp(Quat quat1, Quat quat2, float slerp, Quat outQ)
	{
		SlerpNotNormalized(quat1, quat2, slerp, outQ);
		outQ.Normalize();
	}

	public bool Normalize(float tolerance = 1E-06f)
	{
		GetNormalized(this, tolerance);
		return true;
	}

	public void GetNormalized(Quat outQ, float tolerance = 1E-06f)
	{
		double num = X * X + Y * Y + Z * Z + W * W;
		if (num >= (double)tolerance)
		{
			double num2 = 1.0 / Math.Sqrt(num);
			outQ.X = X * num2;
			outQ.Y = Y * num2;
			outQ.Z = Z * num2;
			outQ.W = W * num2;
		}
		else
		{
			outQ.Reset();
		}
	}

	public void Reset()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		X = 0.0;
		Y = 0.0;
		Z = 0.0;
		W = 1.0;
		ToUeQuat();
	}

	public void RotateVector(Vector inV, Vector outV)
	{
		double num = (Y * inV.Z - Z * inV.Y) * 2.0;
		double num2 = (Z * inV.X - X * inV.Z) * 2.0;
		double num3 = (X * inV.Y - Y * inV.X) * 2.0;
		double num4 = Y * num3 - Z * num2;
		double num5 = Z * num - X * num3;
		double num6 = X * num2 - Y * num;
		outV.X = inV.X + W * num + num4;
		outV.Y = inV.Y + W * num2 + num5;
		outV.Z = inV.Z + W * num3 + num6;
	}

	public void UnRotateVector(Vector inV, Vector outV)
	{
		double num = 0.0 - X;
		double num2 = 0.0 - Y;
		double num3 = 0.0 - Z;
		double num4 = (num2 * inV.Z - num3 * inV.Y) * 2.0;
		double num5 = (num3 * inV.X - num * inV.Z) * 2.0;
		double num6 = (num * inV.Y - num2 * inV.X) * 2.0;
		double num7 = num2 * num6 - num3 * num5;
		double num8 = num3 * num4 - num * num6;
		double num9 = num * num5 - num2 * num4;
		outV.X = inV.X + W * num4 + num7;
		outV.Y = inV.Y + W * num5 + num8;
		outV.Z = inV.Z + W * num6 + num9;
	}

	public Rotator Rotator(Rotator? outR = null)
	{
		Rotator rotator = outR ?? RotatorInternal ?? (RotatorInternal = new Rotator());
		double num = Z * X - W * Y;
		double y = 2.0 * (W * Z + X * Y);
		double x = 1.0 - 2.0 * (Y * Y + Z * Z);
		if (num < -0.4999994933605194)
		{
			rotator.Pitch = -90f;
			rotator.Yaw = (float)Math.Atan2(y, x) * 57.29578f;
			rotator.Roll = global::Rotator.NormalizeAxis(0f - rotator.Yaw - 2f * (float)Math.Atan2(X, W) * 57.29578f);
		}
		else if (num > 0.4999994933605194)
		{
			rotator.Pitch = 90f;
			rotator.Yaw = (float)Math.Atan2(y, x) * 57.29578f;
			rotator.Roll = global::Rotator.NormalizeAxis(rotator.Yaw - 2f * (float)Math.Atan2(X, W) * 57.29578f);
		}
		else
		{
			rotator.Pitch = (float)Math.Asin(2.0 * num) * 57.29578f;
			rotator.Yaw = (float)Math.Atan2(y, x) * 57.29578f;
			rotator.Roll = (float)Math.Atan2((0.0 - (W * X + Y * Z)) * 2.0, 1.0 - 2.0 * (Y * Y + X * X)) * 57.29578f;
		}
		return rotator;
	}

	public void Inverse(Quat outQ)
	{
		outQ.X = 0.0 - X;
		outQ.Y = 0.0 - Y;
		outQ.Z = 0.0 - Z;
		outQ.W = W;
	}

	public void Inverse2(Quat outQ)
	{
		outQ.X = 0.0 - X;
		outQ.Y = 0.0 - Y;
		outQ.Z = 0.0 - Z;
		outQ.W = 0.0 - W;
	}

	public bool IsNearZero(float tolerance = 1E-06f)
	{
		if (Math.Abs(X) < (double)tolerance && Math.Abs(Y) < (double)tolerance && Math.Abs(Z) < (double)tolerance)
		{
			return Math.Abs(W) < (double)tolerance;
		}
		return false;
	}

	public Vector GetAxisX(Vector outV)
	{
		RotateVector(Vector.ForwardVectorProxy, outV);
		return outV;
	}

	public Vector GetAxisY(Vector outV)
	{
		RotateVector(Vector.RightVectorProxy, outV);
		return outV;
	}

	public Vector GetAxisZ(Vector outV)
	{
		RotateVector(Vector.UpVectorProxy, outV);
		return outV;
	}

	public Vector GetForwardVector(Vector outV)
	{
		return GetAxisX(outV);
	}

	public Vector GetRightVector(Vector outV)
	{
		return GetAxisY(outV);
	}

	public Vector GetUpVector(Vector outV)
	{
		return GetAxisZ(outV);
	}

	public static void ConstructorByAxisAngle(Vector axis, float angleRad, Quat outQ)
	{
		float num = 0.5f * angleRad;
		double num2 = Math.Sin(num);
		double w = Math.Cos(num);
		outQ.X = num2 * axis.X;
		outQ.Y = num2 * axis.Y;
		outQ.Z = num2 * axis.Z;
		outQ.W = w;
	}

	public bool Equals(Quat b, float tolerance = 0.0001f)
	{
		if (Math.Abs(X - b.X) <= (double)tolerance && Math.Abs(Y - b.Y) <= (double)tolerance && Math.Abs(Z - b.Z) <= (double)tolerance)
		{
			return Math.Abs(W - b.W) <= (double)tolerance;
		}
		return false;
	}

	public static void VectorQuaternionMultiply(Quat quat1, Quat quat2, Quat outQ)
	{
		OriginQuat1.FromUeQuat(quat1);
		OriginQuat2.FromUeQuat(quat2);
		TmpQuat1.Reset();
		TmpQuat2.Reset();
		TmpQuat3.Reset();
		VectorReplicate(OriginQuat1, 3, TmpQuat1);
		VectorMultiply(TmpQuat1, OriginQuat2, outQ);
		VectorReplicate(OriginQuat1, 0, TmpQuat1);
		VectorSwizzle(OriginQuat2, 3, 2, 1, 0, TmpQuat2);
		VectorMultiply(TmpQuat1, TmpQuat2, TmpQuat3);
		VectorMultiplyAdd(TmpQuat3, QuatMultiSignMask0, outQ, outQ);
		VectorReplicate(OriginQuat1, 1, TmpQuat1);
		VectorSwizzle(OriginQuat2, 2, 3, 0, 1, TmpQuat2);
		VectorMultiply(TmpQuat1, TmpQuat2, TmpQuat3);
		VectorMultiplyAdd(TmpQuat3, QuatMultiSignMask1, outQ, outQ);
		VectorReplicate(OriginQuat1, 2, TmpQuat1);
		VectorSwizzle(OriginQuat2, 1, 0, 3, 2, TmpQuat2);
		VectorMultiply(TmpQuat1, TmpQuat2, TmpQuat3);
		VectorMultiplyAdd(TmpQuat3, QuatMultiSignMask2, outQ, outQ);
	}

	private static void VectorMultiply(Quat q1, Quat q2, Quat outQ)
	{
		outQ.X = q1.X * q2.X;
		outQ.Y = q1.Y * q2.Y;
		outQ.Z = q1.Z * q2.Z;
		outQ.W = q1.W * q2.W;
	}

	private static void VectorMultiplyAdd(Quat q1, Quat q2, Quat q3, Quat outQ)
	{
		outQ.X = q1.X * q2.X + q3.X;
		outQ.Y = q1.Y * q2.Y + q3.Y;
		outQ.Z = q1.Z * q2.Z + q3.Z;
		outQ.W = q1.W * q2.W + q3.W;
	}

	private static void VectorReplicate(Quat quat, int index, Quat outQ)
	{
		outQ.W = (outQ.Z = (outQ.Y = (outQ.X = quat[index])));
	}

	private static void VectorSwizzle(Quat quat, int x, int y, int z, int w, Quat outQ)
	{
		outQ.X = quat[x];
		outQ.Y = quat[y];
		outQ.Z = quat[z];
		outQ.W = quat[w];
	}

	static Quat()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
