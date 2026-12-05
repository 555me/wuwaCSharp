using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

public class AiPerceptionEvents
{
	private readonly List<int> AiHateAddEntities = new List<int>();

	private readonly List<int> AiHateRemoveEntities = new List<int>();

	private readonly List<int> AiHateRemoveEntityIds = new List<int>();

	private readonly List<int> AiPerceptionAddEntities = new List<int>();

	private readonly List<int> AiPerceptionRemoveEntities = new List<int>();

	private readonly List<int> AiPerceptionRemoveEntityIds = new List<int>();

	private readonly List<int> AiHateOutRangeEntities = new List<int>();

	private readonly TArray<AActor> AiHateAddActors = new TArray<AActor>();

	private readonly TArray<AActor> AiHateRemoveActors = new TArray<AActor>();

	private readonly TArray<int> AiHateRemoveActorIds = new TArray<int>();

	private readonly TArray<AActor> AiPerceptionAddActors = new TArray<AActor>();

	private readonly TArray<AActor> AiPerceptionRemoveActors = new TArray<AActor>();

	private readonly TArray<int> AiPerceptionRemoveActorIds = new TArray<int>();

	private readonly TArray<AActor> EmptyActors = new TArray<AActor>();

	private readonly TArray<int> EmptyActorIds = new TArray<int>();

	private readonly TArray<AActor> AiHateOutRangeAddActors = new TArray<AActor>();

	private readonly List<UKuroPerceptionEventBinder> HateEvents = new List<UKuroPerceptionEventBinder>();

	private readonly List<UKuroPerceptionEventBinder> PerceptionEvents = new List<UKuroPerceptionEventBinder>();

	private readonly List<UKuroPerceptionEventBinder> HateOutRangeEvents = new List<UKuroPerceptionEventBinder>();

	private readonly AiController AiController;

	private bool IncludeFriend = true;

	private bool IncludeEnemy = true;

	private bool IncludeNeutral = true;

	private UKuroActorEventBinder? DestroyEvent;

	private float DestroyEventListenSizeSquared;

	private readonly HashSet<int> BroadcastSet = new HashSet<int>();

	public AiPerceptionEvents(AiController aiController)
	{
		AiController = aiController;
	}

	private void OnSceneItemDestroy(Entity entity)
	{
		BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
		if (component != null && ((EntityComponent)component).Valid && Vector.DistSquared(AiController.CharActorComp.ActorLocationProxy, component.ActorLocationProxy) < (double)DestroyEventListenSizeSquared && !BroadcastSet.Contains(((ObjectBase)((EntityComponent)component).Entity).Id))
		{
			BroadcastSet.Add(((ObjectBase)((EntityComponent)component).Entity).Id);
			DestroyEvent.Callback.Broadcast(component.Owner, true);
		}
	}

	public void Clear(bool force = false)
	{
		AiHateAddEntities.Clear();
		AiHateRemoveEntities.Clear();
		AiHateRemoveEntityIds.Clear();
		AiPerceptionAddEntities.Clear();
		AiPerceptionRemoveEntities.Clear();
		AiPerceptionRemoveEntityIds.Clear();
		AiHateOutRangeEntities.Clear();
		AiHateAddActors.Empty(true);
		AiHateRemoveActors.Empty(true);
		AiHateRemoveActorIds.Empty(true);
		AiPerceptionAddActors.Empty(true);
		AiPerceptionRemoveActors.Empty(true);
		AiPerceptionRemoveActorIds.Empty(true);
		AiHateOutRangeAddActors.Empty(true);
		if (force)
		{
			HateEvents.Clear();
			PerceptionEvents.Clear();
			HateOutRangeEvents.Clear();
			if (DestroyEvent != null)
			{
				EventSystem.Instance.Remove(EEventName.OnSceneItemDurabilityEmpty, (Delegate)new Action<Entity>(OnSceneItemDestroy));
				DestroyEvent = null;
				BroadcastSet.Clear();
			}
		}
	}

	public void TickPerception()
	{
		if (PerceptionEvents.Count != 0)
		{
			CallPerception();
		}
	}

	public void TickHate()
	{
		if (HateOutRangeEvents.Count > 0)
		{
			CallHateOutRange();
		}
		if (HateEvents.Count > 0)
		{
			CallHate();
		}
	}

