using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.Role.Common;
using AkiClient.Game.Aki.Data.Fight.AssestStruct;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using UnrealEngine;

public class CharacterSplineMoveComponent : BaseSplineMoveComponent, IStaticVariableResetter
{
	private const float COSINE_45 = 0.707f;

	private const float MAX_INPUT_COS = 0.707f;

	private const float FORWARD_BACKWARD_THRESHOLD = 0.5f;

	private const float FORECAST_DIST = 500f;

	private const float DAMPING = 0.96f;

	private const float STANDARD_FPS = 60f;

	[StaticVariableRuleIgnore]
	public static readonly string DaPath;

	private static BP_SplineMoveConfig_C? SplineMoveConfigInternal;

	private CharacterActorComponent? CharActorComp;

	private CharacterUnifiedStateComponent? UnifiedComp;

	private CharacterMoveComponent? MoveComp;

	private CharacterAnimationComponent? AnimComp;

	private BaseAttributeComponent? AttributeComp;

	private readonly Vector PathLineInputDirection = Vector.Create();

	public float LastRightSpeed;

	protected bool LastForward = true;

	public float MinTurnAngle;

	public float MaxTurnAngle;

	public float CurMaxWidth;

	public float CurMaxHeight;

	public float CurLongLen;

	public float CurShortLen;

	public Vector LocalOffset = Vector.Create();

	public Quat LocalQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public bool DebugMode;

