using System;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class GameplayCueHookCommonItem
{
	private AActor? HookActor;

	private int EffectViewHandle;

	private bool IsActive;

	private UNiagaraComponent? NiagaraComp;

	private readonly ABaseCharacter Owner;

	private readonly FName Socket;

	public FVectorDouble TargetPosition;

	public readonly string[] Paths;

	private GameplayCueHookCommonItem(ABaseCharacter owner, FName socket, FVectorDouble targetPosition, string[] paths)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Owner = owner;
		Socket = socket;
		TargetPosition = targetPosition;
		Paths = paths;
	}

	public static GameplayCueHookCommonItem Spawn(ABaseCharacter owner, FName socket, FVectorDouble targetPosition, string[] paths, bool lineAttach = true)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		GameplayCueHookCommonItem gameplayCueHookCommonItem = new GameplayCueHookCommonItem(owner, socket, targetPosition, paths)
		{
			IsActive = true
		};
		gameplayCueHookCommonItem.HookActor = gameplayCueHookCommonItem.SpawnHookActor(lineAttach);
		gameplayCueHookCommonItem.EffectViewHandle = gameplayCueHookCommonItem.CreateBallEffect();
		return gameplayCueHookCommonItem;
	}

	public void Destroy()
	{
		IsActive = false;
		NiagaraComp = null;
		ActorSystem.Instance.Put("GameplayCueHookCommonItem.Destroy", HookActor, (TClearFunction)null);
		if (EffectSystem.Instance.IsValid(EffectViewHandle))
		{
			EffectSystem.Instance.StopEffectById(EffectViewHandle, "[GameplayCueHookCommonItem.Destroy]", immediately: true);
		}
		DestroyBallEffect();
	}

	public void Tick(FVectorDouble position)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		TargetPosition.Set(position.X, position.Y, position.Z);
		if (EffectSystem.Instance.IsValid(EffectViewHandle))
		{
			EffectSystem.Instance.GetEffectActor(EffectViewHandle).D_K2_SetActorLocation(in position, bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: true);
		}
		FVector val = UKismetMathLibrary.WD_WorldToLocal((UObject)(object)GlobalData.World, position);
		UNiagaraComponent? niagaraComp = NiagaraComp;
		if (niagaraComp != null)
		{
			niagaraComp.SetNiagaraVariableVec3("end", val);
		}
	}

	private AActor SpawnHookActor(bool needAttach = true)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		AActor actor = ActorSystem.Instance.Get(AActor.StaticClass(), ((AActor)Owner).D_GetTransform(), (AActor)null, true);
		TTimerAction val6 = default;
		ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(Paths[0], (Action<UNiagaraSystem, string>)((UNiagaraSystem? effectObject, string _) =>
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Expected Obj, but got Unknown
			//IL_0182: Expected Obj, but got Unknown
			if (IsActive && effectObject != null && ((UnrealObject)effectObject).IsValid())
			{
				AActor val = actor;
				if (val != null && ((UnrealObject)val).IsValid())
				{
					GameplayCueHookCommonItem gameplayCueHookCommonItem = this;
					UActorComponent val2 = actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UNiagaraComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
					gameplayCueHookCommonItem.NiagaraComp = (UNiagaraComponent?)(object)((val2 is UNiagaraComponent) ? val2 : null);
					if (needAttach)
					{
						actor.K2_AttachToComponent((USceneComponent)(object)((ACharacter)Owner).Mesh, Socket, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
					}
					else
					{
						USkeletalMeshComponent mesh = ((ACharacter)Owner).Mesh;
						FTransformDouble val3 = ((mesh != null) ? ((USceneComponent)mesh).D_GetSocketTransform(Socket, (ERelativeTransformSpace)0) : ((AActor)Owner).D_GetTransform());
						ActorExtensions.D_K2_SetActorTransform(actor, ref val3, false, (FHitResult)null, false);
					}
					((UActorComponent)NiagaraComp).SetAutoActivate(false);
					NiagaraComp.SetAsset(effectObject, true);
					((UPrimitiveComponent)NiagaraComp).SetRenderInBurst(true);
					FVector val4 = UKismetMathLibrary.WD_WorldToLocal((UObject)(object)GlobalData.World, TargetPosition);
					NiagaraComp.SetNiagaraVariableVec3("end", val4);
					((UActorComponent)NiagaraComp).Activate(true);
					TimerSystemInstance instance = TimerSystem.Instance;
					TTimerAction val5 = val6;
					if (val5 == null)
					{
						val6 = (float num) =>
						{
							UKuroEffectLibrary.SetNiagaraSimulationMinDeltaTime(NiagaraComp, -1f);
						};
						TTimerAction val7 = val6;
						val6 = val6;
						val5 = val7;
					}
					instance.Next(val5, (Stat)null, (string)null);
				}
			}
		}), 100, "js_undefined");
		return actor;
	}

	private int CreateBallEffect()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (Paths.Length < 2)
		{
			return 0;
		}
		ABaseCharacter owner = Owner;
		int entityId = default;
		if (!(owner is TsBaseCharacter tsBaseCharacter))
		{
			if (owner is TsBaseVehicle tsBaseVehicle)
			{
				entityId = tsBaseVehicle.EntityId;
			}
			else
			{
				_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(owner);
			}
		}
		else
		{
			entityId = tsBaseCharacter.EntityId;
		}
		int num = entityId;
		int num2 = EffectSystem.Instance.SpawnEffect((UObject?)(object)Owner, new Nullable(new FTransformDouble(ref TargetPosition)), Paths[1], "[GameplayCueHookCommonItem.CreateBallEffect]", new EffectContext(num), EEffectType.Fight);
		EffectUtil.SetAdditionalEffectTimeScaleByEntity(CreatureModel.Instance.GetEntityById(num), num2);
		return num2;
	}

	private void DestroyBallEffect()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (Paths.Length < 3)
		{
			return;
		}
		ABaseCharacter owner = Owner;
		int entityId = default;
		if (!(owner is TsBaseCharacter tsBaseCharacter))
		{
			if (owner is TsBaseVehicle tsBaseVehicle)
			{
				entityId = tsBaseVehicle.EntityId;
			}
			else
			{
				_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(owner);
			}
		}
		else
		{
			entityId = tsBaseCharacter.EntityId;
		}
		int num = entityId;
		int effectId = EffectSystem.Instance.SpawnEffect((UObject?)(object)Owner, new Nullable(new FTransformDouble(ref TargetPosition)), Paths[2], "[GameplayCueHookCommonItem.DestroyBallEffect]", new EffectContext(num), EEffectType.Fight);
		EffectUtil.SetAdditionalEffectTimeScaleByEntity(CreatureModel.Instance.GetEntityById(num), effectId);
	}
}
