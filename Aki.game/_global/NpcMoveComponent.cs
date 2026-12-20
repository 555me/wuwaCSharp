using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

public class NpcMoveComponent : BaseMoveComponent, IStaticVariableResetter
{
	private const int MIN_MOVE_SPEED = 20;

	private const int MAX_IN_WATER_SPEED = 800;

	private const float BASE_MOVE_INHERIT_TIME = 1.5f;

	private const float VEHICLE_SHARED_TURN_SPEED_RATIO = 0.5f;

	private const float VEHICLE_TURN_EPSILON = 1E-06f;

	private const float VEHICLE_TURN_COMPLETE_TOLERANCE = 0.1f;

	private const float VEHICLE_DEBUG_ACTOR_ARROW_LENGTH = 200f;

	private const float VEHICLE_DEBUG_VISUAL_ARROW_LENGTH = 250f;

	private const float VEHICLE_DEBUG_TARGET_ARROW_LENGTH = 300f;

	private const float VEHICLE_DEBUG_ARROW_SIZE = 35f;

	private const float VEHICLE_DEBUG_ARROW_DURATION = 0f;

	private const float VEHICLE_DEBUG_ARROW_THICKNESS = 4f;

	private static readonly FLinearColor VEHICLE_DEBUG_ACTOR_COLOR;

	private static readonly FLinearColor VEHICLE_DEBUG_VISUAL_COLOR;

	private static readonly FLinearColor VEHICLE_DEBUG_TARGET_COLOR;

	private const int PER_TEN_THOUSAND = 10000;

	private const string ACC_LERP_CURVE_PATH = "/Game/Aki/Character/Role/Common/Data/Curves/CT_MoveFAcceleration.CT_MoveFAcceleration";

	private const string BASE_MOVE_INHERIT_CURVE_PATH = "/Game/Aki/Character/BaseCharacter/Curves/CURVE_HorizontalVelocity.CURVE_HorizontalVelocity";

	protected readonly List<ITagTask> CanResponseInputTasks = new List<ITagTask>();

	protected float CachedDeltaYaw;

	protected bool IsTurningInternal;

	public static bool DebugRotation;

	protected int AirInertiaHandler;

	private float VehicleAnimationYaw;

	private readonly Rotator VehicleTargetRotation = Rotator.Create();

	private readonly Rotator VehicleActorStepRotation = Rotator.Create();

	private readonly Vector VehicleActorTurnDirection = Vector.Create();

	private float VehicleActorTurnStep;

	private float VehicleNextAnimationYaw;

	private readonly Vector VehicleDebugDirection = Vector.Create();

	private readonly Vector VehicleDebugArrowEnd = Vector.Create();

	private readonly Rotator VehicleDebugAnimationRotation = Rotator.Create();

	public override Type[] Dependencies => new Type[1] { typeof(CharacterActorComponent) };

