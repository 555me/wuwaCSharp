using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Fight.AssestStruct;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SeamlessTravel;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.Character.Role.Component;
using CSharpScript.Game.NewWorld.Common.Component;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class CharacterKiteComponent : EntityComponent
{
	private class KiteConfig
	{
		public float Gravity;

		public float InertiaDecay;

		public float MinDist;

		public float ShrinkSpeed;
	}

	private const float KITE_MIN_ACCEL_DIST = 300f;

	private const float KITE_MAX_ACCEL_DIST = 900f;

	private const float KITE_MIN_ACCEL = 1200f;

	private const float KITE_MAX_ACCEL = 18000f;

	private const float KITE_FRICTION = 0.98f;

	private const float KITE_FACING_LERP_SPEED = 240f;

	private const float KITE_FACING_LERP_RATE = 0.9f;

	private const float KITE_MAX_BLOCK = 1f;

	private const float BLOCK_DIST_THRESHOLD_SQUARED = 40000f;

	private const int KITE_BLOCK_COUNT = 3;

	private static readonly int hookKeepAttachedTag = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.钩锁不自动脱离"];

	private const long HOOK_BUFF_EFFECT_CUE = 7000000100L;

	private CharacterMoveComponent? MoveComp;

	private readonly Vector TargetPrevPos = Vector.Create();

	private GrapplingHookPointComponent? CurrentTarget;

	private int LastTargetEndCount;

	private int LastTargetMoveBrokenCount;

	private readonly Vector PrevLocation = Vector.Create();

	private float PrevLocationTime;

	private int PrevLocationBlockCount;

	private FVector RefTargetForward;

	private bool UseNewKiteMode = true;

	private readonly Vector KiteVelocity = Vector.Create();

	private double KiteDistToTarget;

	private readonly Vector TargetForward = Vector.Create();

	private bool TargetForwardInited;

	private KiteConfig? KiteConfigData;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpTargetPos = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpGravityDelta = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpTentativePos = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpMoveDelta = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpToTarget = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpNewTargetForward = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpActorForward = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	[StaticVariableRuleIgnore]
	private static readonly Rotator TmpRotator = Rotator.Create();

	private bool InMonsterKiteMove;

	private int KiteHookCueHandle;

	public override Type[] Dependencies => new Type[1] { typeof(CharacterMoveComponent) };

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected void OnMoveStateChanged(ECharMoveState oldMoveState, ECharMoveState newMoveState)
	{
		if (oldMoveState == ECharMoveState.Kite)
		{
			if (InMonsterKiteMove)
			{
				ExitKiteOnlyMonster(CurrentTarget);
			}
			CurrentTarget = null;
		}
	}

	public void KiteMove(float deltaSeconds)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		if (SeamlessTravelModel.Instance.GetIsKeepingCurrentMovementMode() || TeleportModel.Instance.GetIsKeepingCurrentMovementMode())
		{
			PrevLocation.DeepCopy(MoveComp.ActorComp.ActorLocationProxy);
			PrevLocationTime = 0f;
			PrevLocationBlockCount = 0;
			return;
		}
		GrapplingHookPointComponent? currentTarget = CurrentTarget;
		if (currentTarget == null || !((EntityComponent)currentTarget).Valid)
		{
			MoveComp?.ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)3,
				Context = "[CharacterKiteComponent.KiteMove.End]"
			});
			return;
		}
		Entity entity = ((EntityComponent)CurrentTarget).Entity;
		if (((entity == null) ? ((bool?)null) : entity.GetComponent<LevelTagComponent>()?.HasTag(hookKeepAttachedTag)) != true)
		{
			GrapplingHookPointComponent currentTarget2 = CurrentTarget;
			if (currentTarget2 == null || !((EntityComponent)currentTarget2).Valid || LastTargetEndCount != CurrentTarget.SplineMoveEndCount)
			{
				if (LastTargetMoveBrokenCount != CurrentTarget?.SplineMoveBrokenCount)
				{
					((EntityComponent)this).Entity.GetComponent<RoleSceneInteractComponent>()?.SetIsHookEndByInterrupt(isInterrupt: true);
				}
				MoveComp?.ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[CharacterKiteComponent.KiteMove.End]"
				});
				return;
			}
			CharacterMoveComponent? moveComp = MoveComp;
			object obj;
			if (moveComp == null)
			{
				obj = null;
			}
			else
			{
				UCharacterMovementComponent? characterMovement = moveComp.CharacterMovement;
				obj = ((characterMovement != null) ? characterMovement.Kuro_GetBlockActorWhenMove() : null);
			}
			if (obj != null && Vector.DistSquared(PrevLocation, MoveComp.ActorComp.ActorLocationProxy) < 40000.0)
			{
				if (PrevLocationTime > 1f && ++PrevLocationBlockCount >= 3)
				{
					((EntityComponent)this).Entity.GetComponent<RoleSceneInteractComponent>()?.SetIsHookEndByInterrupt(isInterrupt: true);
					MoveComp?.ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
					{
						Mode = (EMovementMode)3,
						Context = "[CharacterKiteComponent.KiteMove.Block]"
					});
				}
				PrevLocationTime += deltaSeconds;
			}
			else
			{
				PrevLocation.DeepCopy(MoveComp.ActorComp.ActorLocationProxy);
				PrevLocationTime = 0f;
				PrevLocationBlockCount = 0;
			}
		}
		if (UseNewKiteMode)
		{
			KiteMoveNew(deltaSeconds);
		}
		else
		{
			KiteMoveOld(deltaSeconds);
		}
		TargetPrevPos.DeepCopy(CurrentTarget.HookLocation);
	}

	private void KiteMoveOld(float deltaSeconds)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		FVector val = UKismetMathLibrary.WD_WorldToLocal((UObject)(object)GlobalData.World, TargetPrevPos.ToUeVector(false));
		FVector val2 = UKismetMathLibrary.WD_WorldToLocal((UObject)(object)GlobalData.World, CurrentTarget.HookLocation.ToUeVector(false));
		UKuroMovementBPLibrary.KuroKite(deltaSeconds, MoveComp.CharacterMovement, val, val2, 300f, 900f, 1200f, 18000f, 0.98f, ref RefTargetForward, 240f, 0.9f);
	}

	private void KiteMoveNew(float deltaSeconds)
	{
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent characterMovement = MoveComp.CharacterMovement;
		CharacterActorComponent actorComp = MoveComp.ActorComp;
		Vector tmpTargetPos = TmpTargetPos;
		tmpTargetPos.DeepCopy(CurrentTarget.HookLocation);
		GravityUtils.Instance.AddZnInGravityForActor(actorComp, tmpTargetPos, 0f - actorComp.ScaledHalfHeight);
		MoveComp.GravityDirect.Multiply((double)(KiteConfigData.Gravity * deltaSeconds), TmpGravityDelta);
		double num = Math.Pow(KiteConfigData.InertiaDecay, deltaSeconds);
		KiteVelocity.MultiplyEqual(num);
		KiteVelocity.AdditionEqual(TmpGravityDelta);
		TmpTentativePos.DeepCopy(actorComp.ActorLocationProxy);
		KiteVelocity.Multiply((double)deltaSeconds, TmpMoveDelta);
		TmpTentativePos.AdditionEqual(TmpMoveDelta);
		tmpTargetPos.Subtraction(TmpTentativePos, TmpToTarget);
		double num2 = TmpToTarget.Size();
		double num3 = KiteDistToTarget - (double)(KiteConfigData.ShrinkSpeed * deltaSeconds);
		if (num3 < (double)KiteConfigData.MinDist)
		{
			num3 = KiteConfigData.MinDist;
		}
		if (num2 > num3)
		{
			TmpToTarget.MultiplyEqual(num3 / num2);
			tmpTargetPos.Subtraction(TmpToTarget, TmpTentativePos);
			TmpTentativePos.Subtraction(actorComp.ActorLocationProxy, TmpMoveDelta);
		}
		UpdateFacing(deltaSeconds, tmpTargetPos, actorComp);
		UKuroMovementBPLibrary.KuroMoveByOffset(deltaSeconds, characterMovement, TmpMoveDelta.ToUeVectorOld(), (EMoveSlideType)0, default(FVector));
		actorComp.ResetLocationCachedTime();
		tmpTargetPos.Subtraction(actorComp.ActorLocationProxy, TmpToTarget);
		GravityUtils.Instance.AddZnInGravityForActor(actorComp, TmpToTarget, 0f - actorComp.ScaledHalfHeight);
		KiteDistToTarget = Vector.Dist(tmpTargetPos, actorComp.ActorLocationProxy);
	}

	private void UpdateFacing(float deltaSeconds, Vector targetPos, BaseActorComponent actorComp)
	{
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		TmpActorForward.DeepCopy(actorComp.ActorForwardProxy);
		if (!TargetForwardInited)
		{
			TargetForward.DeepCopy(TmpActorForward);
			TargetForwardInited = true;
		}
		Vector actorLocationProxy = MoveComp.ActorComp.ActorLocationProxy;
		TmpNewTargetForward.DeepCopy(targetPos);
		TmpNewTargetForward.SubtractionEqual(actorLocationProxy);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(MoveComp.ActorComp, TmpNewTargetForward);
		double num = TmpNewTargetForward.Size();
		if (num > 1E-08)
		{
			TmpNewTargetForward.MultiplyEqual(1.0 / num);
			double num2 = Math.Abs(Math.Acos(Math.Min(Math.Max(Vector.DotProduct(TmpNewTargetForward, TargetForward), -1.0), 1.0)));
			if (num2 > 1E-08)
			{
				float num3 = 4.1887903f * deltaSeconds;
				if ((double)num3 >= num2)
				{
					TargetForward.DeepCopy(TmpNewTargetForward);
				}
				else
				{
					double num4 = (double)num3 / num2;
					Quat.FindBetween(TargetForward, TmpNewTargetForward, TmpQuat);
					Quat.Slerp(Quat.IdentityProxy, TmpQuat, (float)num4, TmpQuat);
					TmpQuat.RotateVector(TargetForward, TargetForward);
				}
			}
		}
		if (Vector.DotProduct(TmpActorForward, TargetForward) < 0.9999)
		{
			Quat.FindBetween(TmpActorForward, TargetForward, TmpQuat2);
			double num5 = 1.0 - Math.Pow(0.10000002384185791, deltaSeconds);
			Quat.Slerp(Quat.IdentityProxy, TmpQuat2, (float)num5, TmpQuat2);
			TmpQuat2.RotateVector(TmpActorForward, TmpActorForward);
		}
		Vector gravityUp = MoveComp.GravityUp;
		MathUtils.Instance.LookRotationUpFirst(TmpActorForward, gravityUp, (object)TmpRotator);
		actorComp.SetActorRotation(TmpRotator.ToUeRotator(), "KiteMoveNew.Facing", sweep: false);
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnStart()
	{
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		EventSystem.Instance.AddWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnMoveStateChanged);
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnMoveStateChanged);
		RemoveKiteCue();
		return true;
	}

	public bool EnterKite(GrapplingHookPointComponent? target)
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		if (target == null || MoveComp?.CharacterMovement == null)
		{
			return false;
		}
		CurrentTarget = target;
		IHookInteractType? hookInteractConfig = target.GetHookInteractConfig();
		IHookInteractType? obj = ((hookInteractConfig is IKiteHook) ? hookInteractConfig : null);
		string text = ((obj != null) ? ((IKiteHook)obj).HookDataAssetOverride : null);
		if (!string.IsNullOrEmpty(text))
		{
			BP_KiteConfig_C bP_KiteConfig_C = ResourceSystem.Instance.Load<BP_KiteConfig_C>(text, "js_undefined");
			if (bP_KiteConfig_C != null)
			{
				KiteConfigData = new KiteConfig
				{
					Gravity = bP_KiteConfig_C.重力强度,
					InertiaDecay = bP_KiteConfig_C.速度衰减系数_每秒保留比例_,
					MinDist = bP_KiteConfig_C.最短收缩距离,
					ShrinkSpeed = bP_KiteConfig_C.收缩速度
				};
			}
			else
			{
				KiteConfigData = null;
			}
		}
		else
		{
			KiteConfigData = null;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("KiteConfig", KiteConfigData != null);
		instance.Info((ELogModule)85, (ELogAuthor)6, "[CharacterKiteComponent.EnterKite]", (ReadOnlySpan<(string, object)>)buffer);
		LastTargetEndCount = target.SplineMoveEndCount;
		LastTargetMoveBrokenCount = target.SplineMoveBrokenCount;
		MoveComp?.ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 10,
			Context = "[CharacterKiteComponent.EnterKite]"
		});
		TargetPrevPos.DeepCopy(CurrentTarget.HookLocation);
		PrevLocationTime = 0f;
		PrevLocation.DeepCopy(MoveComp.ActorComp.ActorLocationProxy);
		UseNewKiteMode = KiteConfigData != null;
		if (UseNewKiteMode)
		{
			KiteVelocity.Set(0.0, 0.0, 0.0);
			Vector tmpTargetPos = TmpTargetPos;
			tmpTargetPos.DeepCopy(CurrentTarget.HookLocation);
			CharacterActorComponent actorComp = MoveComp.ActorComp;
			GravityUtils.Instance.AddZnInGravityForActor(actorComp, tmpTargetPos, 0f - actorComp.ScaledHalfHeight);
			Vector actorLocationProxy = MoveComp.ActorComp.ActorLocationProxy;
			KiteDistToTarget = Vector.Dist(tmpTargetPos, actorLocationProxy);
			TargetForwardInited = false;
		}
		return true;
	}

	public void EnterKiteOnlyMonster(GrapplingHookPointComponent? hookComp, Action? onSuccess = null, Action? onFailure = null)
	{
		if (hookComp == null)
		{
			onFailure?.Invoke();
			Log.Instance.Error((ELogModule)29, (ELogAuthor)43, "[CharacterKiteComponent.EnterKiteOnlyMonster] 执行失败，没有HookPoint组件", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Entity entity = ((EntityComponent)this).Entity;
		BaseExploreComponent baseExploreComponent = ((entity != null) ? entity.GetComponent<BaseExploreComponent>() : null);
		if (baseExploreComponent != null)
		{
			baseExploreComponent.InteractingTarget = hookComp;
		}
		Entity entity2 = ((EntityComponent)this).Entity;
		CharacterGameplayCueComponent characterGameplayCueComponent = ((entity2 != null) ? entity2.GetComponent<CharacterGameplayCueComponent>() : null);
		if (KiteHookCueHandle != 0)
		{
			characterGameplayCueComponent?.RemoveCueByHandle(KiteHookCueHandle);
		}
		KiteHookCueHandle = characterGameplayCueComponent?.AddCue(7000000100L) ?? 0;
		long? num;
		if (hookComp == null)
		{
			num = null;
		}
		else
		{
			Entity entity3 = ((EntityComponent)hookComp).Entity;
			num = ((entity3 == null) ? ((long?)null) : entity3.GetComponent<CreatureDataComponent>()?.GetCreatureDataId());
		}
		long? num2 = num;
		if (!num2.HasValue || num2 == 0)
		{
			onFailure?.Invoke();
			Log.Instance.Error((ELogModule)29, (ELogAuthor)43, "[CharacterKiteComponent.EnterKiteOnlyMonster] 执行失败，没有creatureDataId", default(ReadOnlySpan<(string, object)>));
			return;
		}
		HookLockPointRequest val = HookLockPointRequest.Create();
		val.EntityId = MathUtils.Instance.NumberToLong(num2.GetValueOrDefault());
		EnterKite(hookComp);
		InMonsterKiteMove = true;
		FixHookClientLevelEventExecutor.ExecuteHookActions(FixHookClientLevelEventExecutor.EHookPointStage.ClientHook, hookComp);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[1] = ("HookEntityId", ((ObjectBase)((EntityComponent)hookComp).Entity).Id);
		buffer[2] = ("HookCreatureDataId", num2);
		buffer[3] = ("CueHandle", KiteHookCueHandle);
		instance.Info((ELogModule)29, (ELogAuthor)43, "[CharacterKiteComponent.EnterKiteOnlyMonster]", (ReadOnlySpan<(string, object)>)buffer);
		Net.Instance.Call((ERequestMessageId)19896, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			HookLockPointResponse val2 = (HookLockPointResponse)msg;
			if (val2 == null || (int)val2.ErrorCode > 0)
			{
				onFailure?.Invoke();
				Log instance2 = Log.Instance;
				(string, object) reference = ("ErrorCode", (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
				instance2.Error((ELogModule)29, (ELogAuthor)43, "[CharacterKiteComponent.EnterKiteOnlyMonster] 执行失败", new ReadOnlySpan<(string, object)>(in reference));
			}
			else
			{
				onSuccess?.Invoke();
			}
		}), 0);
	}

	private void RemoveKiteCue()
	{
		if (KiteHookCueHandle != 0)
		{
			Entity entity = ((EntityComponent)this).Entity;
			((entity != null) ? entity.GetComponent<CharacterGameplayCueComponent>() : null)?.RemoveCueByHandle(KiteHookCueHandle);
			KiteHookCueHandle = 0;
		}
	}

	private void ExitKiteOnlyMonster(GrapplingHookPointComponent? target)
	{
		if (target == null || !((EntityComponent)target).Valid)
		{
			return;
		}
		Entity entity = ((EntityComponent)this).Entity;
		if (entity != null && entity.GetComponent<BaseActorComponent>()?.IsAutonomousProxy == true)
		{
			InMonsterKiteMove = false;
			long creatureDataId = ((EntityComponent)target).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
			HookLockPointExitRequest val = HookLockPointExitRequest.Create();
			val.EntityId = MathUtils.Instance.NumberToLong(creatureDataId);
			val.HookLockPointExitWay = (HookLockPointExitWay)1;
			FixHookClientLevelEventExecutor.ExecuteHookActions(FixHookClientLevelEventExecutor.EHookPointStage.ClientEndpoint, target);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("HookEntityId", ((ObjectBase)((EntityComponent)target).Entity).Id);
			buffer[2] = ("HookCreatureDataId", creatureDataId);
			buffer[3] = ("CueHandle", KiteHookCueHandle);
			instance.Info((ELogModule)29, (ELogAuthor)43, "[CharacterKiteComponent.ExitKiteOnlyMonster]", (ReadOnlySpan<(string, object)>)buffer);
			RemoveKiteCue();
			Net.Instance.Call((ERequestMessageId)17775, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
			{
			}), 0);
			if (target.WillBeDestroyedAfterHook)
			{
				HookLockPointFinishRequest val2 = HookLockPointFinishRequest.Create();
				val2.EntityId = creatureDataId;
				Net.Instance.Call((ERequestMessageId)21258, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
				{
				}), 0);
			}
			else if (target.WillBeHideAfterHook)
			{
				CreatureController.Instance.SetEntityEnable(((EntityComponent)target).Entity, enable: false, "ExitKiteOnlyMonster.SendHookEndRequest", sync: true);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterKiteComponent characterKiteComponent = (CharacterKiteComponent)(object)componentTemplate;
		if (characterKiteComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterKiteComponent.TargetPrevPos != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetPrevPos), "TargetPrevPos"))
		{
			return false;
		}
		if (characterKiteComponent.CurrentTarget == null)
		{
			CurrentTarget = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentTarget), "CurrentTarget"))
		{
			return false;
		}
		LastTargetEndCount = characterKiteComponent.LastTargetEndCount;
		LastTargetMoveBrokenCount = characterKiteComponent.LastTargetMoveBrokenCount;
		if (characterKiteComponent.PrevLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PrevLocation), "PrevLocation"))
		{
			return false;
		}
		PrevLocationTime = characterKiteComponent.PrevLocationTime;
		PrevLocationBlockCount = characterKiteComponent.PrevLocationBlockCount;
		RefTargetForward = characterKiteComponent.RefTargetForward;
		UseNewKiteMode = characterKiteComponent.UseNewKiteMode;
		if (characterKiteComponent.KiteVelocity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)KiteVelocity), "KiteVelocity"))
		{
			return false;
		}
		KiteDistToTarget = characterKiteComponent.KiteDistToTarget;
		if (characterKiteComponent.TargetForward != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetForward), "TargetForward"))
		{
			return false;
		}
		TargetForwardInited = characterKiteComponent.TargetForwardInited;
		if (characterKiteComponent.KiteConfigData == null)
		{
			KiteConfigData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)KiteConfigData), "KiteConfigData"))
		{
			return false;
		}
		InMonsterKiteMove = characterKiteComponent.InMonsterKiteMove;
		KiteHookCueHandle = characterKiteComponent.KiteHookCueHandle;
		return true;
	}
}
