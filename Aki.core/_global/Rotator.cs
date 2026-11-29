using System;
using Aki.Common.Common;
using Aki.Protocol;
using UnrealEngine;
using UnrealEngine.Bulitin.Utils;
using UnrealEngine.Extension;

[Obsolete("手写数学库已废弃，请改用 UnrealEngine.FRotator")]
public class Rotator : IRotator, IClearable, ILogFormattedPrint
{
	public float Pitch;

	public float Yaw;

	public float Roll;

	private Quat? QuatInternal;

	[StaticVariableRuleIgnore]
	public static readonly Rotator ZeroRotatorProxy = new Rotator(0f, 0f, 0f);

	[StaticVariableRuleIgnore]
	public static readonly FRotator ZeroRotator = new FRotator(0f, 0f, 0f);

	float IRotator.Pitch
	{
		get
		{
			return Pitch;
		}
		set
		{
			Pitch = value;
		}
	}

	float IRotator.Yaw
	{
		get
		{
			return Yaw;
		}
		set
		{
			Yaw = value;
		}
	}

	float IRotator.Roll
	{
		get
		{
			return Roll;
		}
		set
		{
			Roll = value;
		}
	}

	[Obsolete("迁移期隐式转换：请确认不在每帧热点路径上")]
	public static implicit operator FRotator(Rotator v)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (v != null)
		{
			return new FRotator(v.Pitch, v.Yaw, v.Roll);
		}
		return default;
	}

	[Obsolete("迁移期隐式转换：请确认不在每帧热点路径上")]
	public static implicit operator Rotator(FRotator v)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return Create(v.Pitch, v.Yaw, v.Roll);
	}

	public override string ToString()
	{
		return $"(Pitch = {Pitch}, Yaw = {Yaw}, Roll = {Roll})";
	}

	public string ToFormattedString()
	{
		return ToString();
	}

	public void ToFormattedString(UnsafeStringBuilder sb)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		AppendInterpolatedStringHandler val = new AppendInterpolatedStringHandler(27, 3, sb);
		val.AppendLiteral("(Pitch = ");
		val.AppendFormatted<float>(Pitch);
		val.AppendLiteral(", Yaw = ");
		val.AppendFormatted<float>(Yaw);
		val.AppendLiteral(", Roll = ");
		val.AppendFormatted<float>(Roll);
		val.AppendLiteral(")");
		sb.Append(ref val);
	}

	public void Clear()
	{
		Reset();
	}

	public Rotator()
	{
	}

	public Rotator(float inPitch, float inYaw, float inRoll)
	{
		Pitch = inPitch;
		Yaw = inYaw;
		Roll = inRoll;
	}

	public void Set(float inPitch, float inYaw, float inRoll)
	{
		Pitch = inPitch;
		Yaw = inYaw;
		Roll = inRoll;
	}

	public void FromUeRotator(IRotator inR)
	{
		Pitch = inR.Pitch;
		Yaw = inR.Yaw;
		Roll = inR.Roll;
	}

	public void FromUeRotator(Rotator inR)
	{
		Pitch = inR.Pitch;
		Yaw = inR.Yaw;
		Roll = inR.Roll;
	}

	public void FromUeRotator(Rotator inR)
	{
		Pitch = inR.Pitch;
		Yaw = inR.Yaw;
		Roll = inR.Roll;
	}

	public void FromUeRotator(in FRotator inR)
	{
		Pitch = inR.Pitch;
		Yaw = inR.Yaw;
		Roll = inR.Roll;
	}

	public void DeepCopy(IRotator inR)
	{
		Set(inR.Pitch, inR.Yaw, inR.Roll);
	}

	public void DeepCopy(Rotator inR)
	{
		Set(inR.Pitch, inR.Yaw, inR.Roll);
	}

	public void DeepCopy(in FRotator inR)
	{
		Set(inR.Pitch, inR.Yaw, inR.Roll);
	}

	public static Rotator Create(float pitch, float yaw, float roll)
	{
		return new Rotator(pitch, yaw, roll);
	}

	public static Rotator Create(IRotator? inR)
	{
		if (inR == null)
		{
			return new Rotator();
		}
		return new Rotator(inR.Pitch, inR.Yaw, inR.Roll);
	}

	public static Rotator Create()
	{
		return new Rotator();
	}

	public FRotator ToUeRotator()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return new FRotator(Pitch, Yaw, Roll);
	}

	public static float NormalizeAxis(float angle)
	{
		float num = ClampAxis(angle);
		if (num > 180f)
		{
			num -= 360f;
		}
		return num;
	}

	public static double NormalizeAxis(double angle)
	{
		double num = ClampAxis(angle);
		if (num > 180.0)
		{
			num -= 360.0;
		}
		return num;
	}

	public Rotator Normalize(Rotator outR)
	{
		outR.Pitch = NormalizeAxis(Pitch);
		outR.Yaw = NormalizeAxis(Yaw);
		outR.Roll = NormalizeAxis(Roll);
		return outR;
	}

	public static float ClampAxis(float angle)
	{
		float num = angle % 360f;
		if (num < 0f)
		{
			num += 360f;
		}
		return num;
	}

	public static double ClampAxis(double angle)
	{
		double num = angle % 360.0;
		if (num < 0.0)
		{
			num += 360.0;
		}
		return num;
	}

	public Rotator Clamp(Rotator outR)
	{
		outR.Pitch = ClampAxis(Pitch);
		outR.Yaw = ClampAxis(Yaw);
		outR.Roll = ClampAxis(Roll);
		return outR;
	}

	public void Vector(Vector outV)
	{
		float degVal = MathCommon.WrapAngle(Pitch);
		float degVal2 = MathCommon.WrapAngle(Yaw);
		float num = MathCommon.DegreeToRadian(degVal);
		float num2 = MathCommon.DegreeToRadian(degVal2);
		double num3 = Math.Cos(num);
		double z = Math.Sin(num);
		double num4 = Math.Cos(num2);
		double num5 = Math.Sin(num2);
		outV.X = num3 * num4;
		outV.Y = num3 * num5;
		outV.Z = z;
	}

	public Quat Quaternion(Quat? outQ = null)
	{
		Quat quat = outQ;
		if (quat == null)
		{
			if (QuatInternal == null)
			{
				QuatInternal = Quat.Create();
			}
			quat = QuatInternal;
		}
		float num = Pitch % 360f;
		float num2 = Yaw % 360f;
		float num3 = Roll % 360f;
		float num4 = num * ((float)Math.PI / 360f);
		float num5 = num2 * ((float)Math.PI / 360f);
		float num6 = num3 * ((float)Math.PI / 360f);
		double num7 = Math.Sin(num4);
		double num8 = Math.Cos(num4);
		double num9 = Math.Sin(num5);
		double num10 = Math.Cos(num5);
		double num11 = Math.Sin(num6);
		double num12 = Math.Cos(num6);
		double x = num12 * num7 * num9 - num11 * num8 * num10;
		double y = (0.0 - num12) * num7 * num10 - num11 * num8 * num9;
		double z = num12 * num8 * num9 - num11 * num7 * num10;
		double w = num12 * num8 * num10 + num11 * num7 * num9;
		quat.X = x;
		quat.Y = y;
		quat.Z = z;
		quat.W = w;
		return quat;
	}

	public bool IsNearlyZero()
	{
		float num = 0.0001f;
		if (!(Math.Abs(NormalizeAxis(Yaw)) > num) && !(Math.Abs(NormalizeAxis(Pitch)) > num))
		{
			return !(Math.Abs(NormalizeAxis(Roll)) > num);
		}
		return false;
	}

	public bool Equals(Rotator b, float tolerance = 0.0001f)
	{
		if (!(Math.Abs(NormalizeAxis(Yaw - b.Yaw)) > tolerance) && !(Math.Abs(NormalizeAxis(Pitch - b.Pitch)) > tolerance))
		{
			return !(Math.Abs(NormalizeAxis(Roll - b.Roll)) > tolerance);
		}
		return false;
	}

	public bool Equals2(IRotator inB, float tolerance = 0.0001f)
	{
		if (!(Math.Abs(NormalizeAxis(Yaw - inB.Yaw)) > tolerance) && !(Math.Abs(NormalizeAxis(Pitch - inB.Pitch)) > tolerance))
		{
			return !(Math.Abs(NormalizeAxis(Roll - inB.Roll)) > tolerance);
		}
		return false;
	}

	public Rotator AdditionEqual(IRotator inB)
	{
		Pitch += inB.Pitch;
		Yaw += inB.Yaw;
		Roll += inB.Roll;
		return this;
	}

	public Rotator SubtractionEqual(IRotator inB)
	{
		Pitch -= inB.Pitch;
		Yaw -= inB.Yaw;
		Roll -= inB.Roll;
		return this;
	}

	public Rotator MultiplyEqual(float inV)
	{
		Pitch *= inV;
		Yaw *= inV;
		Roll *= inV;
		return this;
	}

	public void UnaryNegation(Rotator outV)
	{
		outV.Pitch = 0f - Pitch;
		outV.Yaw = 0f - Yaw;
		outV.Roll = 0f - Roll;
	}

	public void Reset()
	{
		Pitch = 0f;
		Yaw = 0f;
		Roll = 0f;
	}

	public static void UeRotatorCopy(FRotator inR, FRotator outR)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		outR.Pitch = inR.Pitch;
		outR.Yaw = inR.Yaw;
		outR.Roll = inR.Roll;
	}

	public static void Lerp(Rotator from, Rotator to, float alpha, Rotator outR)
	{
		outR.Pitch = to.Pitch - from.Pitch;
		outR.Yaw = to.Yaw - from.Yaw;
		outR.Roll = to.Roll - from.Roll;
		MathCommon.VectorNormalizeRotator((IRotator)(object)outR);
		outR.Pitch *= alpha;
		outR.Pitch += from.Pitch;
		outR.Yaw *= alpha;
		outR.Yaw += from.Yaw;
		outR.Roll *= alpha;
		outR.Roll += from.Roll;
		MathCommon.VectorNormalizeRotator((IRotator)(object)outR);
	}

	public static float AxisLerp(float from, float to, float alpha)
	{
		return MathCommon.WrapAngle(MathCommon.WrapAngle(to - from) * alpha + from);
	}

	public Rotator ToProtocolRotator()
	{
		Rotator val = Rotator.Create();
		val.Pitch = Pitch;
		val.Roll = Roll;
		val.Yaw = Yaw;
		return val;
	}

	static Rotator()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
	}
}
