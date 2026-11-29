using System;

namespace CSharpScript.Game.Utils;

public class ActionUtils
{
	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public static void CalcCatapultToTargetConfigByGravity(Vector startPos, Vector targetLocation, Vector locationOffset, float heightOffset, float gravityMagnitude, Vector gravityDirect, Vector defaultForward, CatapultToTargetResult @out)
	{
		targetLocation.Subtraction(startPos, TmpVector);
		TmpVector.Normalize(9.99999993922529E-09);
		gravityDirect.UnaryNegation(TmpVector2);
		if (Math.Abs(TmpVector.DotProduct(TmpVector2)) < 0.9999)
		{
			MathUtils.Instance.LookRotationUpFirst(TmpVector, TmpVector2, (object)TmpQuat);
		}
		else
		{
			TmpVector.DeepCopy(defaultForward);
			MathUtils.Instance.LookRotationUpFirst(TmpVector, TmpVector2, (object)TmpQuat);
		}
		TmpQuat.Rotator(@out.EndRotator);
		TmpQuat.RotateVector(locationOffset, TmpVector);
		@out.EndPoint.Set(targetLocation.X + TmpVector.X, targetLocation.Y + TmpVector.Y, targetLocation.Z + TmpVector.Z);
		double znInGravity = GravityUtils.Instance.GetZnInGravity(gravityDirect, startPos);
		double znInGravity2 = GravityUtils.Instance.GetZnInGravity(gravityDirect, @out.EndPoint);
		double num = Math.Max(znInGravity, znInGravity2) + (double)heightOffset;
		float num2 = (float)Math.Sqrt(2.0 * Math.Max(0.0, num - znInGravity) / (double)gravityMagnitude);
		float num3 = (float)Math.Sqrt(2.0 * Math.Max(0.0, num - znInGravity2) / (double)gravityMagnitude);
		@out.MiddlePoint.DeepCopy(@out.EndPoint);
		@out.MiddlePoint.SubtractionEqual(startPos);
		GravityUtils.Instance.ConvertToPlanarVectorForDirect(gravityDirect, @out.MiddlePoint);
		@out.MiddlePoint.MultiplyEqual((double)(num2 / (num2 + num3)));
		@out.MiddlePoint.AdditionEqual(startPos);
		GravityUtils.Instance.SetZnInGravity(gravityDirect, @out.MiddlePoint, num);
		@out.Time1 = num2;
		@out.StartPoint.DeepCopy(startPos);
		@out.GravityMagnitude = gravityMagnitude;
		@out.GravityDirect.DeepCopy(gravityDirect);
	}

	public static void CalcCatapultToTargetConfigByTime(Vector startPos, Vector targetLocation, Vector locationOffset, float time1, Vector gravityDirect, Vector defaultForward, CatapultToTargetResult @out)
	{
		targetLocation.Subtraction(startPos, TmpVector);
		TmpVector.Normalize(9.99999993922529E-09);
		gravityDirect.UnaryNegation(TmpVector2);
		if (Math.Abs(TmpVector.DotProduct(TmpVector2)) < 0.9999)
		{
			MathUtils.Instance.LookRotationUpFirst(TmpVector, TmpVector2, (object)TmpQuat);
		}
		else
		{
			TmpVector.DeepCopy(defaultForward);
			MathUtils.Instance.LookRotationUpFirst(TmpVector, TmpVector2, (object)TmpQuat);
		}
		TmpQuat.Rotator(@out.EndRotator);
		TmpQuat.RotateVector(locationOffset, TmpVector);
		@out.EndPoint.Set(targetLocation.X + TmpVector.X, targetLocation.Y + TmpVector.Y, targetLocation.Z + TmpVector.Z);
		@out.MiddlePoint.DeepCopy(@out.EndPoint);
		@out.Time1 = time1;
		@out.StartPoint.DeepCopy(startPos);
		@out.GravityMagnitude = 0f;
		@out.GravityDirect.DeepCopy(gravityDirect);
	}
}
