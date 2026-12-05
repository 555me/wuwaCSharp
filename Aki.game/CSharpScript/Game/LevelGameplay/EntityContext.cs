using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay;

public class EntityContext : GeneralContext
{
	public int? EntityId = 0;

	public bool ClientExecuteActions;

	public string? SequencePath;

	private Dictionary<int, int>? SubParamMap;

	public EntityContext()
	{
		Type = EGeneralContextType.Entity;
	}

	public override void Reset()
	{
		EntityId = 0;
	}

	public static EntityContext Create(int entityId = 0, Nullable subType = null)
	{
		EntityContext obj = GeneralContext.GetObj(EGeneralContextType.Entity, subType, () => new EntityContext()) as EntityContext;
		obj.EntityId = entityId;
		return obj;
	}

	public void AddSubParam(int key, int value)
	{
		if (SubParamMap == null)
		{
			SubParamMap = new Dictionary<int, int>();
		}
		SubParamMap[key] = value;
	}

	public int? GetSubParam(int key)
	{
		if (SubParamMap != null && SubParamMap.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}
}
