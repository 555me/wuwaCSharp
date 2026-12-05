using System.Collections.Generic;
using Aki.Protocol;

public class CreatureDensityContainer
{
	protected readonly List<Dictionary<long, CreatureDensityItem>> DensityArray = new List<Dictionary<long, CreatureDensityItem>>();

	protected readonly Dictionary<long, CreatureDensityItem> CreatureDensityMap = new Dictionary<long, CreatureDensityItem>();

	protected readonly Dictionary<int, CreatureDensityItem> PbDataDensityMap = new Dictionary<int, CreatureDensityItem>();

	public Dictionary<long, CreatureDensityItem> GetLevel(int level)
	{
		while (DensityArray.Count <= level)
		{
			DensityArray.Add(new Dictionary<long, CreatureDensityItem>());
		}
		return DensityArray[level];
	}

	public CreatureDensityItem? GetItem(long creatureDataId)
	{
		return CreatureDensityMap.GetValueOrDefault(creatureDataId);
	}

	public CreatureDensityItem GetItemByPbDataId(int pbDataId)
	{
		if (!PbDataDensityMap.TryGetValue(pbDataId, out CreatureDensityItem value))
		{
			return null;
		}
		return value;
	}

	public CreatureDensityItem AddItem(long creatureDataId, int densityLevel, EntityPb entityData)
	{
		CreatureDensityItem creatureDensityItem = new CreatureDensityItem(creatureDataId, densityLevel, entityData);
		CreatureDensityMap[creatureDataId] = creatureDensityItem;
		PbDataDensityMap[entityData.ConfigId] = creatureDensityItem;
		while (DensityArray.Count <= creatureDensityItem.DensityLevel)
		{
			DensityArray.Add(new Dictionary<long, CreatureDensityItem>());
		}
		DensityArray[creatureDensityItem.DensityLevel][creatureDataId] = creatureDensityItem;
		return creatureDensityItem;
	}

	public CreatureDensityItem? RemoveItem(long creatureDataId)
	{
		if (!CreatureDensityMap.TryGetValue(creatureDataId, out CreatureDensityItem value))
		{
			return null;
		}
		CreatureDensityMap.Remove(creatureDataId);
		PbDataDensityMap.Remove(value.EntityData.ConfigId);
		DensityArray[value.DensityLevel].Remove(creatureDataId);
		return value;
	}

	public void Clear()
	{
		CreatureDensityMap.Clear();
		PbDataDensityMap.Clear();
		foreach (Dictionary<long, CreatureDensityItem> item in DensityArray)
		{
			item.Clear();
		}
	}
}