	public static BP_SplineMoveConfig_C SplineMoveConfig
	{
		get
		{
			if (SplineMoveConfigInternal == null)
			{
				SplineMoveConfigInternal = ResourceSystem.Instance.GetLoadedAsset<BP_SplineMoveConfig_C>(DaPath);
			}
			return SplineMoveConfigInternal;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	static CharacterSplineMoveComponent()
	{
		DaPath = "/Game/Aki/Data/Fight/DA_SplineMoveConfig.DA_SplineMoveConfig";
		SplineMoveConfigInternal = null;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnStart()
	{
		base.OnStart();
		if (ActorComp is CharacterActorComponent charActorComp)
		{
			CharActorComp = charActorComp;
		}
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		UnifiedComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		AttributeComp = ((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>();
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		return base.OnEnd();
	}

	protected override void PositionAdjust(float timeKey, float deltaSeconds)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		ESplineMovePattern currentSplineMoveType = CurrentSplineMoveType;
		switch ((int)currentSplineMoveType)
		{
		case 1:
			PositionAdjustRacingTrack(timeKey, deltaSeconds);
			break;
		case 0:
		case 2:
			PositionAdjustCommon(timeKey, deltaSeconds);
			break;
		case 3:
			PositionAdjustAirPassage(timeKey, deltaSeconds);
			break;
		}
	}

	private void PositionAdjustRacingTrack(float timeKey, float deltaSeconds)
	{
		TargetLocation.DeepCopy(ActorComp.ActorLocationProxy);
		RacingLeftRight(deltaSeconds);
		if (!CheckAndLimitOnlyForwardMove() && LastSplineDirection.Normalize(9.99999993922529E-09))
		{
			CommonVelocityAdjusted();
			AdjustTargetLocationRacingTrack();
		}
		LimitMaxMove();
		MoveToTargetLocation(deltaSeconds);
	}

	protected void PositionAdjustAirPassage(float timeKey, float deltaSeconds)
	{
		if (CurrentSplineMoveParamsInternal.NeedLimitSoarTransform)
		{
			CharacterUnifiedStateComponent? unifiedComp = UnifiedComp;
			if (unifiedComp != null && unifiedComp.MoveState == ECharMoveState.Soar && !SplineDirection.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
			{
				TargetLocation.DeepCopy(ActorComp.ActorLocationProxy);
				CheckAndLimitOnlyForwardMove();
				TargetLocation.Subtraction(SplineLocation, OffsetVector);
				UpdateCrossSectionParamsAirPassage();
				RotationAndVelocityAdjustAirPassage();
				LimitCircleAxisMove();
				MoveToTargetLocation(deltaSeconds);
			}
		}
	}

	protected void RotationAndVelocityAdjustAirPassage()
	{
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		SplineMoveParams? currentSplineMoveParamsInternal = CurrentSplineMoveParamsInternal;
		CurveBase edgeLimitCurve = CurrentSplineMoveParamsInternal.EdgeLimitCurve;
		float num = ((CurMaxWidth != 0f) ? edgeLimitCurve.GetCurrentValue((float)Math.Abs(LocalOffset.Y) / CurMaxWidth) : 1f);
		float num2 = ((CurMaxHeight != 0f) ? edgeLimitCurve.GetCurrentValue((float)Math.Abs(LocalOffset.Z) / CurMaxHeight) : 1f);
		float num3 = 0f - currentSplineMoveParamsInternal.InputLimitAngle;
		float num4 = currentSplineMoveParamsInternal.InputLimitAngle;
		float num5 = 0f - currentSplineMoveParamsInternal.InputLimitAngle;
		float num6 = currentSplineMoveParamsInternal.InputLimitAngle;
		if (LocalOffset.Y < 0.0)
		{
			num3 *= 1f - num;
		}
		else
		{
			num4 *= 1f - num;
		}
		TmpVector1.DeepCopy(ActorComp.ActorForwardProxy);
		GravityUtils.Instance.GetBaseQuatInGravityForActor(ActorComp, TmpQuat);
		TmpQuat.Inverse(TmpQuat1);
		TmpQuat1.RotateVector(ActorComp.ActorForwardProxy, TmpVector1);
		double num7 = TmpVector1.HeadingAngle() * 57.295780181884766;
		TmpQuat1.RotateVector(SplineDirection, TmpVector1);
		double num8 = TmpVector1.HeadingAngle() * 57.295780181884766;
		double minAngle = num8 + (double)num3;
		double maxAngle = num8 + (double)num4;
		if (!InAngleRange(num7, minAngle, maxAngle))
		{
			double angleB = ClampAngle(num7, minAngle, maxAngle);
			double num9 = LerpAngle(num7, angleB, num);
			double num10 = MathUtils.Instance.WrapAngle(num9 - num7);
			TmpRotator.Set(0f, (float)num10, 0f);
			ActorComp?.AddActorLocalRotation(TmpRotator.ToUeRotator(), "轨道模式修正", sweep: true);
			TmpQuat1.RotateVector(CharActorComp.ActorVelocityProxy, TmpVector1);
			TmpRotator.Quaternion(TmpQuat1);
			TmpQuat1.RotateVector(TmpVector1, TmpVector);
			TmpQuat.RotateVector(TmpVector, TmpVector1);
			MoveComp?.SetForceSpeed((IVector)(object)TmpVector1);
			if (DebugMode)
			{
				TmpQuat1.RotateVector(ActorComp.ActorForwardProxy, TmpVector1);
				TmpVector1.HeadingAngle();
			}
		}
		if (LocalOffset.Z < 0.0)
		{
			num5 *= 1f - num2;
		}
		else
		{
			num6 *= 1f - num2;
		}
		CharActorComp.ActorVelocityProxy.GetSafeNormal(TmpVector1, 9.99999993922529E-09);
		double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TmpVector1);
		float num11 = (float)(Math.Asin(MathUtils.Instance.Clamp(znInGravityForActor, -1.0, 1.0)) * 57.295780181884766);
		double znInGravityForActor2 = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, SplineDirection);
		float num12 = (float)(Math.Asin(MathUtils.Instance.Clamp(znInGravityForActor2, -1.0, 1.0)) * 57.295780181884766);
		float num13 = num12 + num5;
		float num14 = num12 + num6;
		if (!InAngleRange(num11, num13, num14))
		{
			double angleB2 = ClampAngle(num11, num13, num14);
			double num15 = LerpAngle(num11, angleB2, num2);
			MathUtils.Instance.WrapAngle(num15 - (double)num11);
			double num16 = CharActorComp.ActorVelocityProxy.Size();
			TmpRotator.Set((float)num15, 0f, 0f);
			TmpRotator.Quaternion(TmpQuat);
			ActorComp.ActorQuatProxy.Multiply(TmpQuat, TmpQuat1);
			TmpQuat1.GetForwardVector(TmpVector1);
			TmpVector1.MultiplyEqual(num16);
			MoveComp.SetForceSpeed((IVector)(object)TmpVector1);
			if (DebugMode)
			{
				TmpQuat1.Rotator(TmpRotator);
			}
		}
	}

	protected void UpdateCrossSectionParamsAirPassage()
	{
		MathUtils.Instance.LookRotationUpFirst(SplineDirection, MoveComp.GravityUp, (object)LocalQuat);
		LocalQuat.GetForwardVector(TmpVector);
		TmpVector.Multiply(OffsetVector.DotProduct(TmpVector), TmpVector1);
		OffsetVector.SubtractionEqual(TmpVector1);
		LocalQuat.Inverse(TmpQuat1);
		TmpQuat1.RotateVector(OffsetVector, LocalOffset);
		SplineMoveParams currentSplineMoveParamsInternal = CurrentSplineMoveParamsInternal;
		double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, SplineDirection);
		if (Math.Abs(znInGravityForActor) > 0.7070000171661377)
		{
			CurShortLen = 0f;
			CurLongLen = 0f;
			CurMaxWidth = 0f;
			CurMaxHeight = 0f;
			return;
		}
		CurShortLen = currentSplineMoveParamsInternal.MaxOffsetDist;
		CurLongLen = CurShortLen / (float)Math.Sqrt(1.0 - znInGravityForActor * znInGravityForActor);
		double y = LocalOffset.Y;
		double z = LocalOffset.Z;
		float curShortLen = CurShortLen;
		float curLongLen = CurLongLen;
		double num = (double)(curShortLen * curShortLen) - (double)(curShortLen * curShortLen) * z * z / (double)(curLongLen * curLongLen);
		double num2 = (double)(curLongLen * curLongLen) - (double)(curLongLen * curLongLen) * y * y / (double)(curShortLen * curShortLen);
		CurMaxWidth = ((num <= 0.0) ? 0f : ((float)Math.Sqrt(num)));
		CurMaxHeight = ((num2 <= 0.0) ? 0f : ((float)Math.Sqrt(num2)));
		if (DebugMode)
		{
			DrawDebugInfo();
		}
	}

	protected void LimitCircleAxisMove()
	{
		if (!IsInEllipseRange(LocalOffset.Y, LocalOffset.Z, CurShortLen, CurLongLen))
		{
			if (Math.Abs(LocalOffset.Y) < 1.0)
			{
				float val = (float)Math.Abs(LocalOffset.Z);
				float num = (float)Math.Sign(LocalOffset.Z) * Math.Max(CurLongLen, val);
				double addZ = (double)num - LocalOffset.Z;
				GravityUtils.Instance.SetZnInGravityForActor(ActorComp, OffsetVector, num);
				GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TargetLocation, addZ);
				return;
			}
			double num2 = LocalOffset.Z / LocalOffset.Y;
			float curShortLen = CurShortLen;
			float curLongLen = CurLongLen;
			double d = 1.0 / ((double)(1f / (curShortLen * curShortLen)) + num2 * num2 / (double)(curLongLen * curLongLen));
			float num3 = (float)Math.Sign(LocalOffset.Y) * (float)Math.Sqrt(d);
			LocalOffset.Set(0.0, (double)num3, num2 * (double)num3);
			LocalQuat.RotateVector(LocalOffset, TmpVector);
			TmpVector.Subtraction(OffsetVector, TmpVector1);
			OffsetVector.DeepCopy(TmpVector);
			TargetLocation.AdditionEqual(TmpVector1);
		}
	}

	protected void DrawDebugInfo()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.DrawDebugArrow((UObject)(object)ActorComp?.Owner, SplineLocation.ToUeVectorOld(), TargetLocation.ToUeVectorOld(), 10f, new FLinearColor(0f, 0f, 1f, 1f), 1f, 5f);
		LocalQuat.GetRightVector(TmpVector);
		TmpVector.MultiplyEqual((double)CurShortLen);
		TmpVector.AdditionEqual(SplineLocation);
		UKismetSystemLibrary.DrawDebugArrow((UObject)(object)ActorComp?.Owner, SplineLocation.ToUeVectorOld(), TmpVector.ToUeVectorOld(), 10f, new FLinearColor(1f, 0f, 0f, 1f), 1f, 5f);
		LocalQuat.GetUpVector(TmpVector);
		TmpVector.MultiplyEqual((double)CurLongLen);
		TmpVector.AdditionEqual(SplineLocation);
		UKismetSystemLibrary.DrawDebugArrow((UObject)(object)ActorComp?.Owner, SplineLocation.ToUeVectorOld(), TmpVector.ToUeVectorOld(), 10f, new FLinearColor(0f, 1f, 0f, 1f), 1f, 5f);
	}

