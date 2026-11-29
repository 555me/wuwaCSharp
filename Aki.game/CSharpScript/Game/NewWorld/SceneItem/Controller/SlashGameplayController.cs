using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.NewWorld.SceneItem.Controller;

[Controller(0)]
public class SlashGameplayController : ControllerBase
{
	private readonly HashSet<HashSet<Entity>> SameGroupEntitiesArray = new HashSet<HashSet<Entity>>();

	private readonly HashSet<Entity> BeAimEntities = new HashSet<Entity>();

	private readonly HashSet<Entity> PendingAimEntities = new HashSet<Entity>();

	private static SlashGameplayController? _Instance;

	public static SlashGameplayController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<Entity, bool>(EEventName.OnEntityBeSlashAim, OnEntityBeSlashAim);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove<Entity, bool>(EEventName.OnEntityBeSlashAim, OnEntityBeSlashAim);
		SameGroupEntitiesArray.Clear();
		BeAimEntities.Clear();
		PendingAimEntities.Clear();
		return true;
	}

	private void OnEntityBeSlashAim(Entity entity, bool isExist)
	{
		bool flag = false;
		foreach (HashSet<Entity> item in SameGroupEntitiesArray)
		{
			if (item.Contains(entity))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
			if (component == null || !component.GetRemoveState())
			{
				PendingAimEntities.Add(entity);
				return;
			}
		}
		if (isExist)
		{
			BeAimEntities.Add(entity);
		}
		else
		{
			BeAimEntities.Remove(entity);
		}
	}

	public bool CheckGroups()
	{
		if (BeAimEntities.Count == 0)
		{
			return true;
		}
		foreach (HashSet<Entity> item in SameGroupEntitiesArray)
		{
			bool flag = true;
			foreach (Entity item2 in item)
			{
				if (!BeAimEntities.Contains(item2))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	public void AddGroupEntities(HashSet<Entity> entities)
	{
		SameGroupEntitiesArray.Add(entities);
		HashSet<Entity> hashSet = new HashSet<Entity>();
		foreach (Entity pendingAimEntity in PendingAimEntities)
		{
			if (entities.Contains(pendingAimEntity))
			{
				BeAimEntities.Add(pendingAimEntity);
				hashSet.Add(pendingAimEntity);
			}
		}
		foreach (Entity item in hashSet)
		{
			PendingAimEntities.Remove(item);
		}
	}

	public void RemoveGroupEntities(HashSet<Entity> entities)
	{
		SameGroupEntitiesArray.Remove(entities);
	}

	public static SlashGameplayController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new SlashGameplayController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SlashGameplayController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
