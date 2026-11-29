using System;
using System.Collections.Generic;
using UnrealEngine;

public class HudEntityData
{
	private Entity? Entity;

	private readonly List<ITagTask> TagCountChangeTaskList = new List<ITagTask>();

	public void Initialize(Entity entity)
	{
		Entity = entity;
	}

	public void Destroy()
	{
		Entity = null;
		ClearAllTagCountChangedCallback();
	}

	public T? GetComponent<T>() where T : EntityComponent
	{
		return Entity.GetComponent<T>();
	}

	public bool IsValid()
	{
		if (!ObjectSystem.Instance.IsValid((ObjectBase)(object)Entity))
		{
			return false;
		}
		if (CharacterController.Instance.GetCharacter(Entity) == null)
		{
			return false;
		}
		return true;
	}

	public int GetId()
	{
		return ((ObjectBase)Entity).Id;
	}

	public void ListenForTagAddOrRemove(int effectGameplayTag, BaseTagComponent.TTagSwitchedCallback callback)
	{
		BaseTagComponent component = GetComponent<BaseTagComponent>();
		if (component != null)
		{
			ITagTask tagTask = component.ListenForTagAddOrRemove(effectGameplayTag, callback);
			if (tagTask != null)
			{
				TagCountChangeTaskList.Add(tagTask);
			}
		}
	}

	public void ClearAllTagCountChangedCallback()
	{
		if (TagCountChangeTaskList == null)
		{
			return;
		}
		foreach (ITagTask tagCountChangeTask in TagCountChangeTaskList)
		{
			tagCountChangeTask.EndTask();
		}
		TagCountChangeTaskList.Clear();
	}

	public bool ContainsTagById(int tagId)
	{
		return GetComponent<BaseTagComponent>().HasTag(tagId);
	}

	public Vector GetLocationProxy()
	{
		return GetComponent<BaseActorComponent>().ActorLocationProxy;
	}

	public FVectorDouble GetLocation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GetComponent<BaseActorComponent>().ActorLocation;
	}

	public Nullable GetMonsterMatchType()
	{
		return GetComponent<CreatureDataComponent>().GetMonsterMatchType();
	}

	public int GetMonsterMatchTypeNumber()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		Nullable monsterMatchType = GetMonsterMatchType();
		if (!monsterMatchType.HasValue)
		{
			return 0;
		}
		return (int)monsterMatchType.Value;
	}

	public double GetDistanceSquaredTo(Vector location)
	{
		Vector locationProxy = GetLocationProxy();
		return Vector.DistSquared(location, locationProxy);
	}

	public Entity? GetEntity()
	{
		return Entity;
	}
}
