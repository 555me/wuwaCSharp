using System;
using UnrealEngine;

public class BigJumpUnit
{
	public const float DEFAULT_GRAVITY = 1960f;

	private float TimeLength1;

	private float TimeLength2;

	private readonly Vector StartPoint = Vector.Create();

	private readonly Vector MiddlePoint = Vector.Create();

	private readonly Vector EndPoint = Vector.Create();

	private UCurveFloat? Curve;

	private float Gravity2;

	private Vector GravityDirect = Vector.Create(0.0, 0.0, -1.0);

	private readonly Vector Speed1 = Vector.Create();

	private readonly Vector Speed2 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private bool GotStartQuat;

	private bool GotEndQuat;

	private readonly Quat StartQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat EndQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Rotator EndRotator = Rotator.Create();

	private UCurveFloat? RotatorCurve;

	public float RisingTime => TimeLength1;

	public float TimeLength => TimeLength1 + TimeLength2;

	public Rotator GetEndRotator()
	{
		return EndRotator;
	}

	public void SetAll(float time1, Vector startPoint, Vector middlePoint, Vector endPoint, string curvePath = "", float gravity2 = 1960f, Rotator? endRotator = null, Vector? gravityDirect = null, string rotatorCurve = "", Quat? startQuat = null)
	{
		TimeLength1 = time1;
		StartPoint.DeepCopy(startPoint);
		MiddlePoint.DeepCopy(middlePoint);
		EndPoint.DeepCopy(endPoint);
		Curve = (string.IsNullOrEmpty(curvePath) ? null : ResourceSystem.Instance.Load<UCurveFloat>(curvePath, "js_undefined"));
		if (startQuat != null)
		{
			StartQuat.DeepCopy(startQuat);
			GotStartQuat = true;
		}
		else
		{
			GotStartQuat = true;
		}
		if (endRotator != null)
		{
			EndRotator.DeepCopy(endRotator);
			GotEndQuat = true;
			EndRotator.Quaternion(EndQuat);
			if (!GotStartQuat)
			{
				StartQuat.DeepCopy(EndQuat);
			}
		}
		else
		{
			GotEndQuat = false;
		}
		RotatorCurve = (string.IsNullOrEmpty(rotatorCurve) ? null : ResourceSystem.Instance.Load<UCurveFloat>(rotatorCurve, "js_undefined"));
		Gravity2 = gravity2;
		GravityDirect.DeepCopy(gravityDirect ?? Vector.DownVectorProxy);
	}

	public void SetStartPoint(Vector startPoint)
	{
		StartPoint.DeepCopy(startPoint);
	}

	public void Init()
	{
		EndPoint.Subtraction(MiddlePoint, TmpVector);
		if (Gravity2 > 0f && GravityUtils.Instance.GetZnInGravity(GravityDirect, TmpVector) < -1E-08)
		{
			EndPoint.Subtraction(StartPoint, TmpVector);
			if (!GotEndQuat)
			{
				GravityDirect.UnaryNegation(TmpVector2);
				MathUtils.Instance.LookRotationUpFirst(TmpVector, TmpVector2, (object)EndQuat);
				EndQuat.Rotator(EndRotator);
			}
			MiddlePoint.Subtraction(StartPoint, TmpVector2);
			GravityUtils.Instance.ConvertToPlanarVectorForDirect(GravityDirect, TmpVector);
			GravityUtils.Instance.ConvertToPlanarVectorForDirect(GravityDirect, TmpVector2);
			TmpVector.Normalize(9.99999993922529E-09);
			TmpVector.MultiplyEqual(TmpVector2.DotProduct(TmpVector));
			TmpVector.AdditionEqual(StartPoint);
			double znInGravityForDirect = GravityUtils.Instance.GetZnInGravityForDirect(GravityDirect, MiddlePoint);
			MiddlePoint.DeepCopy(TmpVector);
			GravityUtils.Instance.SetZnInGravity(GravityDirect, MiddlePoint, znInGravityForDirect);
			double znInGravityForDirect2 = GravityUtils.Instance.GetZnInGravityForDirect(GravityDirect, EndPoint);
			TimeLength2 = (float)Math.Sqrt((znInGravityForDirect - znInGravityForDirect2) * 2.0 / (double)Gravity2);
			EndPoint.Subtraction(MiddlePoint, TmpVector);
			GravityUtils.Instance.ConvertToPlanarVectorForDirect(GravityDirect, TmpVector);
			TmpVector.Division((double)TimeLength2, Speed2);
			MiddlePoint.Subtraction(StartPoint, TmpVector);
			GravityUtils.Instance.ConvertToPlanarVectorForDirect(GravityDirect, TmpVector);
			TmpVector.DivisionEqual((double)TimeLength1);
			TmpVector.MultiplyEqual(2.0);
			TmpVector.Subtraction(Speed2, Speed1);
		}
		else
		{
			MiddlePoint.Subtraction(StartPoint, TmpVector);
			GravityUtils.Instance.ConvertToPlanarVectorForDirect(GravityDirect, TmpVector);
			TmpVector.DivisionEqual((double)TimeLength1);
			Speed1.DeepCopy(TmpVector);
			Speed2.DeepCopy(Speed1);
			TimeLength2 = 0f;
		}
		if (!GotStartQuat)
		{
			StartQuat.DeepCopy(EndQuat);
		}
	}