	private void CallHateOutRange()
	{
		foreach (int aiHateAddEntity in AiHateAddEntities)
		{
			int num = AiHateOutRangeEntities.IndexOf(aiHateAddEntity);
			if (num != -1)
			{
				AiHateOutRangeEntities.RemoveAt(num);
			}
		}
		if (AiHateOutRangeEntities.Count <= 0)
		{
			return;
		}
		PrintBroadInfo("超出距离被伤害没添加仇恨事件广播", AiHateOutRangeEntities, null);
		MigrateActor(AiHateOutRangeEntities, AiHateOutRangeAddActors);
		foreach (UKuroPerceptionEventBinder hateOutRangeEvent in HateOutRangeEvents)
		{
			hateOutRangeEvent.Callback.Broadcast(ref AiHateOutRangeAddActors, ref EmptyActors, ref EmptyActorIds, 0);
		}
		AiHateOutRangeEntities.Clear();
		AiHateOutRangeAddActors.Empty(true);
	}

	private void CallHate()
	{
		bool flag = AiHateAddEntities.Count > 0;
		bool flag2 = AiHateRemoveEntities.Count > 0;
		if (!(flag | flag2))
		{
			return;
		}
		int count = AiController.AiHateList.GetHatredMap().Count;
		if (!flag)
		{
			PrintBroadInfo("仇恨广播", null, AiHateRemoveEntities);
			MigrateActor(AiHateRemoveEntities, AiHateRemoveActors);
			MigrateActorIds(AiHateRemoveEntityIds, AiHateRemoveActorIds);
			foreach (UKuroPerceptionEventBinder hateEvent in HateEvents)
			{
				hateEvent.Callback.Broadcast(ref EmptyActors, ref AiHateRemoveActors, ref AiHateRemoveActorIds, count);
			}
			AiHateRemoveEntities.Clear();
			AiHateRemoveActors.Empty(true);
			AiHateRemoveEntityIds.Clear();
			AiHateRemoveActorIds.Empty(true);
			return;
		}
		if (!flag2)
		{
			PrintBroadInfo("仇恨广播", AiHateAddEntities, null);
			MigrateActor(AiHateAddEntities, AiHateAddActors);
			foreach (UKuroPerceptionEventBinder hateEvent2 in HateEvents)
			{
				hateEvent2.Callback.Broadcast(ref AiHateAddActors, ref EmptyActors, ref EmptyActorIds, count);
			}
			AiHateAddEntities.Clear();
			AiHateAddActors.Empty(true);
			return;
		}
		PrintBroadInfo("仇恨广播", AiHateAddEntities, AiHateRemoveEntities);
		MigrateActor(AiHateAddEntities, AiHateAddActors);
		MigrateActor(AiHateRemoveEntities, AiHateRemoveActors);
		MigrateActorIds(AiHateRemoveEntityIds, AiHateRemoveActorIds);
		foreach (UKuroPerceptionEventBinder hateEvent3 in HateEvents)
		{
			hateEvent3.Callback.Broadcast(ref AiHateAddActors, ref AiHateRemoveActors, ref AiHateRemoveActorIds, count);
		}
		AiHateAddEntities.Clear();
		AiHateRemoveEntities.Clear();
		AiHateAddActors.Empty(true);
		AiHateRemoveActors.Empty(true);
		AiHateRemoveEntityIds.Clear();
		AiHateRemoveActorIds.Empty(true);
	}

	private void CallPerception()
	{
		bool flag = AiPerceptionAddEntities.Count > 0;
		bool flag2 = AiPerceptionRemoveEntities.Count > 0;
		if (!(flag | flag2))
		{
			return;
		}
		int count = AiController.AiPerception.AllEnemies.Count;
		if (!flag)
		{
			PrintBroadInfo("感知广播", null, AiPerceptionRemoveEntities);
			MigrateActor(AiPerceptionRemoveEntities, AiPerceptionRemoveActors);
			MigrateActorIds(AiPerceptionRemoveEntityIds, AiPerceptionRemoveActorIds);
			foreach (UKuroPerceptionEventBinder perceptionEvent in PerceptionEvents)
			{
				perceptionEvent.Callback.Broadcast(ref EmptyActors, ref AiPerceptionRemoveActors, ref AiPerceptionRemoveActorIds, count);
			}
			AiPerceptionRemoveEntities.Clear();
			AiPerceptionRemoveActors.Empty(true);
			AiPerceptionRemoveEntityIds.Clear();
			AiPerceptionRemoveActorIds.Empty(true);
			return;
		}
		if (!flag2)
		{
			PrintBroadInfo("感知广播", AiPerceptionAddEntities, null);
			MigrateActor(AiPerceptionAddEntities, AiPerceptionAddActors);
			foreach (UKuroPerceptionEventBinder perceptionEvent2 in PerceptionEvents)
			{
				perceptionEvent2.Callback.Broadcast(ref AiPerceptionAddActors, ref EmptyActors, ref EmptyActorIds, count);
			}
			AiPerceptionAddEntities.Clear();
			AiPerceptionAddActors.Empty(true);
			return;
		}
		PrintBroadInfo("感知广播", AiPerceptionAddEntities, AiPerceptionRemoveEntities);
		MigrateActor(AiPerceptionAddEntities, AiPerceptionAddActors);
		MigrateActor(AiPerceptionRemoveEntities, AiPerceptionRemoveActors);
		MigrateActorIds(AiPerceptionRemoveEntityIds, AiPerceptionRemoveActorIds);
		foreach (UKuroPerceptionEventBinder perceptionEvent3 in PerceptionEvents)
		{
			perceptionEvent3.Callback.Broadcast(ref AiPerceptionAddActors, ref AiPerceptionRemoveActors, ref AiPerceptionRemoveActorIds, count);
		}
		AiPerceptionAddEntities.Clear();
		AiPerceptionRemoveEntities.Clear();
		AiPerceptionAddActors.Empty(true);
		AiPerceptionRemoveActors.Empty(true);
		AiPerceptionRemoveEntityIds.Clear();
		AiPerceptionRemoveActorIds.Empty(true);
	}