	protected bool IsInEllipseRange(double x, double y, double a, double b)
	{
		if (MathUtils.Instance.IsNearlyZero(a, (double?)null) || MathUtils.Instance.IsNearlyZero(b, (double?)null))
		{
			return false;
		}
		return x * x / (a * a) + y * y / (b * b) <= 1.0;
	}

	protected override void PositionAdjustCommon(float timeKey, float deltaSeconds)
	{
		TargetLocation.DeepCopy(ActorComp.ActorLocationProxy);
		if (!CheckAndLimitOnlyForwardMove() && LastSplineDirection.Normalize(9.99999993922529E-09))
		{
			CommonVelocityAdjusted();
		}
		LimitMaxMove();
		MoveToTargetLocation(deltaSeconds);
	}

	protected override void MoveToTargetLocation(float deltaSeconds)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (!(Vector.DistSquared(ActorComp.ActorLocationProxy, TargetLocation) <= 1E-08))
		{
			if (MoveComp == null)
			{
				ActorComp.SetActorLocation(TargetLocation.ToUeVector(false), "样条移动", sweep: false);
				return;
			}
			TargetLocation.Subtraction(ActorComp.ActorLocationProxy, OffsetVector);
			MoveComp.MoveCharacter(OffsetVector, deltaSeconds);
		}
	}

	private void CommonVelocityAdjusted()
	{
		if (CharActorComp != null)
		{
			TmpVector.DeepCopy(CharActorComp.ActorVelocityProxy);
			Quat.FindBetween(LastSplineDirection, SplineDirection, TmpQuat);
			TmpQuat.RotateVector(TmpVector, TmpVector);
			CharActorComp.SetActorVelocity(TmpVector);
		}
	}

	private void AdjustTargetLocationRacingTrack()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)CurrentSplineMoveParamsInternal.Type == 1 && LastSplineDirection.Normalize(9.99999993922529E-09))
		{
			TargetLocation.Subtraction(LastSplineLocation, OffsetVector);
			OffsetVector.Z = 0.0;
			LastSplineDirection.Multiply(OffsetVector.DotProduct(LastSplineDirection), TmpVector);
			OffsetVector.SubtractionEqual(TmpVector);
			TmpQuat.RotateVector(OffsetVector, TmpVector);
			double z = TargetLocation.Z;
			SplineLocation.Addition(TmpVector, TargetLocation);
			TargetLocation.Z = z;
		}
	}

	private void RacingLeftRight(float deltaSeconds)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (CharActorComp != null && (int)CurrentSplineMoveParamsInternal.Type == 1)
		{
			Vector inputDirectProxy = CharActorComp.InputDirectProxy;
			TmpVector.X = 0.0 - SplineDirection.Y;
			TmpVector.Y = SplineDirection.X;
			TmpVector.Z = 0.0;
			double num = TmpVector.DotProduct(inputDirectProxy);
			if (num < (double)(0f - CurrentSplineMoveParamsInternal.InputLimitSin))
			{
				num = 0f - CurrentSplineMoveParamsInternal.InputLimitSin;
			}
			else if (num > (double)CurrentSplineMoveParamsInternal.InputLimitSin)
			{
				num = CurrentSplineMoveParamsInternal.InputLimitSin;
			}
			double num2 = (double)MoveComp.CharacterMovement.MaxWalkSpeed * num;
			float maxAcceleration = MoveComp.CharacterMovement.MaxAcceleration;
			double num3 = num2 - (double)LastRightSpeed;
			float num4 = maxAcceleration * deltaSeconds;
			float num5;
			if (Math.Abs(num3) > (double)num4)
			{
				num5 = ((!(num3 * (double)LastRightSpeed < 0.0)) ? LastRightSpeed : (LastRightSpeed * (float)Math.Pow(0.9599999785423279, deltaSeconds * 60f)));
				num5 += (float)Math.Sign(num3) * num4;
			}
			else
			{
				num5 = (float)num2;
			}
			TmpVector.MultiplyEqual((double)((LastRightSpeed + num5) / 2f * deltaSeconds));
			TargetLocation.AdditionEqual(TmpVector);
			LastRightSpeed = num5;
		}
	}

	protected override void InputAdjust()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (CharActorComp != null && (int)CurrentSplineMoveType != 3)
		{
			CharacterUnifiedStateComponent? unifiedComp = UnifiedComp;
			if (unifiedComp != null && unifiedComp.PositionState == ECharPositionState.Climb)
			{
				InputAdjustClimbState();
			}
			else
			{
				InputAdjustWithSplineType(CharActorComp.InputDirectProxy);
			}
		}
	}

	private void InputAdjustClimbState()
	{
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		Vector inputDirectProxy = CharActorComp.InputDirectProxy;
		SplineMoveParams? currentSplineMoveParams = CurrentSplineMoveParams;
		if (currentSplineMoveParams != null && currentSplineMoveParams.IsAdaptiveClimbInput)
		{
			TmpVector.Z = inputDirectProxy.X;
			TmpVector.Y = inputDirectProxy.Y;
			TmpVector.X = 0.0;
			CameraModel.Instance.MainModel.CameraRotator.Quaternion(TmpQuat);
			TmpQuat.RotateVector(TmpVector, TmpVector);
			ActorComp.ActorQuatProxy.UnRotateVector(TmpVector, TmpVector);
			if (MathUtils.Instance.IsNearlyZero(TmpVector.Y, (double?)null) && MathUtils.Instance.IsNearlyZero(TmpVector.Z, (double?)null))
			{
				CharActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(TmpVector), clearGravityDirect: false, EInputDirectSpace.Relative);
				return;
			}
			double num = Math.Atan2(TmpVector.X, TmpVector.Z) * 57.295780181884766;
			if (num > -30.0 && num < 150.0)
			{
				CharActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(Vector.ForwardVectorProxy), clearGravityDirect: false, EInputDirectSpace.Relative);
			}
			else
			{
				CharActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(Vector.BackwardVectorProxy), clearGravityDirect: false, EInputDirectSpace.Relative);
			}
		}
		else
		{
			CameraModel.Instance.MainModel.CameraRotator.Quaternion(TmpQuat);
			TmpQuat.RotateVector(inputDirectProxy, TmpVector);
			CharActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(TmpVector));
			InputAdjustWithSplineType(inputDirectProxy);
			ActorComp.ActorQuatProxy.Inverse(TmpQuat);
			TmpQuat.RotateVector(inputDirectProxy, TmpVector);
			TmpVector.Z = 0.0;
			CharActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(TmpVector), clearGravityDirect: false, EInputDirectSpace.Relative);
		}
	}

	private void InputAdjustWithSplineType(Vector inputDirect)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected I4, but got Unknown
		ESplineMovePattern type = CurrentSplineMoveParamsInternal.Type;
		switch ((int)type)
		{
		case 1:
			InputAdjustRacingTrack(inputDirect);
			break;
		case 0:
			InputAdjustPathLine(inputDirect);
			break;
		case 2:
			InputAdjustSlideTrack(inputDirect);
			break;
		}
	}

	private void InputAdjustSlideTrack(Vector inputDirect)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		SplineMoveParams currentSplineMoveParamsInternal = CurrentSplineMoveParamsInternal;
		SplineQuat.Inverse(TmpQuat);
		ActorComp.ActorLocationProxy.Subtraction(SplineLocation, TmpVector);
		TmpQuat.RotateVector(TmpVector, TmpVector);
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
		MinTurnAngle = num;
		MaxTurnAngle = num2;
		if (inputDirect.IsNearlyZero(9.999999747378752E-05))
		{
			SplineQuat.RotateVector(Vector.ForwardVectorProxy, TmpVector);
			CharActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(TmpVector));
			CharActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TmpVector), clearGravityDirect: true);
			return;
		}
		CameraModel.Instance.MainModel.CameraRotator.Quaternion(TmpQuat);
		TmpQuat.RotateVector(Vector.ForwardVectorProxy, TmpVector);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TmpVector);
		if (TmpVector.IsNearlyZero(9.999999747378752E-05))
		{
			TmpQuat.RotateVector(Vector.UpVectorProxy, TmpVector);
		}
		ActorComp.ActorGravityDirectProxy.UnaryNegation(TmpVector1);
		MathUtils.Instance.LookRotationUpFirst(TmpVector, TmpVector1, (object)TmpQuat);
		TmpQuat.Inverse(TmpQuat);
		TmpQuat.RotateVector(inputDirect, TmpVector);
		double num3 = TmpVector.HeadingAngle() * 57.295780181884766;
		float num4 = (float)(MathUtils.Instance.Clamp(num3, (double)num, (double)num2) * 0.01745329238474369);
		TmpVector.Set((double)(float)Math.Cos(num4), (double)(float)Math.Sin(num4), 0.0);
		SplineQuat.RotateVector(TmpVector, TmpVector);
		CharActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(TmpVector));
		CharActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TmpVector), clearGravityDirect: true);
	}

	private void InputAdjustPathLine(Vector inputDirect)
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		SplineMoveParams currentSplineMoveParamsInternal = CurrentSplineMoveParamsInternal;
		CharacterInputComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
		if (!currentSplineMoveParamsInternal.OnlyForward || component == null || !component.TryGetManualWorldMoveDirection(PathLineInputDirection))
		{
			PathLineInputDirection.DeepCopy(inputDirect);
		}
		if (inputDirect.IsNearlyZero(9.999999747378752E-05))
		{
			InputAdjustPathLineFacing(currentSplineMoveParamsInternal);
			return;
		}
		if (PathLineInputDirection.IsNearlyZero(9.999999747378752E-05))
		{
			CharActorComp.ClearInput(onlyMove: true);
			InputAdjustPathLineFacing(currentSplineMoveParamsInternal);
			return;
		}
		double num = PathLineInputDirection.DotProduct(SplineDirection);
		float num2;
		if (currentSplineMoveParamsInternal.OnlyForward)
		{
			if (num < 0.7070000171661377)
			{
				CharActorComp.ClearInput(onlyMove: true);
				InputAdjustPathLineFacing(currentSplineMoveParamsInternal);
				return;
			}
			num2 = 1f;
		}
		else
		{
			if (Math.Abs(num) < 0.7070000171661377)
			{
				CharActorComp.ClearInput(onlyMove: true);
				InputAdjustPathLineFacing(currentSplineMoveParamsInternal);
				return;
			}
			num2 = Math.Sign(num);
		}
		SplineDirection.Multiply((double)(num2 * 500f), TmpVector);
		TmpVector.AdditionEqual(SplineLocation);
		TmpVector.SubtractionEqual(TargetLocation);
		TmpVector.Z = 0.0;
		TmpVector.Normalize(9.99999993922529E-09);
		CharActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(TmpVector));
		CharActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TmpVector), clearGravityDirect: true);
		InputAdjustPathLineFacing(currentSplineMoveParamsInternal);
	}

	private void InputAdjustPathLineFacing(SplineMoveParams @params)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		Nullable adjustFacingType = @params.AdjustFacingType;
		if (!adjustFacingType.HasValue)
		{
			return;
		}
		EPathLineFacingType valueOrDefault = adjustFacingType.GetValueOrDefault();
		if ((int)valueOrDefault != 0)
		{
			if ((int)valueOrDefault == 1)
			{
				TmpVector.Set((double)(float)Math.Cos((float)Math.PI / 180f * @params.AdjustFacingLimit), (double)(float)Math.Sin((float)Math.PI / 180f * @params.AdjustFacingLimit), 0.0);
				CharActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TmpVector), clearGravityDirect: true);
			}
		}
		else if (Math.Abs(SplineDirection.DotProduct(MoveComp.GravityUp)) < 0.9999)
		{
			MathUtils.Instance.LookRotationUpFirst(SplineDirection, MoveComp.GravityUp, (object)TmpQuat);
			TmpVector1.Set((double)(float)Math.Cos((float)Math.PI / 180f * @params.AdjustFacingLimit), (double)(float)Math.Sin((float)Math.PI / 180f * @params.AdjustFacingLimit), 0.0);
			TmpQuat.RotateVector(TmpVector1, TmpVector);
			CharActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TmpVector), clearGravityDirect: true);
		}
	}

	private void InputAdjustRacingTrack(Vector inputDirect)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		SplineMoveParams currentSplineMoveParamsInternal = CurrentSplineMoveParamsInternal;
		CharActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)SplineDirection), clearGravityDirect: true);
		if (inputDirect.IsNearlyZero(9.999999747378752E-05))
		{
			LastForward = true;
			CharActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(SplineDirection));
			return;
		}
		double num = SplineDirection.DotProduct(inputDirect);
		if (currentSplineMoveParamsInternal.OnlyForward || num > (double)(LastForward ? (-0.5f) : 0.5f))
		{
			LastForward = true;
			CharActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(SplineDirection));
		}
		else
		{
			LastForward = false;
			SplineDirection.UnaryNegation(TmpVector);
			CharActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(TmpVector));
		}
	}

	protected double NormalizeAngle(double angle)
	{
		double num = angle % 360.0;
		if (num < 0.0)
		{
			num += 360.0;
		}
		return num;
	}

	protected bool InAngleRange(double angle, double minAngle, double maxAngle)
	{
		double num = NormalizeAngle(maxAngle - minAngle);
		return NormalizeAngle(angle - minAngle) < num;
	}

	protected double ClampAngle(double angle, double minAngle, double maxAngle)
	{
		if (InAngleRange(angle, minAngle, maxAngle))
		{
			return MathUtils.Instance.WrapAngle(angle);
		}
		float num = (float)Math.Abs(MathUtils.Instance.WrapAngle(angle - minAngle));
		float num2 = (float)Math.Abs(MathUtils.Instance.WrapAngle(angle - maxAngle));
		if (!(num < num2))
		{
			return MathUtils.Instance.WrapAngle(maxAngle);
		}
		return MathUtils.Instance.WrapAngle(minAngle);
	}

	protected double LerpAngle(double angleA, double angleB, double alpha)
	{
		return MathUtils.Instance.WrapAngle(angleA + MathUtils.Instance.WrapAngle(angleB - angleA) * alpha);
	}

	public override void StartSplineMoveInternal(SplineMoveParams config)
	{
		int id = config.Id;
		if (DisableKey.HasValue)
		{
			((EntityComponent)this).Enable((int?)DisableKey.Value, "SplineMoveComponent.StartSplineMoveInternal");
			DisableKey = null;
			OnSplineMoveEnable(id, config);
		}
		AddSplineMoveParams(id, config);
		SelectNextSplineMove();
		LastRightSpeed = 0f;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Spline Id", id);
		buffer[1] = ("Actor", ActorComp.Owner);
		buffer[2] = ("StackCount", SplineStack.Count);
		instance.Info((ELogModule)83, (ELogAuthor)6, "StartSplineMove", (ReadOnlySpan<(string, object)>)buffer);
	}

	public override bool IsPlannerMove()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)CurrentSplineMoveType == 3)
		{
			return false;
		}
		return true;
	}

	protected void ApplySplineMoveDaConfig(SplineMoveParams config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)config.Type == 0)
		{
			ApplySplineMoveDaConfigInternal(apply: true, config);
		}
	}

	protected void ResetSplineMoveDaConfig()
	{
		ApplySplineMoveDaConfigInternal(apply: false);
	}

	private void ApplySplineMoveDaConfigInternal(bool apply, SplineMoveParams? config = null)
	{
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (apply)
		{
			BP_SplineMoveConfig_C bP_SplineMoveConfig_C = null;
			if (!string.IsNullOrEmpty(config?.ConfigDaPath))
			{
				bP_SplineMoveConfig_C = ResourceSystem.Instance.Load<BP_SplineMoveConfig_C>(config.ConfigDaPath, "js_undefined");
			}
			if (bP_SplineMoveConfig_C == null)
			{
				bP_SplineMoveConfig_C = SplineMoveConfig;
			}
			MoveComp?.SetTurnRate(bP_SplineMoveConfig_C.TurnRate);
			MoveComp?.SetAirControl(bP_SplineMoveConfig_C.AirControl);
			MoveComp?.SetOverrideMaxFallingSpeed(bP_SplineMoveConfig_C.MaxFlySpeed);
			TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.超级跳跃"]);
			AttributeComp?.SetBaseValue((EAttributeType)134, 10000f * bP_SplineMoveConfig_C.JumpHeightRate);
			UAnimInstance val = AnimComp?.MainAnimInstance;
			if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)val, CharacterNameDefines.Instance.ABP_BASEROLE))
			{
				(val as ABP_BaseRole_C)?.设置跳跃速率(bP_SplineMoveConfig_C.JumpTimeScale);
			}
		}
		else
		{
			MoveComp?.ResetTurnRate();
			MoveComp?.ResetAirControl();
			MoveComp?.ResetOverrideMaxFallingSpeed();
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.超级跳跃"]);
			AttributeComp?.SetBaseValue((EAttributeType)134, 10000f);
			UAnimInstance val2 = AnimComp?.MainAnimInstance;
			if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)val2, CharacterNameDefines.Instance.ABP_BASEROLE))
			{
				(val2 as ABP_BaseRole_C)?.设置跳跃速率(1f);
			}
		}
	}

	protected override void OnSplineMoveEnable(int id, SplineMoveParams config)
	{
		base.OnSplineMoveEnable(id, config);
		ApplySplineMoveDaConfig(config);
	}

	protected override void OnSplineMoveDisable()
	{
		base.OnSplineMoveDisable();
		ResetSplineMoveDaConfig();
	}

	protected override void OnSelectNextSplineMoveEnd()
	{
		if (!InheritThisFrame)
		{
			CharActorComp?.ClearInput();
			RefreshTurnAngleLimit();
		}
		((EntityComponent)this).Entity.GetComponent<RoleGaitComponent>()?.SetDisableStopAnim(CurrentSplineMoveParams?.IsDisableStopAnim ?? false);
		((EntityComponent)this).Entity.GetComponent<CharacterClimbComponent>()?.SetIsAllowEarlyExitClimb(CurrentSplineMoveParams?.IsAllowEarlyExitClimb ?? false);
		base.OnSelectNextSplineMoveEnd();
	}

	private void RefreshTurnAngleLimit()
	{
		if (CurrentSplineMoveParamsInternal != null)
		{
			MinTurnAngle = 0f - CurrentSplineMoveParamsInternal.InputLimitAngle;
			MaxTurnAngle = CurrentSplineMoveParamsInternal.InputLimitAngle;
		}
	}

	private void OnStateInherit(Entity oldEntity, bool notInheritMoveAndAnim)
	{
		CharacterSplineMoveComponent component = oldEntity.GetComponent<CharacterSplineMoveComponent>();
		if (component == null || !((EntityComponent)component).Active)
		{
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("LastEntity", ((ObjectBase)oldEntity).Id);
		buffer[1] = ("CurEntity", ((ObjectBase)((EntityComponent)this).Entity).Id);
		instance.Info((ELogModule)83, (ELogAuthor)51, "[CharacterSplineMoveComp] 轨道模式继承", (ReadOnlySpan<(string, object)>)buffer);
		InheritThisFrame = true;
		foreach (int item in component.SplineStack)
		{
			SplineMoveParams splineMoveParams = component.SplineMoveParamsMap[item];
			if (splineMoveParams.AllowInherit)
			{
				InheritStartSplineMove(splineMoveParams);
			}
		}
		LastTimeKey = component.LastTimeKey;
		LastSplineLocation.DeepCopy(component.LastSplineLocation);
		LastSplineDirection.DeepCopy(component.LastSplineDirection);
		LastLocation.DeepCopy(component.LastLocation);
		LastRightSpeed = component.LastRightSpeed;
		LastForward = component.LastForward;
		foreach (int item2 in component.SplineStack)
		{
			if (component.SplineMoveParamsMap[item2].AllowInherit)
			{
				component.EndSplineMove(item2);
			}
		}
		InheritThisFrame = false;
	}

	public static void CreateStaticDefaultValue()
	{
		SplineMoveConfigInternal = null;
	}

	public static void ResetStaticDefaultValue()
	{
		SplineMoveConfigInternal = null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterSplineMoveComponent characterSplineMoveComponent = (CharacterSplineMoveComponent)(object)componentTemplate;
		if (characterSplineMoveComponent.CharActorComp == null)
		{
			CharActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CharActorComp), "CharActorComp"))
		{
			return false;
		}
		if (characterSplineMoveComponent.UnifiedComp == null)
		{
			UnifiedComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedComp), "UnifiedComp"))
		{
			return false;
		}
		if (characterSplineMoveComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterSplineMoveComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (characterSplineMoveComponent.AttributeComp == null)
		{
			AttributeComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeComp), "AttributeComp"))
		{
			return false;
		}
		if (characterSplineMoveComponent.PathLineInputDirection != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PathLineInputDirection), "PathLineInputDirection"))
		{
			return false;
		}
		LastRightSpeed = characterSplineMoveComponent.LastRightSpeed;
		LastForward = characterSplineMoveComponent.LastForward;
		MinTurnAngle = characterSplineMoveComponent.MinTurnAngle;
		MaxTurnAngle = characterSplineMoveComponent.MaxTurnAngle;
		CurMaxWidth = characterSplineMoveComponent.CurMaxWidth;
		CurMaxHeight = characterSplineMoveComponent.CurMaxHeight;
		CurLongLen = characterSplineMoveComponent.CurLongLen;
		CurShortLen = characterSplineMoveComponent.CurShortLen;
		if (characterSplineMoveComponent.LocalOffset == null)
		{
			LocalOffset = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LocalOffset), "LocalOffset"))
		{
			return false;
		}
		if (characterSplineMoveComponent.LocalQuat == null)
		{
			LocalQuat = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LocalQuat), "LocalQuat"))
		{
			return false;
		}
		DebugMode = characterSplineMoveComponent.DebugMode;
		return true;
	}
}
