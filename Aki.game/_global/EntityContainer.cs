using System.Collections.Generic;

public class EntityContainer
{
	public readonly CustomMap<long, EntityHandle?> EntityMap = new CustomMap<long, EntityHandle>();

	public readonly Dictionary<int, long> EntityIdMap = new Dictionary<int, long>();

	public readonly Dictionary<int, long> PbDataIdMap = new Dictionary<int, long>();

	public bool AddEntity(long creatureDataId, EntityHandle handle)
	{
		if (EntityMap.Contains(creatureDataId))
		{
			return false;
		}
		EntityMap.Set(creatureDataId, handle);
		EntityIdMap.Add(handle.Id, creatureDataId);
		return true;
	}

	public bool RemoveEntity(long creatureDataId)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		EntityHandle entityHandle = EntityMap.Get(creatureDataId);
		if (entityHandle == null)
		{
			return false;
		}
		EntityMap.Remove(creatureDataId);
		EntityIdMap.Remove(entityHandle.Id);
		if ((int)entityHandle.ConfigType == 1)
		{
			PbDataIdMap.Remove(entityHandle.PbDataId);
		}
		return true;
	}

	public EntityHandle? GetEntity(long creatureDataId)
	{
		return EntityMap.Get(creatureDataId);
	}

	public bool ExistEntity(long creatureDataId)
	{
		return EntityMap.Contains(creatureDataId);
	}

	public EntityHandle? GetEntityById(int entityId)
	{
		if (!EntityIdMap.TryGetValue(entityId, out var value))
		{
			return null;
		}
		return EntityMap.Get(value);
	}

	public EntityHandle? GetEntityByPbDataId(int pbDataId)
	{
		if (!PbDataIdMap.TryGetValue(pbDataId, out var value))
		{
			return null;
		}
		return EntityMap.Get(value);
	}

	public void CheckSetPrefabEntity(EntityHandle handle)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		if (component != null && (int)component.GetEntityConfigType() == 1)
		{
			PbDataIdMap[component.GetPbDataId()] = component.GetCreatureDataId();
		}
	}

	public long GetCreatureDataIdByPbDataId(int pbDataId)
	{
		return PbDataIdMap.GetValueOrDefault(pbDataId, 0L);
	}

	public EntityHandle PopEntity()
	{
		EntityHandle byIndex = EntityMap.GetByIndex(0);
		if (byIndex == null)
		{
			return null;
		}
		RemoveEntity(byIndex.CreatureDataId);
		return byIndex;
	}

	public EntityHandle? PeekEntity()
	{
		return EntityMap.GetByIndex(0);
	}

	public IReadOnlyList<EntityHandle> GetAllEntities()
	{
		return EntityMap.GetItems();
	}

	public int Size()
	{
		return EntityMap.Size();
	}

	public void Clear()
	{
		EntityMap.Clear();
		EntityIdMap.Clear();
		PbDataIdMap.Clear();
	}
}