	public override string ToString()
	{
		return $"TimeLength: {TimeLength1} + {TimeLength2}, Points: {((object)StartPoint).ToString()}, {((object)MiddlePoint).ToString()}, {((object)EndPoint).ToString()}\n  Gravity2: {Gravity2}, GravityDirect: {((object)GravityDirect).ToString()}, Speeds: {((object)Speed1).ToString()}, {((object)Speed2).ToString()}\n  GotEndQuat: {GotEndQuat}, EndRotator: {((object)EndRotator).ToString()}, Curve: {Curve != null}, RotatorCurve: {RotatorCurve != null}";
	}

	public void GetLocation(float time, Vector output)
	{
		if (time < TimeLength1)
		{
			Vector.Lerp(Speed1, Speed2, (double)(time / TimeLength1), output);
			output.AdditionEqual(Speed1);
			output.MultiplyEqual((double)(time / 2f));
			output.AdditionEqual(StartPoint);
			float num = ((Curve != null) ? Curve.GetFloatValue(time / TimeLength1) : ((CurveBase)CurveUtils.DefaultPara).GetCurrentValue(time / TimeLength1));
			double znInGravityForDirect = GravityUtils.Instance.GetZnInGravityForDirect(GravityDirect, StartPoint);
			double znInGravityForDirect2 = GravityUtils.Instance.GetZnInGravityForDirect(GravityDirect, MiddlePoint);
			GravityUtils.Instance.SetZnInGravity(GravityDirect, output, MathUtils.Instance.Lerp(znInGravityForDirect, znInGravityForDirect2, (double)num));
		}
		else
		{
			float num2 = time - TimeLength1;
			Speed2.Multiply((double)num2, output);
			GravityUtils.Instance.SetZnInGravity(GravityDirect, output, (0f - Gravity2 * num2 * num2) / 2f);
			output.AdditionEqual(MiddlePoint);
		}
	}

	public void GetOffset(float time, float deltaTime, Vector output)
	{
		GetLocation(time, TmpVector);
		GetLocation(time + deltaTime, output);
		output.SubtractionEqual(TmpVector);
	}

	public void GetSpeed(float time, Vector output)
	{
		if (time < TimeLength1)
		{
			Vector.Lerp(Speed1, Speed2, (double)(time / TimeLength1), output);
			output.AdditionEqual(Speed1);
			output.MultiplyEqual(0.5);
			float num = time / TimeLength1;
			float num4;
			if (Curve != null)
			{
				float num2 = Math.Max(0f, num - 0.001f);
				float num3 = Math.Min(1f, num + 0.001f);
				num4 = (Curve.GetFloatValue(num3) - Curve.GetFloatValue(num2)) / (num3 - num2);
			}
			else
			{
				num4 = 2f * (1f - num);
			}
			double znInGravityForDirect = GravityUtils.Instance.GetZnInGravityForDirect(GravityDirect, StartPoint);
			double znInGravityForDirect2 = GravityUtils.Instance.GetZnInGravityForDirect(GravityDirect, MiddlePoint);
			GravityUtils.Instance.SetZnInGravity(GravityDirect, output, (double)num4 * (znInGravityForDirect2 - znInGravityForDirect) / (double)TimeLength1);
		}
		else
		{
			output.DeepCopy(Speed2);
			float num5 = time - TimeLength1;
			GravityUtils.Instance.SetZnInGravity(GravityDirect, output, (0f - Gravity2) * num5);
		}
	}

	public void GetQuat(float time, Quat @out)
	{
		float num = time / TimeLength;
		if (RotatorCurve != null)
		{
			num = RotatorCurve.GetFloatValue(num);
		}
		Quat.Slerp(StartQuat, EndQuat, num, @out);
	}

	public void GetQuatOffset(float time, float deltaTime, Quat @out)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (!GotEndQuat)
		{
			@out.DeepCopy(Quat.Identity);
			return;
		}
		GetQuat(time, TmpQuat);
		TmpQuat.Inverse(TmpQuat2);
		GetQuat(time + deltaTime, TmpQuat);
		TmpQuat.Multiply(TmpQuat2, @out);
	}
}
