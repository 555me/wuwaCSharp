using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.NPC.Tuanzi;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using UnrealEngine;

public class DangoPerformComponent : StackableChessComponent
{
	public enum EMoveState
	{
		Idle,
		Starting,
		Moving,
		Recovering
	}

	public const int STAND_DELAY_TIME = 100;

	public const float SCALE_SIZE = 1.2f;

	private UAnimInstance? AnimInstance;

	public bool IsBeginJump;

	public bool IsInterruptJump;

	public float JumpHeight;

	public float JumpDistance;

	private EMoveState MoveState;

	private float CurrentMoveTime;

	private float SignOffsetRate;

	private Action? MoveFinishCallback;

	private readonly Vector MoveStartLocation = Vector.Create();

	private readonly Vector MoveTargetLocation = Vector.Create();

	private readonly Rotator MoveTargetRotator = Rotator.Create();

	private readonly Vector TempVector = Vector.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	protected new BaseCharacterComponent? ActorComp
	{
		get
		{
			return base.ActorComp as BaseCharacterComponent;
		}
		set
		{
			base.ActorComp = value;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		if (!base.OnStart())
		{
			return false;
		}
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseCharacterComponent>();
		return true;
	}

	protected override void OnActivate()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance val = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>()?.MainAnimInstance;
		if (val != null && UKuroStaticLibrary.IsObjectClassByName((UObject)(object)val, new FName("ABP_TuanziNPC_C")))
		{
			AnimInstance = val;
		}
		AActor val2 = ActorComp?.Owner;
		if (val2 != null && ((UnrealObject)val2).IsValid())
		{
			TempVector.Set(1.2000000476837158, 1.2000000476837158, 1.2000000476837158);
			val2.D_SetActorScale3D(TempVector.ToUeVector(false));
			UActorComponent componentByClass = val2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UCharacterMovementComponent.StaticClass()));
			UCharacterMovementComponent val3 = (UCharacterMovementComponent)(object)((componentByClass is UCharacterMovementComponent) ? componentByClass : null);
			if (val3 != null)
			{
				((UActorComponent)val3).SetComponentTickEnabled(false);
			}
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		if (MoveState == EMoveState.Idle)
		{
			return;
		}
		DangoGlobalConfig config = DangoGlobalModel.Instance.Config;
		if (config == null)
		{
			return;
		}
		if (CurrentMoveTime >= (float)config.MoveTotalTime)
		{
			MoveEnd();
			return;
		}
		CurrentMoveTime += delta;
		if (CurrentMoveTime <= (float)config.MoveStartingTime)
		{
			return;
		}
		if (MoveState != EMoveState.Starting && CurrentMoveTime >= (float)(config.MoveStartingTime + config.MoveTime))
		{
			if (MoveState == EMoveState.Moving)
			{
				ActorComp.SetActorLocationAndRotation(MoveTargetLocation.ToUeVector(false), MoveTargetRotator.ToUeRotator(), "ChessMove");
				MoveState = EMoveState.Recovering;
			}
			return;
		}
		if (MoveState != EMoveState.Moving)
		{
			MoveState = EMoveState.Moving;
			DangoGlobalController.Instance.ApplyDangoMoveCamera(MoveTargetLocation);
		}
		float num = MathCommon.Clamp((CurrentMoveTime - (float)config.MoveStartingTime) / (float)config.MoveTime, 0f, 1f);
		Vector.Lerp(MoveStartLocation, MoveTargetLocation, (double)num, TempVector);
		float powerCurveValue = GetPowerCurveValue(num, 2f);
		float num2 = 0f;
		num2 = ((!(SignOffsetRate > 0f)) ? config.MoveFallCurve.GetFloatValue(num) : config.MoveRiseCurve.GetFloatValue(num));
		float num3 = Math.Abs(SignOffsetRate);
		float num4 = (powerCurveValue * (1f - num3) + num2 * num3) * (float)config.MoveBaseHeightOffset;
		Vector tempVector = TempVector;
		tempVector.Z += (double)num4;
		Rotator actorRotationProxy = ActorComp.ActorRotationProxy;
		if (!actorRotationProxy.Equals2((IRotator)(object)MoveTargetRotator, 0.0001f))
		{
			TempRotator.DeepCopy(MoveTargetRotator);
			MathUtils.Instance.RotatorInterpConstantTo(actorRotationProxy, TempRotator, delta * 0.001f, (float)config.MoveRotateSpeed, TempRotator);
		}
		ActorComp.SetActorLocationAndRotation(TempVector.ToUeVector(false), TempRotator.ToUeRotator(), "ChessMove");
	}

	private float GetPowerCurveValue(float key, float pow)
	{
		return 1f - (float)Math.Pow(Math.Abs(2f * key - 1f), pow);
	}

	public override Vector? GetStackableLocation()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		BaseCharacterComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid)
		{
			return null;
		}
		TempVector.DeepCopy(ActorComp.ActorLocationProxy);
		Number val = Number.op_Implicit(DangoGlobalModel.Instance.Config?.StackInterval ?? 0);
		Vector tempVector = TempVector;
		tempVector.Z = Number.op_Implicit(Number.op_Implicit(tempVector.Z) + val * Number.op_Implicit(1.2f));
		return TempVector;
	}

	public override void OnPreviousMoveStateChange(IStackableChessAgent agent, bool isMoving, bool previousIsForward, bool isSameDirection)
	{
		if (isMoving)
		{
			JumpHeight = ((DangoPerformComponent)agent).JumpHeight;
			JumpDistance = ((DangoPerformComponent)agent).JumpDistance;
			if (isSameDirection ? previousIsForward : (!previousIsForward))
			{
				StartJumpPerform(JumpHeight, JumpDistance);
			}
			else
			{
				StartJumpBackwardPerform(JumpHeight, JumpDistance);
			}
		}
		else
		{
			JumpHeight = 0f;
			JumpDistance = 0f;
			ReturnStand();
		}
	}

	public override void Move(Vector location, Rotator rotator, bool performIsForward, Action finishCallback)
	{
		BaseCharacterComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid)
		{
			MoveEnd();
			return;
		}
		DangoGlobalConfig config = DangoGlobalModel.Instance.Config;
		if (config != null)
		{
			MoveStartLocation.DeepCopy(ActorComp.ActorLocationProxy);
			MoveTargetLocation.DeepCopy(location);
			Vector moveTargetLocation = MoveTargetLocation;
			moveTargetLocation.Z += (double)(ActorComp.HalfHeight * 1.2f);
			MoveTargetRotator.DeepCopy(rotator);
			MoveFinishCallback = finishCallback;
			MoveState = EMoveState.Starting;
			CurrentMoveTime = 0f;
			double num = MoveTargetLocation.Z - MoveStartLocation.Z;
			if (num >= 0.0)
			{
				SignOffsetRate = (float)MathCommon.Clamp(num / (double)config.MaxRiseHeightEdge, 0.0, 1.0);
			}
			else
			{
				SignOffsetRate = (float)MathCommon.Clamp(num / (double)config.MaxFallHeightEdge, -1.0, 0.0);
			}
			JumpHeight = (float)num;
			JumpDistance = (float)Vector.Distance(MoveTargetLocation, MoveStartLocation);
			if (performIsForward)
			{
				StartJumpPerform(JumpHeight, JumpDistance);
			}
			else
			{
				StartJumpBackwardPerform(JumpHeight, JumpDistance);
			}
		}
	}

	public override void Teleport(Vector location, Rotator rotator)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null)
		{
			TempVector.DeepCopy(location);
			Vector tempVector = TempVector;
			tempVector.Z += (double)(ActorComp.HalfHeight * 1.2f);
			ActorComp.SetActorLocationAndRotation(TempVector.ToUeVector(false), rotator.ToUeRotator(), "ChessTeleport");
		}
	}

	private void MoveEnd()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		MoveState = EMoveState.Idle;
		CurrentMoveTime = 0f;
		ReturnStand();
		JumpHeight = 0f;
		JumpDistance = 0f;
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			MoveFinishCallback?.Invoke();
		}), 100f, (Stat)null, (string)null, true, 1f);
	}

	public override bool IsPerformRecursion(int type)
	{
		if (Enum.TryParse<EDangoPerformType>(type.ToString(), out var result))
		{
			DangoGlobalConfig? config = DangoGlobalModel.Instance.Config;
			if (config == null)
			{
				return false;
			}
			return config.GetPerformConfig(result)?.ActionTargetType == EDangoActionTargetType.自身与堆叠上方团子;
		}
		return false;
	}

	public override void Perform(int type, Vector? pointLocation, Action finishCallback)
	{
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected Obj, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected Obj, but got Unknown
		DangoPerformConfig dangoPerformConfig = null;
		if (Enum.TryParse<EDangoPerformType>(type.ToString(), out var result))
		{
			dangoPerformConfig = DangoGlobalModel.Instance.Config?.GetPerformConfig(result);
		}
		if (dangoPerformConfig != null)
		{
			BaseCharacterComponent? actorComp = ActorComp;
			if (actorComp != null && ((EntityComponent)actorComp).Valid)
			{
				Vector actorLocationProxy = ActorComp.ActorLocationProxy;
				foreach (DangoPerformEffectConfig effectConfig in dangoPerformConfig.EffectConfigList)
				{
					Vector location = Vector.Create();
					location.DeepCopy(actorLocationProxy);
					if (effectConfig.PerformLocationType == EDangoPerformLocationType.当前底座位置 && pointLocation != null)
					{
						location.DeepCopy(pointLocation);
					}
					location.AdditionEqual(effectConfig.LocationOffset);
					Nullable attachSocket = null;
					if (effectConfig.PerformLocationType == EDangoPerformLocationType.跟随团子骨骼)
					{
						attachSocket = effectConfig.AttachSocket;
					}
					int delayTime = effectConfig.DelayTime;
					if (delayTime <= 0)
					{
						SpawnEffect(location, effectConfig.EffectPath, attachSocket);
						continue;
					}
					TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float _) =>
					{
						SpawnEffect(location, effectConfig.EffectPath, attachSocket);
					}), (float)delayTime, (Stat)null, (string)null, true, 1f);
				}
				StartActionPerform(dangoPerformConfig.ActionType);
				TTimerAction val2 = default;
				TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float _) =>
				{
					//IL_0022: Unknown result type (might be due to invalid IL or missing references)
					//IL_0027: Unknown result type (might be due to invalid IL or missing references)
					//IL_0029: Expected Obj, but got Unknown
					//IL_002e: Expected Obj, but got Unknown
					ReturnStand();
					TimerSystemInstance flowTimeInstance = TimerSystem.FlowTimeInstance;
					TTimerAction val = val2;
					if (val == null)
					{
						val2 = (float num) =>
						{
							finishCallback();
						};
						TTimerAction val3 = val2;
						val2 = val2;
						val = val3;
					}
					flowTimeInstance.Delay(val, 100f, (Stat)null, (string)null, true, 1f);
				}), (float)dangoPerformConfig.Duration, (Stat)null, (string)null, true, 1f);
				return;
			}
		}
		finishCallback();
	}

	public override void OnPreviousPerformStateChange(IStackableChessAgent agent, int type, bool isPerforming)
	{
		if (!isPerforming)
		{
			ReturnStand();
			return;
		}
		DangoPerformConfig dangoPerformConfig = null;
		if (Enum.TryParse<EDangoPerformType>(type.ToString(), out var result))
		{
			dangoPerformConfig = DangoGlobalModel.Instance.Config?.GetPerformConfig(result);
		}
		if (dangoPerformConfig != null)
		{
			StartActionPerform(dangoPerformConfig.RecursionActionType);
		}
	}

	private void StartJumpPerform(float jumpHeight, float jumpDistance)
	{
		UAnimInstance? animInstance = AnimInstance;
		if (animInstance != null && ((UnrealObject)animInstance).IsValid())
		{
			(AnimInstance as ABP_TuanziNPC_C).StartJumpWithParams(jumpHeight, jumpDistance);
		}
	}

	private void StartJumpBackwardPerform(float jumpHeight, float jumpDistance)
	{
		UAnimInstance? animInstance = AnimInstance;
		if (animInstance != null && ((UnrealObject)animInstance).IsValid())
		{
			(AnimInstance as ABP_TuanziNPC_C).StartJumpBackwardWithParams(jumpHeight, jumpDistance);
		}
	}

	private void StartActionPerform(EDangoActionPerformType type)
	{
		UAnimInstance? animInstance = AnimInstance;
		if (animInstance != null && ((UnrealObject)animInstance).IsValid())
		{
			(AnimInstance as ABP_TuanziNPC_C).StartActionPerform(type);
		}
	}

	private void ReturnStand()
	{
		UAnimInstance? animInstance = AnimInstance;
		if (animInstance != null && ((UnrealObject)animInstance).IsValid())
		{
			(AnimInstance as ABP_TuanziNPC_C).ReturnStand();
		}
	}

	protected override Nullable GetAttachSocketName()
	{
		return DangoGlobalModel.Instance.Config?.AttachSocketName;
	}

	private void SpawnEffect(Vector location, string effectPath, Nullable socketName)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent val = ActorComp?.SkeletalMesh;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			EffectSystem instance = EffectSystem.Instance;
			UWorld? world = GlobalData.World;
			FVectorDouble val2 = location.ToUeVector(false);
			FVector val3 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
			int id = instance.SpawnEffect((UObject?)(object)world, new Nullable(new FTransformDouble(ref Rotator.ZeroRotator, ref val2, ref val3)), effectPath, "[DangoPerformComponent.SpawnEffect]", new EffectContext(((ObjectBase)((EntityComponent)this).Entity).Id));
			if (!FNameUtil.IsNothing(socketName))
			{
				EffectSystem.Instance.GetEffectActor(id).K2_AttachToComponent((USceneComponent?)(object)val, socketName, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		DangoPerformComponent dangoPerformComponent = (DangoPerformComponent)(object)componentTemplate;
		if (dangoPerformComponent.AnimInstance == null)
		{
			AnimInstance = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimInstance), "AnimInstance"))
		{
			return false;
		}
		IsBeginJump = dangoPerformComponent.IsBeginJump;
		IsInterruptJump = dangoPerformComponent.IsInterruptJump;
		JumpHeight = dangoPerformComponent.JumpHeight;
		JumpDistance = dangoPerformComponent.JumpDistance;
		MoveState = dangoPerformComponent.MoveState;
		CurrentMoveTime = dangoPerformComponent.CurrentMoveTime;
		SignOffsetRate = dangoPerformComponent.SignOffsetRate;
		if (dangoPerformComponent.MoveFinishCallback == null)
		{
			MoveFinishCallback = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveFinishCallback), "MoveFinishCallback"))
		{
			return false;
		}
		if (dangoPerformComponent.MoveStartLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveStartLocation), "MoveStartLocation"))
		{
			return false;
		}
		if (dangoPerformComponent.MoveTargetLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveTargetLocation), "MoveTargetLocation"))
		{
			return false;
		}
		if (dangoPerformComponent.MoveTargetRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveTargetRotator), "MoveTargetRotator"))
		{
			return false;
		}
		if (dangoPerformComponent.TempVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		if (dangoPerformComponent.TempRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempRotator), "TempRotator"))
		{
			return false;
		}
		return true;
	}
}
