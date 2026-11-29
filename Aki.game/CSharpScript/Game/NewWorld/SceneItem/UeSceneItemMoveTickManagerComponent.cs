using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class UeSceneItemMoveTickManagerComponent : EntityComponent
{
	private SceneItemActorComponent? ActorComp;

	private UKuroSceneItemMoveComponent? MoveComponent;

	private readonly HashSet<Entity> StandOnEntity = new HashSet<Entity>();

	private int LastTickTime = -1;

	private bool NeedTickOutside;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		FName groupName = ((EntityComponent)this).Entity.GameBudgetConfig.GroupName;
		Nullable dynamicFName = FNameUtil.GetDynamicFName("MoveSceneItemEntity");
		if (dynamicFName.HasValue && groupName == dynamicFName.GetValueOrDefault())
		{
			NeedTickOutside = true;
		}
		UActorComponent componentByClass = ActorComp.Owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroSceneItemMoveComponent.StaticClass()));
		MoveComponent = (UKuroSceneItemMoveComponent?)(object)((componentByClass is UKuroSceneItemMoveComponent) ? componentByClass : null);
		UKuroSceneItemMoveComponent? moveComponent = MoveComponent;
		if (moveComponent == null || !((UnrealObject)moveComponent).IsValid())
		{
			AActor? owner = ActorComp.Owner;
			TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(UKuroSceneItemMoveComponent.StaticClass());
			FTransform val2 = new FTransform();
			UActorComponent val3 = owner.AddComponentByClass(val, false, ref val2, false, default(FName));
			MoveComponent = (UKuroSceneItemMoveComponent?)(object)((val3 is UKuroSceneItemMoveComponent) ? val3 : null);
			UKuroSceneItemMoveComponent? moveComponent2 = MoveComponent;
			FVectorDouble val4 = ActorComp.ActorGravityDirectProxy.ToUeVector(false);
			moveComponent2.Kuro_SetGravityDirect(FVectorDouble.op_Implicit(ref val4));
			MoveComponent.SetTickingMoveEnable(false);
			if (NeedTickOutside)
			{
				((UActorComponent)MoveComponent).SetKuroOnlyTickOutside(true);
			}
		}
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.OnChangeBasedPlatform, OnChangeBasedMovementActor);
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.OnChangeBasedPlatform, OnChangeBasedMovementActor);
		return true;
	}

	private void OnChangeBasedMovementActor(Entity entity, bool isEnter)
	{
		if (isEnter)
		{
			StandOnEntity.Add(entity);
		}
		else if (entity.GetComponent<CharacterDriveVehicleComponent>()?.VehicleEntity != ((EntityComponent)this).Entity)
		{
			StandOnEntity.Remove(entity);
		}
	}

	public void TickMovement(float delta, bool bForceTick = false)
	{
		if (!bForceTick && (!NeedTickOutside || LastTickTime >= Time.Instance.Frame))
		{
			return;
		}
		UKuroSceneItemMoveComponent? moveComponent = MoveComponent;
		if (moveComponent == null || !((UnrealObject)moveComponent).IsValid())
		{
			return;
		}
		UKuroSceneItemMoveComponent? moveComponent2 = MoveComponent;
		if (moveComponent2 != null)
		{
			((UActorComponent)moveComponent2).KuroTickComponentOutside(delta * 0.001f);
		}
		ActorComp?.ResetAllCachedTime();
		foreach (Entity item in StandOnEntity)
		{
			item.GetComponent<BaseActorComponent>()?.ResetAllCachedTime();
		}
		LastTickTime = Time.Instance.Frame;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		UeSceneItemMoveTickManagerComponent ueSceneItemMoveTickManagerComponent = (UeSceneItemMoveTickManagerComponent)(object)componentTemplate;
		if (ueSceneItemMoveTickManagerComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (ueSceneItemMoveTickManagerComponent.MoveComponent == null)
		{
			MoveComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComponent), "MoveComponent"))
		{
			return false;
		}
		if (ueSceneItemMoveTickManagerComponent.StandOnEntity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<Entity>(StandOnEntity), "StandOnEntity"))
		{
			return false;
		}
		LastTickTime = ueSceneItemMoveTickManagerComponent.LastTickTime;
		NeedTickOutside = ueSceneItemMoveTickManagerComponent.NeedTickOutside;
		return true;
	}
}