	private void MigrateActor(List<int> entities, TArray<AActor> outActors)
	{
		foreach (int entity in entities)
		{
			Entity val = EntitySystem.Instance.Get<Entity>(entity);
			if (val != null && val.Active && ((ObjectBase)val).Valid)
			{
				AActor val2 = val.GetComponent<BaseActorComponent>()?.Owner;
				if (val2 != null)
				{
					outActors.Add(val2);
				}
			}
		}
		entities.Clear();
	}

	private void MigrateActorIds(List<int> entityIds, TArray<int> outIds)
	{
		foreach (int entityId in entityIds)
		{
			outIds.Add(entityId);
		}
	}

	public void AddAiHateEvent(UKuroPerceptionEventBinder handler)
	{
		if (HateEvents.Contains(handler))
		{
			return;
		}
		if (AiController.AiHateList != null)
		{
			foreach (KeyValuePair<int, HatredItem> item in AiController.AiHateList.GetHatredMap())
			{
				AiController.AiPerceptionEvents.CollectAiHateEventById(addOrRemove: true, item.Key);
			}
		}
		HateEvents.Add(handler);
	}

	private void CollectEvent(bool addOrRemove, Entity entity, List<int> addEntities, List<int> removeEntities)
	{
		if (addOrRemove && addEntities != null)
		{
			int num = removeEntities.IndexOf(((ObjectBase)entity).Id);
			if (num != -1)
			{
				removeEntities.RemoveAt(num);
				addEntities.Add(((ObjectBase)entity).Id);
			}
			else if (!addEntities.Contains(((ObjectBase)entity).Id))
			{
				addEntities.Add(((ObjectBase)entity).Id);
			}
			return;
		}
		if (addEntities != null)
		{
			int num2 = addEntities.IndexOf(((ObjectBase)entity).Id);
			if (num2 != -1)
			{
				addEntities.RemoveAt(num2);
				removeEntities.Add(((ObjectBase)entity).Id);
				return;
			}
		}
		if (!removeEntities.Contains(((ObjectBase)entity).Id))
		{
			removeEntities.Add(((ObjectBase)entity).Id);
		}
	}

	private void CollectEventById(bool addOrRemove, int entity, List<int>? addEntities, List<int> removeEntities)
	{
		if (addOrRemove && addEntities != null)
		{
			int num = removeEntities.IndexOf(entity);
			if (num != -1)
			{
				removeEntities.RemoveAt(num);
				addEntities.Add(entity);
			}
			else if (!addEntities.Contains(entity))
			{
				addEntities.Add(entity);
			}
			return;
		}
		if (addEntities != null)
		{
			int num2 = addEntities.IndexOf(entity);
			if (num2 != -1)
			{
				addEntities.RemoveAt(num2);
				removeEntities.Add(entity);
				return;
			}
		}
		if (!removeEntities.Contains(entity))
		{
			removeEntities.Add(entity);
		}
	}

	public void CollectAiHateEvent(bool addOrRemove, Entity entity)
	{
		CollectEvent(addOrRemove, entity, AiHateAddEntities, AiHateRemoveEntities);
	}

	public void CollectAiHateEventById(bool addOrRemove, int entityId)
	{
		CollectEventById(addOrRemove, entityId, AiHateAddEntities, AiHateRemoveEntityIds);
	}

	public void AddAiHateOutRangeEvent(UKuroPerceptionEventBinder handler)
	{
		if (!HateOutRangeEvents.Contains(handler))
		{
			HateOutRangeEvents.Add(handler);
		}
	}

	public void CollectAiHateOutRangeEvent(Entity entity)
	{
		if (!AiHateOutRangeEntities.Contains(((ObjectBase)entity).Id))
		{
			AiHateOutRangeEntities.Add(((ObjectBase)entity).Id);
		}
	}

