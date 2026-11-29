using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Elevator;

internal sealed class GamePlayElevatorPassByNpcHandler
{
	private const string NpcAttachReason = "GamePlayElevatorComponent.NpcAttach";

	private readonly Dictionary<int, EntityHandle> AttachedNpcs = new Dictionary<int, EntityHandle>();

	private readonly Entity ElevatorEntity;

	private bool IsTransportingNpcs;

	public GamePlayElevatorPassByNpcHandler(Entity elevatorEntity)
	{
		ElevatorEntity = elevatorEntity;
	}

	public void HandleMovingStateChange(bool isMoving)
	{
		IsTransportingNpcs = isMoving;
		if (isMoving)
		{
			AttachNpcsInRange();
		}
	}

	private void AttachNpcsInRange()
	{
		RangeComponent component = ElevatorEntity.GetComponent<RangeComponent>();
		object obj;
		if (component != null)
		{
			RangeComponent rangeComponent = component;
			IEnumerable<KeyValuePair<int, EntityHandle>> entitiesInRangeLocal = rangeComponent.GetEntitiesInRangeLocal();
			obj = ((entitiesInRangeLocal != null) ? NoLinq.ToDictionary<int, EntityHandle>(entitiesInRangeLocal) : null);
		}
		else
		{
			obj = null;
		}
		Dictionary<int, EntityHandle> dictionary = (Dictionary<int, EntityHandle>)obj;
		if (dictionary == null)
		{
			return;
		}
		foreach (EntityHandle value in dictionary.Values)
		{
			TryAttachNpc(value);
		}
	}

	public void HandleOverlap(bool isEnter, EntityHandle handle)
	{
		if (isEnter)
		{
			TryAttachNpc(handle);
		}
		else if (!IsTransportingNpcs)
		{
			TryDetachNpc(handle);
		}
	}

	public void DetachAllNpcs()
	{
		if (AttachedNpcs.Count == 0)
		{
			return;
		}
		foreach (EntityHandle value in AttachedNpcs.Values)
		{
			DetachNpc(value);
		}
		AttachedNpcs.Clear();
	}

	private void TryAttachNpc(EntityHandle handle)
	{
		AActor val = ElevatorEntity.GetComponent<BaseActorComponent>()?.Owner;
		if (handle == null || !handle.Valid)
		{
			return;
		}
		WorldEntity entity = handle.Entity;
		if (AttachedNpcs.ContainsKey(handle.Id) || val == null || !((UnrealObject)val).IsValid() || ((entity != null) ? ((Entity)entity).GetComponent<NpcPasserbyComponent>() : null) == null)
		{
			return;
		}
		CharacterActorComponent component = ((Entity)entity).GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			return;
		}
		TsBaseCharacter actor = component.Actor;
		if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) == true)
		{
			BaseMoveComponent component2 = ((Entity)entity).GetComponent<BaseMoveComponent>();
			if (component2 != null)
			{
				component2.NeedRootMotionWhenAttached = true;
				component2.CharacterMovement.bKuroStopUpdateBasedMovement = true;
			}
			if (!AttachToActorController.Instance.AttachToActor((AActor?)(object)component.Actor, val, EDetachType.DestroyExternal, "GamePlayElevatorComponent.NpcAttach", null, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: true))
			{
				RestoreNpc(handle);
			}
			else
			{
				AttachedNpcs[handle.Id] = handle;
			}
		}
	}

	private void TryDetachNpc(EntityHandle handle)
	{
		if (handle != null && handle.Valid && AttachedNpcs.Remove(handle.Id, out EntityHandle value))
		{
			DetachNpc(value);
		}
	}

	private static void DetachNpc(EntityHandle entityHandle)
	{
		WorldEntity? entity = entityHandle.Entity;
		TsBaseCharacter tsBaseCharacter = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterActorComponent>()?.Actor);
		if (tsBaseCharacter != null && ((UnrealObject)tsBaseCharacter).IsValid())
		{
			AttachToActorController.Instance.DetachActor((AActor?)(object)tsBaseCharacter, destroy: false, "GamePlayElevatorComponent.NpcAttach", (EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
		}
		RestoreNpc(entityHandle);
	}

	private static void RestoreNpc(EntityHandle entityHandle)
	{
		if (entityHandle != null && entityHandle.Valid)
		{
			BaseMoveComponent component = ((Entity)entityHandle.Entity).GetComponent<BaseMoveComponent>();
			if (component != null)
			{
				component.NeedRootMotionWhenAttached = false;
				component.CharacterMovement.bKuroStopUpdateBasedMovement = false;
			}
		}
	}
}
