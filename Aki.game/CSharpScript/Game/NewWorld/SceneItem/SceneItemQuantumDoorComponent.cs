using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemQuantumDoorComponent : EntityComponent
{
	private const float HIT_CD = 1600f;

	private const int FOLLOW_SHOOTER_ID = 24000039;

	private const string DOOR_HIT_AK_EVENT_NAME = "play_interact_space_station_role_dead";

	private RangeComponent? RangeComp;

	private SceneItemActorComponent? ActorComp;

	private AActor? CollisionActor;

	private UStaticMeshComponent? QuantumDoorStaticMeshComp;

	private TimerHandle? ProgressTimer;

	private float Progress;

	private Nullable PassableParamName;

	private Nullable HitPositionParamName;

	private Nullable DiffusionProgressParamName;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		RangeComp = ((EntityComponent)this).Entity.GetComponent<RangeComponent>();
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		if (!(EntityComponent)(object)RangeComp || !(EntityComponent)(object)ActorComp)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)94, "[QuantumDoorComp] 组件缺失", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		PassableParamName = FNameUtil.GetDynamicFName("Passable");
		HitPositionParamName = FNameUtil.GetDynamicFName("HitPositionWS");
		DiffusionProgressParamName = FNameUtil.GetDynamicFName("DiffusionProgress");
		EventSystem.Instance.AddWithTarget<bool, AActor>(((EntityComponent)this).Entity, EEventName.OnActorInOutRangeLocal, OnActorOverlapCallback);
		return true;
	}

	protected override bool OnEnd()
	{
		if (EventSystem.Instance.HasWithTarget<bool, AActor>(((EntityComponent)this).Entity, EEventName.OnActorInOutRangeLocal, OnActorOverlapCallback))
		{
			EventSystem.Instance.RemoveWithTarget<bool, AActor>(((EntityComponent)this).Entity, EEventName.OnActorInOutRangeLocal, OnActorOverlapCallback);
		}
		if (CollisionActor != null)
		{
			((FSparseDelegate)CollisionActor.OnActorHit).Clear();
			CollisionActor = null;
		}
		if (ProgressTimer != null)
		{
			TimerSystem.Instance.Remove(ProgressTimer);
			ProgressTimer = null;
		}
		if (EventSystem.Instance.Has<bool>(EEventName.OnPlayerFollowerEnableChange, OnPlayerFollowerEnableChange))
		{
			EventSystem.Instance.Remove<bool>(EEventName.OnPlayerFollowerEnableChange, OnPlayerFollowerEnableChange);
		}
		return true;
	}

	private void OnActorOverlapCallback(bool isEnter, AActor actor)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (actor != RoleTriggerController.Instance.GetMyRoleTrigger())
		{
			return;
		}
		if (QuantumDoorStaticMeshComp == null)
		{
			GetStaticMeshComponent();
			if (QuantumDoorStaticMeshComp == null)
			{
				return;
			}
		}
		if (isEnter)
		{
			if (!EventSystem.Instance.Has<bool>(EEventName.OnPlayerFollowerEnableChange, OnPlayerFollowerEnableChange))
			{
				EventSystem.Instance.Add<bool>(EEventName.OnPlayerFollowerEnableChange, OnPlayerFollowerEnableChange);
			}
			bool flag = CheckFollowShooterActive();
			((UMeshComponent)QuantumDoorStaticMeshComp).SetScalarParameterValueOnMaterials(PassableParamName ?? FNameUtil.NONE, (float)(flag ? 1 : 0));
		}
		else
		{
			if (EventSystem.Instance.Has<bool>(EEventName.OnPlayerFollowerEnableChange, OnPlayerFollowerEnableChange))
			{
				EventSystem.Instance.Remove<bool>(EEventName.OnPlayerFollowerEnableChange, OnPlayerFollowerEnableChange);
			}
			((UMeshComponent)QuantumDoorStaticMeshComp).SetScalarParameterValueOnMaterials(PassableParamName ?? FNameUtil.NONE, 0f);
		}
	}

	private void OnActorHitCallback(AActor? selfActor, AActor? otherActor, FVector hitPos, FHitResult hitResult)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		if (otherActor != Global.BaseCharacter.CharacterActorComponent.Owner || ProgressTimer != null)
		{
			return;
		}
		if (QuantumDoorStaticMeshComp == null)
		{
			GetStaticMeshComponent();
			if (QuantumDoorStaticMeshComp == null)
			{
				return;
			}
		}
		Progress = 0f;
		FVectorDouble actorLocation = Global.BaseCharacter.CharacterActorComponent.ActorLocation;
		FVector val = actorLocation.ToVector();
		((UMeshComponent)QuantumDoorStaticMeshComp).SetVectorParameterValueOnMaterials(HitPositionParamName ?? FNameUtil.NONE, val);
		AudioSystem.Instance.PostEvent("play_interact_space_station_role_dead", CollisionActor, (Nullable)null);
		ProgressTimer = TimerSystem.Instance.Forever((TTimerAction)((float delta) =>
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			if (Progress >= 1f)
			{
				TimerSystem.Instance.Remove(ProgressTimer);
				ProgressTimer = null;
			}
			else
			{
				Progress += delta / 1600f;
				Progress = Math.Min(Progress, 1f);
				((UMeshComponent)QuantumDoorStaticMeshComp).SetScalarParameterValueOnMaterials(DiffusionProgressParamName ?? FNameUtil.NONE, Progress);
			}
		}), 20f, 1f, (Stat)null, (string)null, true);
	}

	private void GetStaticMeshComponent()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (CollisionActor == null || !((UnrealObject)CollisionActor).IsValid())
		{
			AActor mainCollisionActor = ActorComp.GetMainCollisionActor();
			if (mainCollisionActor != null)
			{
				CollisionActor = mainCollisionActor;
				CollisionActor.OnActorHit.Add((Action<AActor, AActor, FVector, FHitResult>)OnActorHitCallback);
				if (QuantumDoorStaticMeshComp == null)
				{
					AActor? collisionActor = CollisionActor;
					UActorComponent obj = ((collisionActor != null) ? collisionActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass())) : null);
					UStaticMeshComponent val = (UStaticMeshComponent)(object)((obj is UStaticMeshComponent) ? obj : null);
					if (val != null)
					{
						QuantumDoorStaticMeshComp = val;
						return;
					}
				}
			}
		}
		Log.Instance.Error((ELogModule)74, (ELogAuthor)94, "[QuantumDoorComp] 静态网格体组件缺失", default(ReadOnlySpan<(string, object)>));
	}

	private void OnPlayerFollowerEnableChange(bool isEnable)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (QuantumDoorStaticMeshComp == null)
		{
			GetStaticMeshComponent();
			if (QuantumDoorStaticMeshComp == null)
			{
				return;
			}
		}
		EntityHandle playerFollowShooter = FollowUtils.GetPlayerFollowShooter(CreatureModel.Instance.GetPlayerId());
		if (!(!playerFollowShooter))
		{
			WorldEntity? entity = playerFollowShooter.Entity;
			bool flag = entity != null && ((Entity)entity).GetComponent<CreatureDataComponent>()?.SummonCfgId == 24000039;
			((UMeshComponent)QuantumDoorStaticMeshComp).SetScalarParameterValueOnMaterials(PassableParamName ?? FNameUtil.NONE, (float)((flag & isEnable) ? 1 : 0));
		}
	}

	private bool CheckFollowShooterActive()
	{
		if (FollowUtils.GetPlayerFollowHandler(CreatureModel.Instance.GetPlayerId(), EPlayerFollowerHandlerType.FollowShooter) is IPlayerFollowerFollowShooterHandler playerFollowerFollowShooterHandler && playerFollowerFollowShooterHandler.IsFollowShooterEnable())
		{
			EntityHandle? followShooter = playerFollowerFollowShooterHandler.GetFollowShooter();
			object obj;
			if (followShooter == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = followShooter.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
			}
			if (obj == null)
			{
				return false;
			}
			return ((CreatureDataComponent)obj).SummonCfgId == 24000039;
		}
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemQuantumDoorComponent sceneItemQuantumDoorComponent = (SceneItemQuantumDoorComponent)(object)componentTemplate;
		if (sceneItemQuantumDoorComponent.RangeComp == null)
		{
			RangeComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RangeComp), "RangeComp"))
		{
			return false;
		}
		if (sceneItemQuantumDoorComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemQuantumDoorComponent.CollisionActor == null)
		{
			CollisionActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CollisionActor), "CollisionActor"))
		{
			return false;
		}
		if (sceneItemQuantumDoorComponent.QuantumDoorStaticMeshComp == null)
		{
			QuantumDoorStaticMeshComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)QuantumDoorStaticMeshComp), "QuantumDoorStaticMeshComp"))
		{
			return false;
		}
		if (sceneItemQuantumDoorComponent.ProgressTimer == null)
		{
			ProgressTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ProgressTimer), "ProgressTimer"))
		{
			return false;
		}
		Progress = sceneItemQuantumDoorComponent.Progress;
		PassableParamName = sceneItemQuantumDoorComponent.PassableParamName;
		HitPositionParamName = sceneItemQuantumDoorComponent.HitPositionParamName;
		DiffusionProgressParamName = sceneItemQuantumDoorComponent.DiffusionProgressParamName;
		return true;
	}
}