	public void AddAiPerceptionEvent(UKuroPerceptionEventBinder handler, bool includeFriend, bool includeEnemy, bool includeNeutral)
	{
		if (PerceptionEvents.Contains(handler))
		{
			return;
		}
		IncludeFriend = includeFriend;
		IncludeEnemy = includeEnemy;
		IncludeNeutral = includeNeutral;
		if (AiController.AiPerception != null)
		{
			foreach (int allEnemy in AiController.AiPerception.AllEnemies)
			{
				AiController.AiPerceptionEvents.CollectAiPerceptionEventById(addOrRemove: true, allEnemy, ERelation.Enemy);
			}
		}
		PerceptionEvents.Add(handler);
	}

	public void SetPerceptionEventState(bool includeFriend, bool includeEnemy, bool includeNeutral)
	{
		IncludeFriend = includeFriend;
		IncludeEnemy = includeEnemy;
		IncludeNeutral = includeNeutral;
	}

	public void CollectAiPerceptionEventByActorComp(bool addOrRemove, BaseActorComponent actorComp, ERelation relation)
	{
		switch (relation)
		{
		case ERelation.Friend:
			if (!IncludeFriend)
			{
				return;
			}
			break;
		case ERelation.Enemy:
			if (!IncludeEnemy)
			{
				return;
			}
			break;
		default:
			if (!IncludeNeutral)
			{
				return;
			}
			break;
		}
		CollectEvent(addOrRemove, ((EntityComponent)actorComp).Entity, AiPerceptionAddEntities, AiPerceptionRemoveEntities);
	}

	public void CollectAiPerceptionEventById(bool addOrRemove, int id, ERelation relation)
	{
		switch (relation)
		{
		case ERelation.Friend:
			if (!IncludeFriend)
			{
				return;
			}
			break;
		case ERelation.Enemy:
			if (!IncludeEnemy)
			{
				return;
			}
			break;
		default:
			if (!IncludeNeutral)
			{
				return;
			}
			break;
		}
		CollectEventById(addOrRemove, id, AiPerceptionAddEntities, AiPerceptionRemoveEntities);
	}

	public void CollectAiRemovePerceptionEventByEntityId(bool addOrRemove, int entityId, ERelation relation)
	{
		switch (relation)
		{
		case ERelation.Friend:
			if (!IncludeFriend)
			{
				return;
			}
			break;
		case ERelation.Enemy:
			if (!IncludeEnemy)
			{
				return;
			}
			break;
		default:
			if (!IncludeNeutral)
			{
				return;
			}
			break;
		}
		CollectEventById(addOrRemove, entityId, null, AiPerceptionRemoveEntityIds);
	}

	public void AddSceneItemDestroyEvent(float distance, UKuroActorEventBinder eventBinder)
	{
		if (DestroyEvent == null)
		{
			EventSystem.Instance.Add(EEventName.OnSceneItemDurabilityEmpty, (Delegate)new Action<Entity>(OnSceneItemDestroy));
		}
		DestroyEvent = eventBinder;
		DestroyEventListenSizeSquared = distance * distance;
	}

	public void RemoveSceneItemDestroyEvent(UKuroActorEventBinder eventBinder)
	{
		EventSystem.Instance.Remove(EEventName.OnSceneItemDurabilityEmpty, (Delegate)new Action<Entity>(OnSceneItemDestroy));
		DestroyEvent = null;
		BroadcastSet.Clear();
	}

	public void ForceTriggerSceneItemDestroyEvent(AActor actor)
	{
		UKuroActorEventBinder? destroyEvent = DestroyEvent;
		if (destroyEvent != null && ((UnrealObject)destroyEvent).IsValid())
		{
			DestroyEvent.Callback.Broadcast(actor, true);
		}
	}

	public void OnSenseSceneItem(BaseActorComponent otherActorComp)
	{
		if (DestroyEvent != null && !BroadcastSet.Contains(((ObjectBase)((EntityComponent)otherActorComp).Entity).Id))
		{
			DurabilityComponent component = ((EntityComponent)otherActorComp).Entity.GetComponent<DurabilityComponent>();
			if (component != null && ((EntityComponent)component).Valid && component.IsDestroyed)
			{
				BroadcastSet.Add(((ObjectBase)((EntityComponent)otherActorComp).Entity).Id);
				DestroyEvent.Callback.Broadcast(otherActorComp.Owner, true);
			}
		}
	}

	private void PrintBroadInfo(string info, List<int>? addIds, List<int>? removeIds)
	{
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)AiController.CharActorComp).Entity;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("addIds", addIds);
		buffer[1] = ("removeIds:", removeIds);
		instance.Info(CombatLog.EDebugModule.Ai, entity, info, buffer);
	}
}
