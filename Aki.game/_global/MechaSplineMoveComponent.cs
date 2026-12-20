using System;
using UnrealEngine;

public class MechaSplineMoveComponent : CharacterSplineMoveComponent
{
	[StaticVariableRuleIgnore]
	private static readonly FLinearColor greenColor = new FLinearColor(0f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor yellowColor = new FLinearColor(1f, 1f, 0f, 1f);

	private const float DEBUG_GRAVITY_DRAW_LENGTH = 300f;

	private const float AUTO_ADJUST_STANDBY_TIME = 500f;

	private float NoInputTime;

	private float AppliedZeroInputPitch;

	private CharacterJetFlightComponent? JetFlightComp;

	private bool InMechaAirPassage
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)CurrentSplineMoveType == 5;
		}
	}

	protected override bool Using3d
	{
		get
		{
			if (!InMechaAirPassage)
			{
				return base.Using3d;
			}
			return true;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		base.OnStart();
		JetFlightComp = ((EntityComponent)this).Entity.GetComponent<CharacterJetFlightComponent>();
		return true;
	}

	protected override bool OnEnd()
	{
		ApplyZeroInputPitch(0f);
		JetFlightComp = null;
		return base.OnEnd();
	}

	protected override void PositionAdjust(float timeKey, float deltaSeconds)
	{
		if (!InMechaAirPassage)
		{
			base.PositionAdjust(timeKey, deltaSeconds);
			return;
		}
		CharacterUnifiedStateComponent? unifiedComp = UnifiedComp;
		if (unifiedComp == null || unifiedComp.MoveState != ECharMoveState.MechJetFlight)
		{
			TargetLocation.DeepCopy(ActorComp.ActorLocationProxy);
		}
		else if (SplineDirection.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
		{
			TargetLocation.DeepCopy(ActorComp.ActorLocationProxy);
		}
		else
		{
			PositionAdjustCommon(timeKey, deltaSeconds);
		}
	}

	protected override void LimitRotation()
	{
		Vector actorForwardProxy = ActorComp.ActorForwardProxy;
		SplineQuat.UnRotateVector(actorForwardProxy, TmpVector);
		double num = Math.Sqrt(1.0 - TmpVector.Z * TmpVector.Z);
		if (MathUtils.Instance.IsNearlyZero(num, (double?)null))
		{
			return;
		}
		double yawLimitRad = GetYawLimitRad();
		double num2 = Math.Atan2(TmpVector.Y, TmpVector.X);
		if (!(Math.Abs(num2) <= yawLimitRad))
		{
			double num3 = (double)Math.Sign(num2) * yawLimitRad;
			TmpVector.X = Math.Cos(num3) * num;
			TmpVector.Y = Math.Sin(num3) * num;
			if (DebugMode)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("TimeKey", SplineTimeKey);
				buffer[1] = ("Forward", actorForwardProxy);
				buffer[2] = ("LocalLimited", TmpVector);
				buffer[3] = ("Yaw", num2 * 57.295780181884766);
				buffer[4] = ("YawLimit", yawLimitRad * 57.295780181884766);
				instance.Warn((ELogModule)86, (ELogAuthor)6, "Mecha SplineMove LimitRotation", (ReadOnlySpan<(string, object)>)buffer);
			}
			SplineQuat.RotateVector(TmpVector, TmpVector1);
			Quat.FindBetween(actorForwardProxy, TmpVector1, TmpQuat);
			TmpQuat.Multiply(TargetRotation, TargetRotation);
		}
	}

	private double GetYawLimitRad()
	{
		float num = CurrentSplineMoveParams.AdjustFacingLimit * ((float)Math.PI / 180f);
		UCurveFloat adjustFacingLimitCurve = CurrentSplineMoveParams.AdjustFacingLimitCurve;
		float maxOffsetDist = CurrentSplineMoveParams.MaxOffsetDist;
		if (adjustFacingLimitCurve == null || maxOffsetDist <= 0f)
		{
			return num;
		}
		ActorComp.ActorLocationProxy.Subtraction(SplineLocation, TmpVector1);
		SplineQuat.UnRotateVector(TmpVector1, TmpVector1);
		TmpVector1.X = 0.0;
		return num * adjustFacingLimitCurve.GetFloatValue((float)(TmpVector1.Size() / (double)maxOffsetDist));
	}

	protected override void InputAdjust()
	{
		RefreshZeroInputPitch();
		if (!InMechaAirPassage)
		{
			base.InputAdjust();
			return;
		}
		CharacterUnifiedStateComponent? unifiedComp = UnifiedComp;
		if (unifiedComp == null || unifiedComp.MoveState != ECharMoveState.MechJetFlight || SplineDirection.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
		{
			return;
		}
		if (CheckFullAutoAdjust())
		{
			InputAdjustInternal(0f, 0f);
			return;
		}
		UCurveFloat inputCorrectionCurve = CurrentSplineMoveParams.InputCorrectionCurve;
		float maxOffsetDist = CurrentSplineMoveParams.MaxOffsetDist;
		if (inputCorrectionCurve == null || maxOffsetDist <= 0f)
		{
			InputAdjustInternal(-1f, 1f);
			return;
		}
		ActorComp.ActorLocationProxy.Subtraction(SplineLocation, TmpVector1);
		SplineQuat.UnRotateVector(TmpVector1, TmpVector1);
		TmpVector1.X = 0.0;
		double num = TmpVector1.Size() / (double)maxOffsetDist;
		float floatValue = inputCorrectionCurve.GetFloatValue((float)num);
		float left = 0f - inputCorrectionCurve.GetFloatValue((float)(0.0 - num));
		InputAdjustInternal(left, floatValue);
	}

	private void RefreshZeroInputPitch()
	{
		if (InMechaAirPassage)
		{
			CharacterUnifiedStateComponent? unifiedComp = UnifiedComp;
			if (unifiedComp != null && unifiedComp.MoveState == ECharMoveState.MechJetFlight && !SplineDirection.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
			{
				SplineQuat.RotateVector(Vector.ForwardVectorProxy, TmpVector2);
				double d = MathUtils.Instance.Clamp(GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TmpVector2), -1.0, 1.0);
				ApplyZeroInputPitch((float)(Math.Asin(d) * 57.295780181884766));
				return;
			}
		}
		ApplyZeroInputPitch(0f);
	}

	private void ApplyZeroInputPitch(float zeroInputPitch)
	{
		if (!MathUtils.Instance.IsNearlyEqual((double)AppliedZeroInputPitch, (double)zeroInputPitch, (double?)null))
		{
			AppliedZeroInputPitch = zeroInputPitch;
			JetFlightComp?.SetZeroInputPitch(zeroInputPitch);
		}
	}

	private bool CheckFullAutoAdjust()
	{
		CharacterInputComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
		if (component == null || !component.GetMoveVectorCache().IsNearlyZero(9.999999747378752E-05))
		{
			NoInputTime = 0f;
			return false;
		}
		NoInputTime += Time.Instance.DeltaTime;
		return NoInputTime >= 500f;
	}

	private void InputAdjustInternal(float left, float right)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		float num = CurrentSplineMoveParams.PredictDist;
		if (!IsPositiveMoving)
		{
			num *= -1f;
		}
		USplineComponent spline = CurrentSplineMoveParams.Spline;
		float distanceAlongSplineAtSplineInputKey = spline.GetDistanceAlongSplineAtSplineInputKey(SplineTimeKey);
		Vector tmpVector = TmpVector;
		FVectorDouble val = spline.D_GetLocationAtDistanceAlongSpline(distanceAlongSplineAtSplineInputKey + num, (ESplineCoordinateSpace)1);
		tmpVector.FromUeVector(ref val);
		if (DebugMode)
		{
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)ActorComp.Owner, ActorComp.ActorLocation, TmpVector.ToUeVector(false), 5f, greenColor, 0f, 10f);
		}
		TmpVector.SubtractionEqual(ActorComp.ActorLocationProxy);
		TmpVector2.DeepCopy(TmpVector);
		TmpVector.Normalize(9.99999993922529E-09);
		FVector val2 = JetFlightComp?.GetInputByDirection(TmpVector.ToUeVectorOld(), CurrentSplineMoveParams.InputCorrectionBaseAngle, clampInput: false) ?? Vector.ZeroVector;
		double num2 = Math.Sqrt(val2.X * val2.X + val2.Y * val2.Y);
		double num3 = val2.X;
		double num4 = val2.Y;
		if (!MathUtils.Instance.IsNearlyZero(num2, (double?)null))
		{
			double num5 = (double)((left + right) / 2f) / num2;
			num3 += (double)val2.X * num5;
			num4 += (double)val2.Y * num5;
		}
		float num6 = (right - left) / 2f;
		Vector inputDirect = CharActorComp.GetInputDirect(EInputDirectSpace.Relative);
		double num7 = inputDirect.X - num3;
		double num8 = inputDirect.Y - num4;
		double num9 = Math.Sqrt(num7 * num7 + num8 * num8);
		if (!(num9 <= (double)num6))
		{
			double num10 = (double)num6 / num9;
			double num11 = MathUtils.Instance.Clamp(num3 + num7 * num10, -1.0, 1.0);
			double num12 = MathUtils.Instance.Clamp(num4 + num8 * num10, -1.0, 1.0);
			if (DebugMode)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray10<(string, object)> buffer = default;
				buffer[0] = ("TimeKey", SplineTimeKey);
				buffer[1] = ("PredictOffset", TmpVector2);
				buffer[2] = ("GravityDirect", ActorComp.ActorGravityDirectProxy);
				buffer[3] = ("Standard", val2);
				buffer[4] = ("CenterX", num3);
				buffer[5] = ("CenterY", num4);
				buffer[6] = ("Radius", num6);
				buffer[7] = ("OldInput", inputDirect);
				buffer[8] = ("NewX", num11);
				buffer[9] = ("NewY", num12);
				instance.Warn((ELogModule)86, (ELogAuthor)6, "Mecha SplineMove InputAdjust", (ReadOnlySpan<(string, object)>)buffer);
			}
			CharActorComp.SetInputDirectByNumber(num11, num12, 0.0, EInputDirectSpace.Relative);
		}
	}

	protected override void OnSelectNextSplineMoveEnd()
	{
		base.OnSelectNextSplineMoveEnd();
		if (!InMechaAirPassage)
		{
			ApplyZeroInputPitch(0f);
		}
	}

	protected override void OnSplineMoveDisable()
	{
		base.OnSplineMoveDisable();
		ApplyZeroInputPitch(0f);
	}

	protected override void UpdateSplineGravity(ESplineGravityUpdateType type)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		base.UpdateSplineGravity(type);
		if (DebugMode)
		{
			ActorComp.ActorGravityDirectProxy.Multiply(-300.0, TmpVector);
			TmpVector.AdditionEqual(ActorComp.ActorLocationProxy);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)ActorComp.Owner, ActorComp.ActorLocation, TmpVector.ToUeVector(false), 5f, yellowColor, 0f, 10f);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MechaSplineMoveComponent mechaSplineMoveComponent = (MechaSplineMoveComponent)(object)componentTemplate;
		NoInputTime = mechaSplineMoveComponent.NoInputTime;
		AppliedZeroInputPitch = mechaSplineMoveComponent.AppliedZeroInputPitch;
		if (mechaSplineMoveComponent.JetFlightComp == null)
		{
			JetFlightComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)JetFlightComp), "JetFlightComp"))
		{
			return false;
		}
		return true;
	}

	static MechaSplineMoveComponent()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
	}
}
