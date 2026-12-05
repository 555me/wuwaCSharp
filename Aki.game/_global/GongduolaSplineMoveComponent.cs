using System;
using UnrealEngine;

public class GongduolaSplineMoveComponent : VehicleSplineMoveComponent
{
	private const float UNLOCK_TURN_INPUT_MIN_ANGLE = 10f;

	private const float INPUT_ADJUST_FORWARD_MIN_YAW = 45f;

	private const float INPUT_ADJUST_FORWARD_MAX_YAW = 60f;

	protected Vector LastLockedInput = Vector.Create();

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override void InputAdjustSlideTrack(Vector inputDirect)
	{
		SplineQuat.Inverse(TmpQuat);
		ActorComp.ActorLocationProxy.Subtraction(SplineLocation, TmpVector1);
		TmpQuat.RotateVector(TmpVector1, TmpVector);
		TmpQuat.Multiply(ActorComp.ActorQuatProxy, TmpQuat1);
		TmpQuat1.Rotator(TmpRotator);
		SplineMoveParams currentSplineMoveParamsInternal = CurrentSplineMoveParamsInternal;
		float currentValue = currentSplineMoveParamsInternal.EdgeLimitCurve.GetCurrentValue((float)Math.Abs(TmpVector.Y) / currentSplineMoveParamsInternal.MaxOffsetDist);
		float num = 0f - currentSplineMoveParamsInternal.InputLimitAngle;
		float num2 = currentSplineMoveParamsInternal.InputLimitAngle;
		if (TmpVector.Y < 0.0)
		{
			num *= 1f - currentValue;
		}
		else
		{
			num2 *= 1f - currentValue;
		}
		TmpVector1.DeepCopy(inputDirect);
		ConvertToTriangleInput(TmpVector1);
		TmpVector1.X = 1.0;
		AdjustInputForValid(TmpVector1, (float)TmpVector.Y, TmpRotator.Yaw, num, num2);
		ConvertToCircleInput(TmpVector1);
		VehicleActorComp?.SetInputDirect((IVector)(object)TmpVector1, clearGravityDirect: false, EInputDirectSpace.Relative);
	}

	protected void ConvertToTriangleInput(Vector inOutInput)
	{
		double absMax = inOutInput.GetAbsMax();
		if (!(inOutInput.Size() < 1.0) && !(absMax < 0.0001))
		{
			inOutInput.MultiplyEqual(1.0 / absMax);
		}
	}

	protected void ConvertToCircleInput(Vector inOutInput)
	{
		if (!(inOutInput.Size() < 1.0))
		{
			inOutInput.Normalize(9.99999993922529E-09);
		}
	}

	protected void AdjustInputForValid(Vector inOutInput, float curDist, float curYaw, float minYaw, float maxYaw)
	{
		SplineMoveParams? currentSplineMoveParams = CurrentSplineMoveParams;
		if (currentSplineMoveParams == null || !currentSplineMoveParams.OnlyForward)
		{
			return;
		}
		float num = Math.Min(maxYaw - curYaw, curYaw - minYaw);
		if (TmpVector1.Y * LastLockedInput.Y <= 0.0 || num > 10f)
		{
			LastLockedInput.Reset();
		}
		SplineMoveParams currentSplineMoveParams2 = CurrentSplineMoveParams;
		bool flag = currentSplineMoveParams2.CurrentMaxOffset <= currentSplineMoveParams2.MaxOffsetDist;
		bool flag2 = MathUtils.Instance.InRangeArray((double)curYaw, new double[2] { minYaw, maxYaw });
		if (!flag)
		{
			if (Math.Abs(curYaw) >= 90f)
			{
				inOutInput.Y = -Math.Sign(curDist);
				return;
			}
			int num2 = ((curDist > 0f) ? 1 : (-1));
			int num3 = ((curYaw > 0f) ? 1 : (-1));
			if (num2 * num3 > 0)
			{
				inOutInput.Y = -Math.Sign(curYaw);
				return;
			}
			float num4 = Math.Abs(curYaw);
			int num5 = ((num4 < 45f) ? 1 : ((num4 > 60f) ? (-1) : 0));
			inOutInput.Y = num5 * Math.Sign(curYaw);
		}
		else if (!flag2)
		{
			LastLockedInput.DeepCopy(inOutInput);
			inOutInput.Y = -Math.Sign(curYaw);
		}
		else if (LastLockedInput.Y * inOutInput.Y > 0.0)
		{
			inOutInput.Y = 0.0;
		}
	}

	protected override void ApplySplineMoveDaConfig()
	{
		if (ExtraMoveParams != null)
		{
			GongduolaPerformComponent component = ((EntityComponent)this).Entity.GetComponent<GongduolaPerformComponent>();
			if (component?.Config is GongduolaConfig)
			{
				((GongduolaConfig)component.Config).BaseMaxSpeed = ExtraMoveParams.ForwardSpeed;
				((GongduolaConfig)component.Config).BaseMaxAcceleration = ExtraMoveParams.ForwardAcceleration;
				component.RefreshMoveConfigFromVehicleConfig();
				component.SetEnableInputSprint(ExtraMoveParams.DisableSprint != true);
			}
		}
	}

	protected override void ResetSplineMoveDaConfig()
	{
		GongduolaPerformComponent component = ((EntityComponent)this).Entity.GetComponent<GongduolaPerformComponent>();
		component?.ResetVehicleConfig(immediately: true);
		component?.SetEnableInputSprint(enable: true);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		if (((GongduolaSplineMoveComponent)(object)componentTemplate).LastLockedInput == null)
		{
			LastLockedInput = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastLockedInput), "LastLockedInput"))
		{
			return false;
		}
		return true;
	}
}
