using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class MotorcycleRailMoveUtils : Singleton
{
	private readonly Vector TmpVector1 = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Vector TmpVector3 = Vector.Create();

	private readonly Vector TmpVector4 = Vector.Create();

	private readonly Vector TmpVector5 = Vector.Create();

	private readonly Rotator TmpRotator1 = Rotator.Create();

	public TRailMoveChecker RailMoveCheckerCheckRailLenLeft = (RailMoveContext checkRailMoveContext, EnterRailCondition? enterRailCondition = null) =>
	{
		RailMoveTarget railMoveTarget = checkRailMoveContext.RailMoveTarget;
		bool isForward = railMoveTarget.IsForward;
		if (railMoveTarget.TargetSpline == null)
		{
			return false;
		}
		return isForward ? (railMoveTarget.TargetSpline.GetSplineLength() - railMoveTarget.TargetSplineDist > (enterRailCondition?.MinRailLenLeftAfterEnterRail ?? 0f)) : (railMoveTarget.TargetSplineDist > (enterRailCondition?.MinRailLenLeftAfterEnterRail ?? 0f));
	};

	private static MotorcycleRailMoveUtils? _instance;

	public static MotorcycleRailMoveUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new MotorcycleRailMoveUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool ExecCheckList(RailMoveContext checkRailMoveContext, EnterRailCondition? enterRailCondition = null, IList<TRailMoveChecker>? checkList = null, bool bEnableLog = false, string? logSource = null)
	{
		if (checkList == null)
		{
			return true;
		}
		for (int i = 0; i < checkList.Count; i++)
		{
			if (!checkList[i](checkRailMoveContext, enterRailCondition))
			{
				if (bEnableLog)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Source", logSource);
					buffer[1] = ("CheckerIndex", i);
					instance.Info((ELogModule)317, (ELogAuthor)40, "[MotorcycleRailMoveUtils] ExecCheckList not pass", (ReadOnlySpan<(string, object)>)buffer);
				}
				return false;
			}
		}
		if (bEnableLog)
		{
			Log.Instance.Info((ELogModule)317, (ELogAuthor)40, "[MotorcycleRailMoveUtils] ExecCheckList pass", new ReadOnlySpan<(string, object)>(("Source", (object)logSource)));
		}
		return true;
	}

	public bool CalcRailMoveTargetNotAdvanceBySpeed(RailMoveContext checkRailMoveContext, double minSpeed, double maxSpeed)
	{
		SplineCurve railSpline = checkRailMoveContext.RailSpline;
		if (railSpline == null)
		{
			return false;
		}
		bool isForward = checkRailMoveContext.IsForward;
		RailMoveTarget railMoveTarget = checkRailMoveContext.RailMoveTarget;
		Vector sourceLoc = checkRailMoveContext.SourceLoc;
		Vector sourceVel = checkRailMoveContext.SourceVel;
		railMoveTarget.TargetSpline = railSpline;
		railMoveTarget.IsForward = isForward;
		railMoveTarget.TargetSplineInputKey = railSpline.FindInputKeyClosestToWorldLocation(sourceLoc);
		railMoveTarget.TargetSplineDist = railSpline.GetDistanceAlongSplineAtSplineInputKey(railMoveTarget.TargetSplineInputKey);
		railSpline.GetDirectionAtSplineInputKey(railMoveTarget.TargetSplineInputKey, (ESplineCoordinateSpace)1, railMoveTarget.TargetSplineDir);
		railSpline.GetRotationAtSplineInputKey(railMoveTarget.TargetSplineInputKey, (ESplineCoordinateSpace)1, railMoveTarget.TargetSplineRot);
		railSpline.GetLocationAtSplineInputKey(railMoveTarget.TargetSplineInputKey, (ESplineCoordinateSpace)1, railMoveTarget.TargetLoc);
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector2;
		if (isForward)
		{
			tmpVector2.DeepCopy(railMoveTarget.TargetSplineDir);
		}
		else
		{
			railMoveTarget.TargetSplineDir.UnaryNegation(tmpVector2);
		}
		double num = sourceVel.DotProduct(tmpVector2);
		num = ((num > 0.0) ? num : 0.0);
		num = MathUtils.Instance.Clamp(num, minSpeed, maxSpeed);
		railMoveTarget.TargetSplineDir.Multiply(num, railMoveTarget.TargetVel);
		if (tmpVector2.IsZero())
		{
			return false;
		}
		MathUtils.Instance.LookRotationForwardFirst(tmpVector2, railMoveTarget.TargetSplineRot.Quaternion((Quat)null).GetUpVector(tmpVector), (object)railMoveTarget.TargetRot);
		return true;
	}

	public bool CalcRailMoveTargetAdvanceBySpeed(RailMoveContext checkRailMoveContext, double duration, double minSpeed, double maxSpeed)
	{
		SplineCurve railSpline = checkRailMoveContext.RailSpline;
		if (railSpline == null)
		{
			return false;
		}
		bool isForward = checkRailMoveContext.IsForward;
		RailMoveTarget railMoveTarget = checkRailMoveContext.RailMoveTarget;
		Vector sourceLoc = checkRailMoveContext.SourceLoc;
		Vector sourceVel = checkRailMoveContext.SourceVel;
		railMoveTarget.TargetSpline = railSpline;
		railMoveTarget.IsForward = isForward;
		float splineLength = railSpline.GetSplineLength();
		float num = railSpline.FindInputKeyClosestToWorldLocation(sourceLoc);
		float num2 = MathUtils.Instance.Clamp(railSpline.GetDistanceAlongSplineAtSplineInputKey(num), 0f, splineLength);
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector2;
		Vector tmpVector3 = TmpVector3;
		Vector tmpVector4 = TmpVector4;
		Vector tmpVector5 = TmpVector5;
		railSpline.GetDirectionAtSplineInputKey(num, (ESplineCoordinateSpace)1, tmpVector);
		railSpline.GetLocationAtSplineInputKey(num, (ESplineCoordinateSpace)1, tmpVector2);
		if (isForward)
		{
			tmpVector4.DeepCopy(tmpVector);
		}
		else
		{
			tmpVector.UnaryNegation(tmpVector4);
		}
		double num3 = Vector.PointPlaneDist(sourceLoc, tmpVector2, tmpVector4);
		double num4 = sourceVel.DotProduct(tmpVector4);
		num4 = ((num4 > 0.0) ? num4 : 0.0);
		num4 = MathUtils.Instance.Clamp(num4, minSpeed, maxSpeed);
		double num5 = 0.0;
		if (MathUtils.Instance.IsNearlyZero(num4, (double?)9.999999747378752E-05))
		{
			num5 = 0.0;
		}
		else if (num3 < 0.0)
		{
			double num6 = (0.0 - num3) / num4;
			double num7 = Math.Max(0.0, duration - num6);
			num5 = num4 * num7;
		}
		else
		{
			num5 = num4 * duration;
		}
		if (isForward)
		{
			railMoveTarget.TargetSplineDist = (float)MathUtils.Instance.Clamp((double)num2 + num5, 0.0, (double)splineLength);
		}
		else
		{
			railMoveTarget.TargetSplineDist = (float)MathUtils.Instance.Clamp((double)num2 - num5, 0.0, (double)splineLength);
		}
		railMoveTarget.TargetSplineInputKey = railSpline.GetInputKeyAtDistanceAlongSpline(railMoveTarget.TargetSplineDist);
		railSpline.GetRotationAtSplineInputKey(railMoveTarget.TargetSplineInputKey, (ESplineCoordinateSpace)1, railMoveTarget.TargetSplineRot);
		railSpline.GetDirectionAtSplineInputKey(railMoveTarget.TargetSplineInputKey, (ESplineCoordinateSpace)1, railMoveTarget.TargetSplineDir);
		railSpline.GetLocationAtSplineInputKey(railMoveTarget.TargetSplineInputKey, (ESplineCoordinateSpace)1, railMoveTarget.TargetLoc);
		if (isForward)
		{
			tmpVector5.DeepCopy(railMoveTarget.TargetSplineDir);
		}
		else
		{
			railMoveTarget.TargetSplineDir.UnaryNegation(tmpVector5);
		}
		if (tmpVector5.IsZero())
		{
			return false;
		}
		MathUtils.Instance.LookRotationForwardFirst(tmpVector5, railMoveTarget.TargetSplineRot.Quaternion((Quat)null).GetUpVector(tmpVector3), (object)railMoveTarget.TargetRot);
		tmpVector5.Multiply(num4, railMoveTarget.TargetVel);
		return true;
	}

	public bool RailMoveCheckerCheckRelativeLocation(RailMoveContext checkRailMoveContext, EnterRailCondition? enterRailCondition = null)
	{
		if (enterRailCondition == null)
		{
			return false;
		}
		RailMoveTarget railMoveTarget = checkRailMoveContext.RailMoveTarget;
		Vector sourceLoc = checkRailMoveContext.SourceLoc;
		bool isForward = railMoveTarget.IsForward;
		if (railMoveTarget.TargetSpline == null)
		{
			return false;
		}
		if ((isForward && MathUtils.Instance.IsNearlyZero((double)railMoveTarget.TargetSplineDist, (double?)9.999999747378752E-05)) || (!isForward && MathUtils.Instance.IsNearlyZero((double)(railMoveTarget.TargetSpline.GetSplineLength() - railMoveTarget.TargetSplineDist), (double?)9.999999747378752E-05)))
		{
			return true;
		}
		Vector tmpVector = TmpVector1;
		sourceLoc.Subtraction(railMoveTarget.TargetLoc, tmpVector);
		railMoveTarget.TargetRot.Quaternion((Quat)null).UnRotateVector(tmpVector, tmpVector);
		double num = 0.0;
		if (MathUtils.Instance.IsNearlyZero(tmpVector.Z, (double?)9.999999747378752E-05))
		{
			num = ((!MathUtils.Instance.IsNearlyZero(tmpVector.Y, (double?)9.999999747378752E-05)) ? 90 : 0);
		}
		else
		{
			num = Math.Atan(Math.Abs(tmpVector.Y) / tmpVector.Z) * 57.295780181884766;
			if (num < 0.0)
			{
				num += 180.0;
			}
		}
		return num <= (double)enterRailCondition.MaxAngleBetweenTargetUpAndDirPlaneProjectionOfTargetToCurrent;
	}

	public bool RailMoveCheckerCheckVehicleNotReverseMove(RailMoveContext checkRailMoveContext, EnterRailCondition? enterRailCondition = null)
	{
		Vector tmpVector = TmpVector1;
		checkRailMoveContext.SourceRot.Quaternion((Quat)null).GetForwardVector(tmpVector);
		if (checkRailMoveContext.SourceVel.DotProduct(tmpVector) < 0.0)
		{
			return false;
		}
		return true;
	}

	public bool RailMoveCheckerCheckAngleBetweenVehicleUpAndRailUp(RailMoveContext checkRailMoveContext, EnterRailCondition? enterRailCondition = null)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (enterRailCondition == null)
		{
			return false;
		}
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector1;
		checkRailMoveContext.RailMoveTarget.TargetSplineRot.Quaternion((Quat)null).GetUpVector(tmpVector2);
		checkRailMoveContext.SourceRot.Quaternion((Quat)null).GetUpVector(tmpVector);
		if (MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(tmpVector2), Vector.op_Implicit(tmpVector)) > (double)enterRailCondition.MaxAngleBetweenUpAndRailUp)
		{
			return false;
		}
		return true;
	}

	public bool RailMoveCheckerCheckAngleBetweenVehicleForwardAndRailTangent(RailMoveContext checkRailMoveContext, EnterRailCondition? enterRailCondition = null)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (enterRailCondition == null)
		{
			return false;
		}
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector2;
		if (!checkRailMoveContext.RailMoveTarget.IsForward)
		{
			checkRailMoveContext.RailMoveTarget.TargetSplineDir.UnaryNegation(tmpVector2);
		}
		else
		{
			tmpVector2.DeepCopy(checkRailMoveContext.RailMoveTarget.TargetSplineDir);
		}
		if (tmpVector2.IsZero())
		{
			return false;
		}
		checkRailMoveContext.SourceRot.Quaternion((Quat)null).GetForwardVector(tmpVector);
		if (Math.Abs(MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(tmpVector2), Vector.op_Implicit(tmpVector))) > (double)enterRailCondition.MaxAngleBetweenForwardAndRailTangent)
		{
			return false;
		}
		return true;
	}

	public bool RailMoveCheckerCheckAngleBetweenVehicleVelocityAndRailTangent(RailMoveContext checkRailMoveContext, EnterRailCondition? enterRailCondition = null)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (enterRailCondition == null)
		{
			return false;
		}
		Vector tmpVector = TmpVector1;
		if (!checkRailMoveContext.RailMoveTarget.IsForward)
		{
			checkRailMoveContext.RailMoveTarget.TargetSplineDir.UnaryNegation(tmpVector);
		}
		else
		{
			tmpVector.DeepCopy(checkRailMoveContext.RailMoveTarget.TargetSplineDir);
		}
		if (tmpVector.IsZero())
		{
			return false;
		}
		if (!checkRailMoveContext.SourceVel.IsNearlyZero(9.999999747378752E-05) && Math.Abs(MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(tmpVector), Vector.op_Implicit(checkRailMoveContext.SourceVel))) > (double)enterRailCondition.MaxAngleBetweenVelocityAndRailTangent)
		{
			return false;
		}
		return true;
	}

	public double GetDistanceFromTargetToRail(USplineComponent targetSplineComp, TRailMoveGetter targetMoveGetter)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (!targetMoveGetter(MathUtils.Instance.CommonTempVector))
		{
			return -1.0;
		}
		FVectorDouble val = MathUtils.Instance.CommonTempVector.ToUeVector(false);
		float num = targetSplineComp.D_FindInputKeyClosestToWorldLocation(ref val);
		FVectorDouble val2 = targetSplineComp.D_GetLocationAtSplineInputKey(num, (ESplineCoordinateSpace)1);
		return MathUtils.Instance.VectorDistance((IVector)(object)val2, (IVector)(object)MathUtils.Instance.CommonTempVector);
	}

	public EMotorcycleSide? GetRailRelativeSideOfTarget(USplineComponent targetSplineComp, TRailMoveGetter vehicleMoveGetter)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector2;
		Rotator tmpRotator = TmpRotator1;
		if (!vehicleMoveGetter(tmpVector, tmpRotator))
		{
			return null;
		}
		FVectorDouble val = tmpVector.ToUeVector(false);
		float num = targetSplineComp.D_FindInputKeyClosestToWorldLocation(ref val);
		val = targetSplineComp.D_GetLocationAtSplineInputKey(num, (ESplineCoordinateSpace)1);
		tmpVector2.FromUeVector(ref val);
		tmpVector2.SubtractionEqual(tmpVector);
		tmpRotator.Quaternion(MathUtils.Instance.CommonTempQuat).UnRotateVector(tmpVector2, tmpVector2);
		if (MathUtils.Instance.IsNearlyZero(tmpVector2.Y, (double?)9.999999747378752E-05))
		{
			return EMotorcycleSide.Middle;
		}
		return (!(tmpVector2.Y < 0.0)) ? EMotorcycleSide.Right : EMotorcycleSide.Left;
	}

	public void UpdateRailMoveConfig(string targetRowName, MotorcycleRailMoveConfig targetConfig, Func<string, SMotorRailMoveConfig?> ueConfigGetter)
	{
		string text = "Default";
		if (targetRowName != text)
		{
			UpdateRailMoveConfig(text, targetConfig, ueConfigGetter);
		}
		SMotorRailMoveConfig sMotorRailMoveConfig = ueConfigGetter(targetRowName);
		if ((UnrealScriptStructProxy)(object)sMotorRailMoveConfig == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)317, (ELogAuthor)40, "[MotorcycleRailMoveUtils] UpdateRailMoveConfig失败，找不到对应行的数据", new ReadOnlySpan<(string, object)>(("targetRowName", (object)targetRowName)));
		}
		else
		{
			targetConfig.UpdateFromUeData(sMotorRailMoveConfig);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		MotorcycleRailMoveUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static MotorcycleRailMoveUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
