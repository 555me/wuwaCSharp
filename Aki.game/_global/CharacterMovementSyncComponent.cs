using System;
using Aki.Protocol;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using UnrealEngine;

public class CharacterMovementSyncComponent : BaseMovementSyncComponent
{
	private const int InputDirectionSize = 255;

	private const int InvalidInput = 65535;

	private const float PI = (float)Math.PI;

	protected int LastMovementMode;

	protected int LastReceivedMovementMode;

	protected double LastTimeScale = 1.0;

	private CharacterInputComponent? InputComp;

	private CharacterSlideComponent? SlideComponent;

	private BaseUnifiedStateComponent? UnifiedComp;

	private CharacterDriveVehicleComponent? DriveVehicleComp;

	private CharacterAiComponent? AiComponent;

	private FastMoveSample FastMoveSampleInfo = new FastMoveSample();

	private readonly ReadOnlyFastMoveSample ReadOnlyFastMoveSampleInfo = new ReadOnlyFastMoveSample();

	private object FastMoveSampleInternal;

	private long CurEndSkillId;

	private CharacterActorComponent CharActorComp => ActorComp as CharacterActorComponent;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	private void OnCharSkillEnd(int entityId, int skillId)
	{
		CurEndSkillId = skillId;
	}

	public CharacterMovementSyncComponent()
	{
		FastMoveSampleInternal = ReadOnlyFastMoveSampleInfo;
	}

	protected override bool DefaultEnableMovementSync()
	{
		return true;
	}

	protected override bool GetIsMoving()
	{
		int movementModeFromSample = GetMovementModeFromSample();
		double num = (double)((EntityComponent)this).Entity.TimeDilation * (((double?)TimeScaleComp?.CurrentTimeScale) ?? 1.0);
		if (LastMovementMode == movementModeFromSample)
		{
			BaseUnifiedStateComponent? unifiedComp = UnifiedComp;
			if ((unifiedComp == null || unifiedComp.DirectionState != ECharDirectionState.AimDirection) && !LastHasBaseMovement && GetLinearVelocityFromSample().IsZero() && LastLocation.Equals(GetLocationFromSample(), 9.999999747378752E-05) && LastRotation.Equals(GetRotationFromSample(), 0.0001f))
			{
				return LastTimeScale != num;
			}
		}
		return true;
	}

	protected override bool GetImportantMove(bool moving)
	{
		int movementModeFromSample = GetMovementModeFromSample();
		double num = (double)((EntityComponent)this).Entity.TimeDilation * (((double?)TimeScaleComp?.CurrentTimeScale) ?? 1.0);
		if (LastMovementMode == movementModeFromSample && LastHasBaseMovement == MoveComp.HasBaseMovement && LastTimeScale == num)
		{
			if (!moving)
			{
				return LastMove;
			}
			return false;
		}
		return true;
	}

	protected override bool GetSecondaryImportantMove()
	{
		if (CurEndSkillId <= 0)
		{
			MoveReplaySample? lastMoveSample = LastMoveSample;
			return ((lastMoveSample != null) ? new int?(lastMoveSample.MoveState) : ((int?)null)) != (int?)UnifiedComp.MoveState;
		}
		return true;
	}

