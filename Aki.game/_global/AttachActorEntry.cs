using System;
using System.Collections.Generic;
using UnrealEngine;

public class AttachActorEntry
{
	private int AttachActorId;

	private readonly Dictionary<AActor, int> ActorKeyMap = new Dictionary<AActor, int>();

	private readonly CustomMap<int, AttachActorItem> ActorMap = new CustomMap<int, AttachActorItem>();

	public bool AddAttachActorItem(int id, int entityId, AActor actor, AActor parentActor, string reason, EDetachType detachType)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (ActorKeyMap.ContainsKey(actor))
		{
			return false;
		}
		ActorKeyMap[actor] = ++AttachActorId;
		AttachActorItem value = new AttachActorItem
		{
			Id = id,
			EntityId = entityId,
			Reason = reason,
			Actor = actor,
			Name = ((UnrealUObject)actor).GetName(),
			ParentActorName = ((UnrealUObject)parentActor).GetName(),
			DetachType = detachType
		};
		if (GlobalData.IsPlayInEditor)
		{
			Nullable dynamicFName = FNameUtil.GetDynamicFName($"AttachId: {id}");
			if (dynamicFName.HasValue)
			{
				actor.Tags.Add(dynamicFName.Value);
			}
		}
		ActorMap.Set(AttachActorId, value);
		return true;
	}

	public AttachActorItem? GetAttachActorItem(AActor actor)
	{
		if (!ActorKeyMap.TryGetValue(actor, out var value))
		{
			return null;
		}
		return ActorMap.Get(value);
	}

	public IReadOnlyList<AttachActorItem> GetAttachActorItems()
	{
		return ActorMap.GetItems();
	}

	public int Size()
	{
		return ActorKeyMap.Count;
	}

	public bool RemoveAttachActorItem(AActor actor)
	{
		if (!ActorKeyMap.Remove(actor, out var value))
		{
			return false;
		}
		return ActorMap.Remove(value);
	}

	public void Clear()
	{
		AttachActorId = 0;
		ActorKeyMap.Clear();
		ActorMap.Clear();
	}
}