	public bool IsTurning
	{
		get
		{
			return IsTurningInternal;
		}
		set
		{
			if (IsTurningInternal != value)
			{
				IsTurningInternal = value;
				if (value)
				{
					EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharTurnBegin);
				}
				else
				{
					EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharTurnEnd);
				}
			}
		}
	}

	public bool EnableAdditiveTurn
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			NpcVehiclePerformComponent component = ((EntityComponent)this).Entity.GetComponent<NpcVehiclePerformComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				return (int)component.VehicleType == 9;
			}
			return false;
		}
	}

	public float TurnYawRate
	{
		get
		{
			float maxOffset = CurrentMovementRotationSetting.GetMaxOffset();
			if (maxOffset <= 1E-06f)
			{
				return 0f;
			}
			return MathUtils.Instance.Clamp(VehicleAnimationYaw / maxOffset, -1f, 1f);
		}
	}

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	static NpcMoveComponent()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		VEHICLE_DEBUG_ACTOR_COLOR = new FLinearColor(1f, 0f, 0f, 1f);
		VEHICLE_DEBUG_VISUAL_COLOR = new FLinearColor(1f, 1f, 0f, 1f);
		VEHICLE_DEBUG_TARGET_COLOR = new FLinearColor(0f, 1f, 0f, 1f);
		DebugRotation = false;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public override void SetMaxSpeed(float newSpeed)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (OverrideMaxSpeed > 0f)
		{
			newSpeed = OverrideMaxSpeed;
		}
		float num = 10000f;
		if (num <= 0f)
		{
			num = 10000f;
		}
		num /= 10000f;
		float num2 = newSpeed * num;
		if (CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)5))
		{
			CharacterMovement.MaxFlySpeed = num2;
		}
		else
		{
			CharacterMovement.MaxWalkSpeed = num2;
		}
	}

	protected override bool OnClear()
	{
		ResetVehicleFacing();
		base.OnClear();
		if (JumpDelayTimer != null)
		{
			TimerSystem.Instance.Remove(JumpDelayTimer);
		}
		MoveController?.Dispose();
		return true;
	}

	protected override bool OnInit()
	{
		return base.OnInit();
	}

	protected override bool OnStart()
	{
		AccelerationLerpCurve = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/Character/Role/Common/Data/Curves/CT_MoveFAcceleration.CT_MoveFAcceleration");
		if (AccelerationLerpCurve == null || !((UnrealObject)AccelerationLerpCurve).IsValid())
		{
			PreloadModelNew.Instance.CommonAssetElement.PrintDebugInfo();
		}
		AccelerationChangeMoveState = ECharMoveState.Other;
		CharacterActorComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		if (!((EntityComponent)component).Valid)
		{
			return false;
		}
		IsHidden = false;
		ActorComp = component;
		CharacterMovement = ((ACharacter)component.Actor).CharacterMovement;
		CharacterMovement.GravityScale = 2f;
		CharacterMovement.bRotationFollowBaseMovement = true;
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		UnifiedStateComponent = ((EntityComponent)this).Entity.GetComponent<BaseUnifiedStateComponent>();
		CapsuleOffset = Vector.Create(0.0, 0.0, (double)(ActorComp.Radius - ActorComp.HalfHeight));
		InitCreatureProperty();
		MovementData = DataTableUtil.GetDataTableRow<SMovementSetting_State>(ActorComp.Actor.DtBaseMovementSetting, ((object)CharacterNameDefines.Instance.NORMAL/*cast due to constrained. prefix*/).ToString());
		UCharacterMovementComponent? characterMovement = CharacterMovement;
		if (characterMovement != null)
		{
			characterMovement.SetWalkableFloorAngle(MovementData.WalkableFloorAngle);
		}
		if (ActorComp.Actor.DtBaseMovementSetting == null || (UnrealScriptStructProxy)(object)MovementData == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)58, "以下BP_{Character}没有在蓝图中配置Dt_BaseMovementSetting找对应的蓝图负责人处理", new ReadOnlySpan<(string, object)>(("Character", (object)((UnrealUObject)ActorComp.Actor).GetName())));
		}
		EventSystem.Instance.AddWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnMoveStateChange);
		EventSystem.Instance.AddWithTarget<ECharDirectionState, ECharDirectionState>(((EntityComponent)this).Entity, EEventName.CharOnDirectionStateChanged, OnDirectionStateChange);
		EventSystem.Instance.AddWithTarget<ECharPositionState, ECharPositionState>(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, OnPositionStateChange);
		IsStopInternal = false;
		InitBaseState();
		InitTraceInfo();
		return true;
	}

	protected override bool OnEnd()
	{
		ResetVehicleFacing();
		EventSystem.Instance.RemoveWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnMoveStateChange);
		EventSystem.Instance.RemoveWithTarget<ECharDirectionState, ECharDirectionState>(((EntityComponent)this).Entity, EEventName.CharOnDirectionStateChanged, OnDirectionStateChange);
		EventSystem.Instance.RemoveWithTarget<ECharPositionState, ECharPositionState>(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, OnPositionStateChange);
		foreach (ITagTask canResponseInputTask in CanResponseInputTasks)
		{
			canResponseInputTask.EndTask();
		}
		CanResponseInputTasks.Clear();
		IsHidden = false;
		return true;
	}

	protected override void OnPositionStateChanged(ECharPositionState oldPositionState, ECharPositionState newPositionState)
	{
		if (oldPositionState == ECharPositionState.Air)
		{
			IsFallingIntoWater = false;
			StopAddMove(AirInertiaHandler);
			AirInertiaHandler = 0;
		}
		switch (newPositionState)
		{
		case ECharPositionState.Water:
		{
			VelocityVector.FromUeVector(ActorComp.ActorVelocityProxy);
			double num = VelocityVector.Size();
			if (num > 800.0)
			{
				VelocityVector.MultiplyEqual(800.0 / num);
				ActorComp?.SetActorVelocity(VelocityVector);
			}
			break;
		}
		case ECharPositionState.Air:
			if (HasBaseMovement && !((ACharacter)ActorComp.Actor).BasedMovement.bRelativeRotation && DeltaBaseMovementSpeed.HasValue)
			{
				AirInertiaHandler = SetAddMoveWorld(DeltaBaseMovementSpeed, 1.5f, BaseMoveComponent.BaseMoveInheritCurve, AirInertiaHandler, null);
			}
			break;
		case ECharPositionState.Ground:
		case ECharPositionState.Climb:
			break;
		}
	}

	protected override void OnActivate()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		OnMoveStateChange(ECharMoveState.Stand, ECharMoveState.Run);
		OnPositionStateChanged(ECharPositionState.Air, ECharPositionState.Ground);
		if (CharacterMovement.MovementMode != CharacterMovement.DefaultLandMovementMode)
		{
			bool flag = (int)WorldModel.Instance.CurEnvironmentInfo.GlobalCaveMode == 1;
			if (((EntityComponent)this).Entity.IsEncloseSpace & flag)
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)0,
					Context = "[NpcMoveComponent.OnActivate:人在山洞外,实体在山洞里的情况，将movementMode设成none防止掉落]"
				});
			}
			else
			{
				ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = TEnumAsByte<EMovementMode>.op_Implicit(CharacterMovement.DefaultLandMovementMode),
					Context = "[NpcMoveComponent.OnActivate]"
				});
			}
		}
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		object obj;
		if (component == null)
		{
			obj = null;
		}
		else
		{
			CharacterMoveToPointConfig? pbMoveToPointConfig = component.PbMoveToPointConfig;
			obj = ((pbMoveToPointConfig != null) ? pbMoveToPointConfig.TargetPos : null);
		}
		if (obj != null)
		{
			LevelGeneralNetworks.HandleRecvCharacterMoveToPoint(((EntityComponent)this).Entity, component.PbMoveToPointConfig);
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		base.OnTick(delta);
		if (ActorComp == null)
		{
			return;
		}
		DeltaTimeSeconds = delta * 0.001f;
		MoveController?.UpdateMove(DeltaTimeSeconds);
		if (SpeedLockFrame > 0)
		{
			SpeedLockFrame--;
		}
		if (IsJump)
		{
			JumpFrameCount--;
		}
		LerpMaxAcceleration();
		UpdateBaseMovement();
		if (IsSpecialMove)
		{
			return;
		}
		if (IsStopInternal)
		{
			Speed = 0f;
		}
		else
		{
			Speed = (float)ActorComp.ActorVelocityProxy.Size2D();
		}
		IsMoving = Speed > 20f;
		if (!ActorComp.IsMoveAutonomousProxy)
		{
			if (CanResponseInput())
			{
				SetInfoVar();
				UpdateFacing();
				CacheVar();
			}
			else
			{
				HasMoveInput = false;
			}
			return;
		}
		UpdateMovementInput(ActorComp.InputDirect);
		int num;
		if (((EntityComponent)this).Entity.GetTickInterval() > 1)
		{
			CharacterAnimationComponent? animComp = AnimComp;
			if (animComp != null && ((EntityComponent)animComp).Valid)
			{
				num = (ActorComp.Owner.WasRecentlyRenderedOnScreen(0.2f) ? 1 : 0);
				goto IL_0130;
			}
		}
		num = 0;
		goto IL_0130;
		IL_0130:
		Nullable val = null;
		if (num != 0)
		{
			val = AnimComp.GetMeshTransform();
		}
		bool flag = false;
		if (CanResponseInput())
		{
			SetInfoVar();
			float pitch = ActorComp.ActorRotationProxy.Pitch;
			UpdateFacing();
			flag |= pitch != ActorComp.ActorRotationProxy.Pitch;
			CacheVar();
		}
		else
		{
			HasMoveInput = false;
		}
		if (((uint)num & (flag ? 1u : 0u)) != 0)
		{
			AnimComp.SetModelBuffer(val.Value, delta * CharacterModel.Instance.InverseSelfCenteredTimeDilation);
		}
		OnTickGravityScale();
		if (HasBaseMovement)
		{
			DeltaBaseMovementQuat.RotateVector(ActorComp.InputFacingProxy, TmpVector);
			ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TmpVector), clearGravityDirect: true);
		}
		if (SundryModel.Instance.SceneCheckOn)
		{
			PrintAnimInstanceMovementInfo();
		}
	}

	protected override void InitCreatureProperty()
	{
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		CreatureProperty = component.GetEntityPropertyConfig();
		CharacterMovement.Mass = CreatureProperty.重量;
		CharacterMovement.HitPriority = CreatureProperty.碰撞优先级;
		CharacterMovement.GoThroughPriority = CreatureProperty.穿透优先级;
	}

	public override void GetAndConsumeAddMove(float deltaSeconds, Vector outVector, Rotator outRotator)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		outVector.Reset();
		outRotator.Reset();
		if (AddMoveOffset.HasValue)
		{
			Vector tmpVector = TmpVector;
			FVectorDouble value = AddMoveOffset.Value;
			tmpVector.FromUeVector(ref value);
			outVector.AdditionEqual(TmpVector);
			AddMoveOffset = null;
		}
		if (!AddMoveRotation.IsNearlyZero())
		{
			outRotator.DeepCopy(AddMoveRotation);
			AddMoveRotation.Reset();
		}
		if (VelocityAdditionMap.Count == 0)
		{
			return;
		}
		BaseMoveComponent.VelocityAdditionTotal.Reset();
		foreach (KeyValuePair<int, VelocityAddition> item in VelocityAdditionMap)
		{
			int key = item.Key;
			VelocityAddition value2 = item.Value;
			if (value2.Duration >= 0f && value2.ElapsedTime >= value2.Duration)
			{
				VelocityAdditionMap.Remove(key);
				continue;
			}
			if (value2.MovementMode != 0 && CharacterMovement.CustomMovementMode != value2.MovementMode)
			{
				VelocityAdditionMap.Remove(key);
				continue;
			}
			value2.ElapsedTime += DeltaTimeSeconds;
			Vector velocityVector = VelocityVector;
			FVectorDouble value = value2.Velocity.Value;
			velocityVector.FromUeVector(ref value);
			UCurveFloat? curveFloat = value2.CurveFloat;
			if (curveFloat != null && ((UnrealObject)curveFloat).IsValid())
			{
				VelocityVector.MultiplyEqual((double)value2.CurveFloat.GetFloatValue((value2.Duration > 0f) ? (value2.ElapsedTime / value2.Duration) : 1f));
			}
			if (value2.Duration > 0f && value2.ElapsedTime > value2.Duration)
			{
				float num = value2.ElapsedTime - value2.Duration;
				float num2 = (DeltaTimeSeconds - num) / DeltaTimeSeconds;
				VelocityVector.MultiplyEqual((double)num2);
			}
			BaseMoveComponent.VelocityAdditionTotal.AdditionEqual(VelocityVector);
		}
		BaseMoveComponent.VelocityAdditionTotal.Multiply((double)deltaSeconds, BaseMoveComponent.VelocityAdditionDestination);
		if (BaseMoveComponent.VelocityAdditionDestination.ContainsNaN())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("VelocityAdditionDestination", BaseMoveComponent.VelocityAdditionDestination);
			buffer[1] = ("VelocityAdditionTotal", BaseMoveComponent.VelocityAdditionTotal);
			buffer[2] = ("deltaTimeSeconds", deltaSeconds);
			instance.Error((ELogModule)85, (ELogAuthor)6, "VelocityAdditionDestination NaN", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			outVector.AdditionEqual(BaseMoveComponent.VelocityAdditionDestination);
		}
	}

	protected void UpdateMovementInput(FVectorDouble inputDirect)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (!CanApplyInputMovement())
		{
			return;
		}
		ECharPositionState? eCharPositionState = UnifiedStateComponent?.PositionState;
		if (eCharPositionState.HasValue)
		{
			switch (eCharPositionState.GetValueOrDefault())
			{
			case ECharPositionState.Ground:
			{
				TsBaseCharacter actor = ActorComp.Actor;
				CharacterAnimationComponent? animComp = AnimComp;
				((APawn)actor).D_AddMovementInput(inputDirect, (animComp != null && ((EntityComponent)animComp).Valid) ? AnimComp.GetWalkRunMix() : 1f, false);
				break;
			}
			case ECharPositionState.Air:
				((APawn)ActorComp.Actor).D_AddMovementInput(inputDirect, 1f, false);
				break;
			}
		}
	}

	protected void UpdateFacing()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		if (!CanUpdateMovingRotation())
		{
			return;
		}
		NpcVehiclePerformComponent component = ((EntityComponent)this).Entity.GetComponent<NpcVehiclePerformComponent>();
		if (component != null && ((EntityComponent)component).Valid && (int)component.VehicleType == 9)
		{
			UpdateVehicleFacing();
			return;
		}
		ResetVehicleFacing();
		float? overrideTurnSpeed = ActorComp.OverrideTurnSpeed;
		if (overrideTurnSpeed.HasValue && overrideTurnSpeed.GetValueOrDefault() != 0f)
		{
			SmoothCharacterRotation((IRotator)(object)ActorComp.InputRotatorProxy, ActorComp.OverrideTurnSpeed.Value, DeltaTimeSeconds, clearMeshRotationBuffer: false, "Movement.UpdateFacing");
			ActorComp.SetOverrideTurnSpeed(null);
		}
		else
		{
			UpdateGroundedRotation();
		}
	}

	private void UpdateVehicleFacing()
	{
		float maxOffset = CurrentMovementRotationSetting.GetMaxOffset();
		float? overrideTurnSpeed = ActorComp.OverrideTurnSpeed;
		if (maxOffset <= 1E-06f || DeltaTimeSeconds <= 0f)
		{
			ResetVehicleFacing();
			if (overrideTurnSpeed.HasValue && overrideTurnSpeed.GetValueOrDefault() != 0f)
			{
				SmoothCharacterRotation((IRotator)(object)ActorComp.InputRotatorProxy, overrideTurnSpeed.Value, DeltaTimeSeconds, clearMeshRotationBuffer: false, "Movement.UpdateVehicleFacing.OverrideTurnSpeed");
				ActorComp.SetOverrideTurnSpeed(null);
			}
			else
			{
				UpdateGroundedRotation();
			}
			return;
		}
		float angleOffsetFromCurrentToInput = GravityUtils.Instance.GetAngleOffsetFromCurrentToInput(ActorComp);
		float num = MathUtils.Instance.Clamp(VehicleAnimationYaw, 0f - maxOffset, maxOffset);
		float num2 = ((Math.Abs(num) <= 0.1f) ? 0f : num);
		float num3 = (HasMoveInput ? MathUtils.Instance.WrapAngle(angleOffsetFromCurrentToInput - num2) : 0f);
		float num4 = ((Math.Abs(num3) <= 0.1f) ? 0f : num3);
		float num5 = (HasMoveInput ? angleOffsetFromCurrentToInput : num2);
		float num6 = ((Math.Abs(num5) <= 0.1f) ? 0f : num5);
		float speed = CurrentMovementRotationSetting.GetSpeed(Math.Abs(num4));
		float speed2 = CurrentMovementRotationSetting.GetSpeed(Math.Abs(num6));
		if (overrideTurnSpeed.HasValue && overrideTurnSpeed.GetValueOrDefault() != 0f)
		{
			speed = overrideTurnSpeed.Value;
			speed2 = overrideTurnSpeed.Value;
		}
		float visualMaximumTurnStep = Math.Max(0f, SpeedScaled(speed) * DeltaTimeSeconds * TurnRate);
		float actorMaximumTurnStep = Math.Max(0f, SpeedScaled(speed2) * DeltaTimeSeconds * TurnRate);
		CalculateVehicleTurnSteps(num2, num6, num4, visualMaximumTurnStep, actorMaximumTurnStep, maxOffset, !HasMoveInput || num4 == 0f);
		float vehicleActorTurnStep = VehicleActorTurnStep;
		float vehicleNextAnimationYaw = VehicleNextAnimationYaw;
		if (Math.Abs(vehicleActorTurnStep) > 1E-06f)
		{
			VehicleActorTurnDirection.DeepCopy(ActorComp.ActorForwardProxy);
			VehicleActorStepRotation.Set(0f, vehicleActorTurnStep, 0f);
			GravityUtils.Instance.RotateDirectInGravityForActor(ActorComp, VehicleActorStepRotation, VehicleActorTurnDirection);
			MathUtils.Instance.LookRotationUpFirst(VehicleActorTurnDirection, GravityUp, (object)VehicleTargetRotation);
			float speed3 = Math.Abs(vehicleActorTurnStep) / DeltaTimeSeconds / TurnRate;
			SmoothCharacterRotation((IRotator)(object)VehicleTargetRotation, speed3, DeltaTimeSeconds, clearMeshRotationBuffer: false, "Movement.UpdateVehicleFacing", influenceByTimeDilation: false);
		}
		VehicleAnimationYaw = ((Math.Abs(vehicleNextAnimationYaw) <= 0.1f) ? 0f : vehicleNextAnimationYaw);
		if (overrideTurnSpeed.HasValue && overrideTurnSpeed.GetValueOrDefault() != 0f)
		{
			ActorComp.SetOverrideTurnSpeed(null);
		}
		if (DebugRotation)
		{
			DebugVehicleFacing(VehicleAnimationYaw);
		}
	}

	private void CalculateVehicleTurnSteps(float currentAnimationYaw, float actorControlRemainingYaw, float visualRemainingYaw, float visualMaximumTurnStep, float actorMaximumTurnStep, float maximumAnimationYaw, bool shouldUseFullActorTurnStep)
	{
		float num = Math.Min(actorMaximumTurnStep, Math.Abs(actorControlRemainingYaw));
		float num2 = MathUtils.Instance.Clamp(visualRemainingYaw, 0f - visualMaximumTurnStep, visualMaximumTurnStep);
		float num3 = 0f - num - maximumAnimationYaw - currentAnimationYaw;
		float num4 = num + maximumAnimationYaw - currentAnimationYaw;
		float num5 = MathUtils.Instance.Clamp(num2, num3, num4);
		float num6 = Math.Max(0f - num, currentAnimationYaw + num5 - maximumAnimationYaw);
		float num7 = Math.Min(num, currentAnimationYaw + num5 + maximumAnimationYaw);
		float num8 = MathUtils.Instance.Clamp(actorControlRemainingYaw, 0f - num, num);
		float num9 = num5 * 0.5f;
		float num10 = MathUtils.Instance.Clamp(Math.Abs(currentAnimationYaw) / maximumAnimationYaw, 0f, 1f);
		float num11 = (shouldUseFullActorTurnStep ? num8 : MathUtils.Instance.Lerp(num9, num8, num10));
		float num12 = MathUtils.Instance.Clamp(num11, num6, num7);
		float num13 = num5 - num12;
		float vehicleNextAnimationYaw = MathUtils.Instance.Clamp(currentAnimationYaw + num13, 0f - maximumAnimationYaw, maximumAnimationYaw);
		VehicleActorTurnStep = num12;
		VehicleNextAnimationYaw = vehicleNextAnimationYaw;
	}

	private void ResetVehicleFacing()
	{
		VehicleAnimationYaw = 0f;
	}

	private void DebugVehicleFacing(float animationYawAfter)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent actorComp = ActorComp;
		Vector actorLocationProxy = actorComp.ActorLocationProxy;
		DrawVehicleFacingArrow(actorComp.ActorForwardProxy, actorLocationProxy, VEHICLE_DEBUG_ACTOR_COLOR, 200f);
		VehicleDebugDirection.DeepCopy(actorComp.ActorForwardProxy);
		VehicleDebugAnimationRotation.Set(0f, animationYawAfter, 0f);
		GravityUtils.Instance.RotateDirectInGravityForActor(actorComp, VehicleDebugAnimationRotation, VehicleDebugDirection);
		DrawVehicleFacingArrow(VehicleDebugDirection, actorLocationProxy, VEHICLE_DEBUG_VISUAL_COLOR, 250f);
		if (HasMoveInput)
		{
			DrawVehicleFacingArrow(actorComp.InputFacingProxy, actorLocationProxy, VEHICLE_DEBUG_TARGET_COLOR, 300f);
		}
	}

	private void DrawVehicleFacingArrow(Vector direction, Vector origin, FLinearColor color, float length)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		VehicleDebugArrowEnd.DeepCopy(direction);
		VehicleDebugArrowEnd.MultiplyEqual((double)length);
		VehicleDebugArrowEnd.AdditionEqual(origin);
		UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)ActorComp.Actor, origin.ToUeVector(false), VehicleDebugArrowEnd.ToUeVector(false), 35f, color, 0f, 4f);
	}

	public new static void CreateStaticDefaultValue()
	{
		BaseMoveComponent.CreateStaticDefaultValue();
		DebugRotation = false;
	}

	public new static void ResetStaticDefaultValue()
	{
		BaseMoveComponent.ResetStaticDefaultValue();
		DebugRotation = false;
		BaseMoveComponent.BaseMoveInheritCurveInternal = null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		NpcMoveComponent npcMoveComponent = (NpcMoveComponent)(object)componentTemplate;
		if (npcMoveComponent.CanResponseInputTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CanResponseInputTasks), "CanResponseInputTasks"))
		{
			return false;
		}
		CachedDeltaYaw = npcMoveComponent.CachedDeltaYaw;
		IsTurningInternal = npcMoveComponent.IsTurningInternal;
		AirInertiaHandler = npcMoveComponent.AirInertiaHandler;
		VehicleAnimationYaw = npcMoveComponent.VehicleAnimationYaw;
		if (npcMoveComponent.VehicleTargetRotation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleTargetRotation), "VehicleTargetRotation"))
		{
			return false;
		}
		if (npcMoveComponent.VehicleActorStepRotation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleActorStepRotation), "VehicleActorStepRotation"))
		{
			return false;
		}
		if (npcMoveComponent.VehicleActorTurnDirection != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleActorTurnDirection), "VehicleActorTurnDirection"))
		{
			return false;
		}
		VehicleActorTurnStep = npcMoveComponent.VehicleActorTurnStep;
		VehicleNextAnimationYaw = npcMoveComponent.VehicleNextAnimationYaw;
		if (npcMoveComponent.VehicleDebugDirection != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleDebugDirection), "VehicleDebugDirection"))
		{
			return false;
		}
		if (npcMoveComponent.VehicleDebugArrowEnd != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleDebugArrowEnd), "VehicleDebugArrowEnd"))
		{
			return false;
		}
		if (npcMoveComponent.VehicleDebugAnimationRotation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleDebugAnimationRotation), "VehicleDebugAnimationRotation"))
		{
			return false;
		}
		return true;
	}
}
