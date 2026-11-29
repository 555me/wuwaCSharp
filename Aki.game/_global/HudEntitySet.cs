using System.Collections.Generic;

public class HudEntitySet
{
	private List<HudEntityData> HudUnitEntityList = new List<HudEntityData>();

	private Dictionary<long, HudEntityData> HudUnitEntityMap = new Dictionary<long, HudEntityData>();

	public void Initialize()
	{
	}

	public void Clear()
	{
		HudUnitEntityList.Clear();
		HudUnitEntityMap.Clear();
	}

	public HudEntityData Add(Entity entity)
	{
		HudEntityData hudEntityData = new HudEntityData();
		hudEntityData.Initialize(entity);
		HudUnitEntityMap[((ObjectBase)entity).Id] = hudEntityData;
		HudUnitEntityList.Add(hudEntityData);
		return hudEntityData;
	}

	public void Remove(Entity entity)
	{
		HudEntityData byEntity = GetByEntity(entity);
		if (byEntity != null)
		{
			byEntity.Destroy();
			HudUnitEntityList.Remove(byEntity);
			HudUnitEntityMap.Remove(((ObjectBase)entity).Id);
		}
	}

	public int Num()
	{
		return HudUnitEntityList.Count;
	}

	public HudEntityData? GetByEntity(Entity entity)
	{
		HudUnitEntityMap.TryGetValue(((ObjectBase)entity).Id, out HudEntityData value);
		return value;
	}

	public HudEntityData? GetByEntityId(long entityId)
	{
		HudUnitEntityMap.TryGetValue(entityId, out HudEntityData value);
		return value;
	}

	public List<HudEntityData> GetAll()
	{
		return HudUnitEntityList;
	}
}