	protected override void CustomAfterTickInternal(float delta)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		UpdateFastMoveSampleBase(delta);
		bool flag = DriveVehicleComp != null && DriveVehicleComp.Seat >= 0;
		if (CacheBaseEntityHandle != null && TransformFromRelativeMove(CacheBaseEntityHandle, CacheRelativeLocation, CacheRelativeRotator, CacheFinalLocation, CacheFinalRotator))
		{
			BaseActorComponent? actorComp = ActorComp;
			if ((actorComp == null || !actorComp.IsMoveAutonomousProxy) && !flag)
			{
				ActorComp.SetActorLocationAndRotation(CacheFinalLocation.ToUeVector(false), CacheFinalRotator.ToUeRotator(), "角色移动同步.添加简单位移(帧末修正相对位置)");
				LastRelativeMove = true;
			}
		}
		base.CustomAfterTickInternal(delta);
	}

	public override void TickReplaySamples()
	{
		if (DriveVehicleComp == null || DriveVehicleComp.Seat < 0)
		{
			base.TickReplaySamples();
		}
	}

	private void UpdateFastMoveSampleBase(double delta)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent charActorComp = CharActorComp;
		if (charActorComp != null && charActorComp.IsActorMoveInfoCache)
		{
			if (!ReadOnlyFastMoveSampleInfo.IsInit)
			{
				ReadOnlyFastMoveSampleInfo.IsInit = true;
				ReadOnlyFastMoveSampleInfo.Location = CharActorComp?.ActorLocationProxy;
				ReadOnlyFastMoveSampleInfo.Rotation = CharActorComp?.ActorRotationProxy;
				ReadOnlyFastMoveSampleInfo.LinearVelocity = CharActorComp?.ActorVelocityProxy;
			}
			ReadOnlyFastMoveSampleInfo.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(MoveComp.CharacterMovement.MovementMode);
			FastMoveSampleInternal = ReadOnlyFastMoveSampleInfo;
		}
		else
		{
			UpdateFastMoveSampleBase(ref FastMoveSampleInfo, (APawn?)(object)CharActorComp.Actor, MoveComp.CharacterMovement);
			FastMoveSampleInternal = FastMoveSampleInfo;
		}
	}

	private int GetMovementModeFromSample()
	{
		if (FastMoveSampleInternal is FastMoveSample fastMoveSample)
		{
			return fastMoveSample.MovementMode;
		}
		if (FastMoveSampleInternal is ReadOnlyFastMoveSample readOnlyFastMoveSample)
		{
			return readOnlyFastMoveSample.MovementMode;
		}
		return 0;
	}

	private Vector GetLocationFromSample()
	{
		if (FastMoveSampleInternal is FastMoveSample fastMoveSample)
		{
			return fastMoveSample.Location;
		}
		if (FastMoveSampleInternal is ReadOnlyFastMoveSample readOnlyFastMoveSample)
		{
			return readOnlyFastMoveSample.Location;
		}
		return Vector.Create();
	}

	private Rotator GetRotationFromSample()
	{
		if (FastMoveSampleInternal is FastMoveSample fastMoveSample)
		{
			return fastMoveSample.Rotation;
		}
		if (FastMoveSampleInternal is ReadOnlyFastMoveSample readOnlyFastMoveSample)
		{
			return readOnlyFastMoveSample.Rotation;
		}
		return Rotator.Create();
	}

	private Vector GetLinearVelocityFromSample()
	{
		if (FastMoveSampleInternal is FastMoveSample fastMoveSample)
		{
			return fastMoveSample.LinearVelocity;
		}
		if (FastMoveSampleInternal is ReadOnlyFastMoveSample readOnlyFastMoveSample)
		{
			return readOnlyFastMoveSample.LinearVelocity;
		}
		return Vector.Create();
	}

	protected override bool OnStart()
	{
		if (!base.OnStart())
		{
			return false;
		}
		InputComp = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
		SlideComponent = ((EntityComponent)this).Entity.GetComponent<CharacterSlideComponent>();
		UnifiedComp = ((EntityComponent)this).Entity.GetComponent<BaseUnifiedStateComponent>();
		DriveVehicleComp = ((EntityComponent)this).Entity.GetComponent<CharacterDriveVehicleComponent>();
		AiComponent = ((EntityComponent)this).Entity.GetComponent<CharacterAiComponent>();
		EventSystem.Instance.AddWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OnCharSkillEnd);
		return true;
	}

	protected override bool OnEnd()
	{
		if (!base.OnEnd())
		{
			return false;
		}
		EventSystem.Instance.RemoveWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OnCharSkillEnd);
		return true;
	}

	protected override void ApplyInput(int input, Rotator rotation)
	{
		if (InputComp != null)
		{
			if (input != 65535)
			{
				int input2 = input >> 8;
				int num = input & 0xFF;
				UnpackInputDirection(input2, TmpVector);
				UnpackInputDirection(num, TmpVector2);
				InputComp.SetMoveVectorCache(TmpVector, TmpVector2);
				CharActorComp?.SetInputRotatorByNumber(0f, (float)num / 255f * 360f, 0f);
			}
			else
			{
				InputComp.ResetMoveVectorCache();
				CharActorComp?.SetInputRotator((IRotator)(object)rotation);
			}
		}
	}

	private void UnpackInputDirection(int input, Vector outVector)
	{
		if (input == 255)
		{
			outVector.Reset();
			return;
		}
		double num = MathUtils.Instance.RangeClamp((double)input, 0.0, 255.0, 0.0, Math.PI * 2.0);
		outVector.X = Math.Cos(num);
		outVector.Y = Math.Sin(num);
	}

	public override MoveReplaySample GetCurrentMoveSample()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Invalid comparison between Unknown and I4
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Expected Obj, but got Unknown
		MoveReplaySample moveSample = MoveReplaySample.Create();
		moveSample.Location = new Vector
		{
			X = 0f,
			Y = 0f,
			Z = 0f
		};
		moveSample.LinearVelocity = new Vector
		{
			X = 0f,
			Y = 0f,
			Z = 0f
		};
		moveSample.Rotation = new Rotator
		{
			Pitch = 0f,
			Roll = 0f,
			Yaw = 0f
		};
		float valueOrDefault = (InputComp?.QueryInputAxis(EInputAxis.MoveForward)).GetValueOrDefault();
		float valueOrDefault2 = (InputComp?.QueryInputAxis(EInputAxis.MoveRight)).GetValueOrDefault();
		UpdateFastMoveSampleInput(ref moveSample, (APawn?)(object)CharActorComp?.Actor, MoveComp.CharacterMovement, valueOrDefault, valueOrDefault2, 255f, CameraController.Instance.MainModel.CameraRotator.Yaw);
		GameModeModel instance = GameModeModel.Instance;
		if (instance != null && (int)instance.InstanceType == 1 && moveSample.Location.X == 0f && moveSample.Location.Y == 0f && moveSample.Location.Z == 0f)
		{
			CombatLog instance2 = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("Component", CharActorComp != null);
			buffer[1] = ("Actor", CharActorComp?.Actor != null);
			buffer[2] = ("Location", moveSample.Location);
			buffer[3] = ("LinearVelocity", moveSample.LinearVelocity);
			buffer[4] = ("Rotation", moveSample.Rotation);
			instance2.Warn(CombatLog.EDebugModule.Move, entity, "移动坐标点为0", buffer);
		}
		moveSample.MoveState = (int)(UnifiedComp?.MoveState ?? ECharMoveState.Other);
		moveSample.ServerTimeStamp = (long)Time.Instance.CombatServerTime;
		moveSample.TimeStamp = (float)Time.Instance.NowSeconds;
		if (((EntityComponent)this).Entity.GetTickInterval() > 1 && LastLogicTickTime > 0.0 && NowLogicTickTime > 0.0)
		{
			moveSample.TickInterval = (int)(NowLogicTickTime - LastLogicTickTime) * 1000;
		}
		moveSample.RTT = (int)Net.Instance.RttMs;
		moveSample.TimeScale = ((EntityComponent)this).Entity.TimeDilation * (TimeScaleComp?.CurrentTimeScale ?? 1f);
		if (SlideComponent != null)
		{
			Vector slideForward = SlideComponent.SlideForward;
			moveSample.SlideForward = new Vector
			{
				X = (float)slideForward.X,
				Y = (float)slideForward.Y,
				Z = (float)slideForward.Z
			};
		}
		if (MoveComp?.BasePlatform != null)
		{
			moveSample.RelativeMoveReplaySample = GetRelativeMoveSample(MoveComp.BasePlatform);
		}
		else if (LastHasBaseMovement)
		{
			if (LastBasePlatform != null)
			{
				moveSample.RelativeMoveReplaySample = GetRelativeMoveSample(LastBasePlatform, checkLeave: true);
			}
			else
			{
				LastHasBaseMovement = false;
			}
		}
		moveSample.SkillId = CurEndSkillId;
		CurEndSkillId = 0L;
		LastMoveSample = moveSample;
		CompressData(moveSample);
		return moveSample;
	}

	protected RelativeMoveReplaySample? GetRelativeMoveSample(BasePlatform platform, bool checkLeave = false)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		EntityHandle? entityHandle = platform.EntityHandle;
		if (entityHandle == null || !entityHandle.Valid)
		{
			LastHasBaseMovement = false;
			LastBasePlatform = null;
			return null;
		}
		if (checkLeave && platform.CheckLeave(((EntityComponent)this).Entity, GetLocationFromSample()))
		{
			LastHasBaseMovement = false;
			LastBasePlatform = null;
			return null;
		}
		FRotator actorRotation = ActorComp.ActorRotation;
		float scaledHalfHeight = CharActorComp.ScaledHalfHeight;
		FVectorDouble inPosition = ((AActor)CharActorComp.Actor).D_K2_GetActorLocation();
		inPosition.Z -= scaledHalfHeight;
		FVectorDouble outPosition = new FVectorDouble();
		FRotator outRotation = new FRotator();
		platform.TransformToRelativeSpace(inPosition, actorRotation, ref outPosition, ref outRotation);
		RelativeMoveReplaySample val = RelativeMoveReplaySample.Create();
		val.BaseMovementEntityId = MathUtils.Instance.NumberToLong(platform.EntityHandle.CreatureDataId);
		val.RelativeLocation = new Vector
		{
			X = (float)outPosition.X,
			Y = (float)outPosition.Y,
			Z = (float)outPosition.Z
		};
		val.RelativeRotation = new Rotator
		{
			Pitch = outRotation.Pitch,
			Roll = outRotation.Roll,
			Yaw = outRotation.Yaw
		};
		return val;
	}

	protected override void RecordLastData(bool isMove = false)
	{
		LastMovementMode = GetMovementModeFromSample();
		BaseMoveComponent? moveComp = MoveComp;
		if (moveComp != null && moveComp.HasBaseMovement && MoveComp?.BasePlatform != null)
		{
			LastHasBaseMovement = MoveComp.HasBaseMovement;
			if (MoveComp.BasePlatform != LastBasePlatform)
			{
				LastBasePlatform = MoveComp.BasePlatform;
				LastBasePlatform.OnCharacterEnter(((EntityComponent)this).Entity, MoveComp.CharacterMovement);
			}
		}
		LastLocation.DeepCopy(GetLocationFromSample());
		LastRotation.DeepCopy(GetRotationFromSample());
		LastMoveAutonomousProxy = ActorComp.IsMoveAutonomousProxy;
		LastMove = isMove;
		double lastTimeScale = (double)((EntityComponent)this).Entity.TimeDilation * (((double?)TimeScaleComp?.CurrentTimeScale) ?? 1.0);
		LastTimeScale = lastTimeScale;
	}

	protected override bool CalcRelativeMove(ReplaySample sample1, ReplaySample sample2, float lerpPercent, Vector outLocation, Rotator outRotator)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (sample1.RelativeMove == null || sample2.RelativeMove == null)
		{
			return false;
		}
		EntityHandle entityHandle = CreatureModel.Instance.GetEntity(sample1.RelativeMove.BaseMovementEntityId);
		if (entityHandle == null)
		{
			entityHandle = CreatureModel.Instance.GetEntityWithDelayRemoveContainer(sample1.RelativeMove.BaseMovementEntityId);
		}
		if (entityHandle == null)
		{
			return false;
		}
		BasePlatform basePlatformByEntity = BasePlatformController.GetBasePlatformByEntity(entityHandle);
		if (basePlatformByEntity == null)
		{
			return false;
		}
		Vector.Lerp(sample1.RelativeMove.RelativeLocation, sample2.RelativeMove.RelativeLocation, (double)lerpPercent, outLocation);
		Rotator.Lerp(sample1.RelativeMove.RelativeRotation, sample2.RelativeMove.RelativeRotation, lerpPercent, outRotator);
		FVectorDouble outPosition = new FVectorDouble();
		FRotator outRotation = new FRotator();
		basePlatformByEntity.TransformFromRelativeSpace(outLocation.ToUeVector(false), outRotator.ToUeRotator(), ref outPosition, ref outRotation);
		outLocation.DeepCopy(ref outPosition);
		float scaledHalfHeight = CharActorComp.ScaledHalfHeight;
		outLocation.Z += (double)scaledHalfHeight;
		outRotator.DeepCopy(ref outRotation);
		return true;
	}

	protected override EntityHandle? CheckRelativeMove(ReplaySample sample1, ReplaySample sample2, float lerpPercent, Vector outLocation, Rotator outRotator)
	{
		if (sample1.RelativeMove == null || sample2.RelativeMove == null)
		{
			return null;
		}
		EntityHandle entityHandle = CreatureModel.Instance.GetEntity(sample1.RelativeMove.BaseMovementEntityId);
		if (entityHandle == null)
		{
			entityHandle = CreatureModel.Instance.GetEntityWithDelayRemoveContainer(sample1.RelativeMove.BaseMovementEntityId);
		}
		if (entityHandle == null)
		{
			return null;
		}
		if (BasePlatformController.GetBasePlatformByEntity(entityHandle) == null)
		{
			return null;
		}
		Vector.Lerp(sample1.RelativeMove.RelativeLocation, sample2.RelativeMove.RelativeLocation, (double)lerpPercent, outLocation);
		Rotator.Lerp(sample1.RelativeMove.RelativeRotation, sample2.RelativeMove.RelativeRotation, lerpPercent, outRotator);
		return entityHandle;
	}

	protected override bool TransformFromRelativeMove(EntityHandle handle, Vector location, Rotator rotator, Vector outLocation, Rotator outRotator)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		BasePlatform basePlatformByEntity = BasePlatformController.GetBasePlatformByEntity(handle);
		if (basePlatformByEntity == null)
		{
			return false;
		}
		FVectorDouble outPosition = new FVectorDouble();
		FRotator outRotation = new FRotator();
		basePlatformByEntity.TransformFromRelativeSpace(location.ToUeVector(false), rotator.ToUeRotator(), ref outPosition, ref outRotation);
		outLocation.DeepCopy(ref outPosition);
		float scaledHalfHeight = CharActorComp.ScaledHalfHeight;
		outLocation.Z += (double)scaledHalfHeight;
		outRotator.DeepCopy(ref outRotation);
		return true;
	}

	protected override void ApplyMoveSample(int movementMode, Vector location, Rotator rotator, Vector linearVelocity, Vector slideForward, int controllerPlayerId, int input, float controllerPitch, float timeScale, long serverTimeStamp, float originRtt)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		base.ApplyMoveSample(movementMode, location, rotator, linearVelocity, slideForward, controllerPlayerId, input, controllerPitch, timeScale, serverTimeStamp, originRtt);
		MoveComp?.SetForceSpeed((IVector)(object)linearVelocity);
		ControllerPlayerId = controllerPlayerId;
		CharacterSlideComponent? slideComponent = SlideComponent;
		if (slideComponent != null)
		{
			slideComponent.SlideForward.DeepCopy(slideForward);
		}
		CharacterAiComponent? aiComponent = AiComponent;
		if (aiComponent != null && aiComponent.AiController?.IsWaitingReceiveControl() == true)
		{
			LastReceivedMovementMode = movementMode;
		}
		else
		{
			CharActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)movementMode,
				Context = "[CharacterMovementSyncComponent.ApplyMoveSample]"
			});
		}
		ApplyInput(input, rotator);
		CacheFinalRotator.Reset();
		CacheFinalRotator.Pitch = controllerPitch;
		AController controller = ((APawn)CharActorComp.Actor).Controller;
		if (controller != null)
		{
			FRotator val = CacheFinalRotator.ToUeRotator();
			controller.SetControlRotation(ref val);
		}
		TimeScaleComp?.SetMoveSyncTimeScale(timeScale);
		double num = 0.0;
		if (LastReceiveMoveSample != null)
		{
			num = (LastReceiveMoveSample.TimeStamp - Time.Instance.NowSeconds) * 1000.0;
		}
		ReportMoveDataApplyInfo((float)Time.Instance.CombatServerTime - (float)serverTimeStamp, (float)num, originRtt);
	}

	public void ClearBasePlatform()
	{
		LastHasBaseMovement = false;
		LastBasePlatform = null;
	}

	private void UpdateFastMoveSampleBase(ref FastMoveSample moveSample, APawn? pawn, UCharacterMovementComponent moveComp)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (pawn != null)
		{
			FVectorDouble val = ((AActor)pawn).D_K2_GetActorLocation();
			FRotator val2 = ((AActor)pawn).K2_GetActorRotation();
			FVector velocity = ((AActor)pawn).GetVelocity();
			moveSample.Location.X = (float)val.X;
			moveSample.Location.Y = (float)val.Y;
			moveSample.Location.Z = (float)val.Z;
			moveSample.Rotation.Pitch = val2.Pitch;
			moveSample.Rotation.Yaw = val2.Yaw;
			moveSample.Rotation.Roll = val2.Roll;
			moveSample.LinearVelocity.X = velocity.X;
			moveSample.LinearVelocity.Y = velocity.Y;
			moveSample.LinearVelocity.Z = velocity.Z;
			moveSample.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(moveComp.MovementMode);
		}
	}

	private void UpdateFastMoveSampleInput(ref MoveReplaySample moveSample, APawn? pawn, UCharacterMovementComponent moveComp, float inputX, float inputY, float inputSize, float cameraYaw)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (pawn != null)
		{
			FVector2D val = new FVector2D(inputX, inputY);
			float controllerPitch = 0f;
			if (pawn.GetController() != null)
			{
				controllerPitch = pawn.GetController().GetControlRotation().Pitch;
			}
			FVectorDouble val2 = ((AActor)pawn).D_K2_GetActorLocation();
			FRotator val3 = ((AActor)pawn).K2_GetActorRotation();
			FVector velocity = ((AActor)pawn).GetVelocity();
			moveSample.Location.X = (float)val2.X;
			moveSample.Location.Y = (float)val2.Y;
			moveSample.Location.Z = (float)val2.Z;
			moveSample.Rotation.Pitch = val3.Pitch;
			moveSample.Rotation.Yaw = val3.Yaw;
			moveSample.Rotation.Roll = val3.Roll;
			moveSample.LinearVelocity.X = velocity.X;
			moveSample.LinearVelocity.Y = velocity.Y;
			moveSample.LinearVelocity.Z = velocity.Z;
			moveSample.ControllerPitch = controllerPitch;
			moveSample.InputDirection = CalculateInputDirection(val.GetSafeNormal(1E-08f), inputSize, cameraYaw);
			moveSample.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(moveComp.MovementMode);
		}
	}

	private int CalculateInputDirection(FVector2D inputDirection, float inputDirectionSize, float cameraRotatorYaw)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)PackJoystickInput(inputDirection, inputDirectionSize);
		FVector2D rotated = inputDirection.GetRotated(cameraRotatorYaw);
		int num2 = (int)PackJoystickInput(rotated, inputDirectionSize);
		return (num << 8) | num2;
	}

	private float PackJoystickInput(FVector2D inputDirection, float inputDirectionSize)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (inputDirection.IsNearlyZero(1E-08f))
		{
			return 255f;
		}
		float num = FMath.Asin(inputDirection.Y);
		if (inputDirection.X < 0f)
		{
			num = (float)Math.PI - num;
		}
		if (num < 0f)
		{
			num += (float)Math.PI * 2f;
		}
		return UKismetMathLibrary.MapRangeClamped(num, 0f, (float)Math.PI * 2f, 0f, 255f);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterMovementSyncComponent characterMovementSyncComponent = (CharacterMovementSyncComponent)(object)componentTemplate;
		LastMovementMode = characterMovementSyncComponent.LastMovementMode;
		LastReceivedMovementMode = characterMovementSyncComponent.LastReceivedMovementMode;
		LastTimeScale = characterMovementSyncComponent.LastTimeScale;
		if (characterMovementSyncComponent.InputComp == null)
		{
			InputComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComp), "InputComp"))
		{
			return false;
		}
		if (characterMovementSyncComponent.SlideComponent == null)
		{
			SlideComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SlideComponent), "SlideComponent"))
		{
			return false;
		}
		if (characterMovementSyncComponent.UnifiedComp == null)
		{
			UnifiedComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedComp), "UnifiedComp"))
		{
			return false;
		}
		if (characterMovementSyncComponent.DriveVehicleComp == null)
		{
			DriveVehicleComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DriveVehicleComp), "DriveVehicleComp"))
		{
			return false;
		}
		if (characterMovementSyncComponent.AiComponent == null)
		{
			AiComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AiComponent), "AiComponent"))
		{
			return false;
		}
		if (characterMovementSyncComponent.FastMoveSampleInfo == null)
		{
			FastMoveSampleInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FastMoveSampleInfo), "FastMoveSampleInfo"))
		{
			return false;
		}
		if (characterMovementSyncComponent.ReadOnlyFastMoveSampleInfo != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ReadOnlyFastMoveSampleInfo), "ReadOnlyFastMoveSampleInfo"))
		{
			return false;
		}
		if (characterMovementSyncComponent.FastMoveSampleInternal == null)
		{
			FastMoveSampleInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject(FastMoveSampleInternal), "FastMoveSampleInternal"))
		{
			return false;
		}
		CurEndSkillId = characterMovementSyncComponent.CurEndSkillId;
		return true;
	}
}
