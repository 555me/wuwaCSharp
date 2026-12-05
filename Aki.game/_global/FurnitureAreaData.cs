using System;
using System.Collections.Generic;
using Aki.Config;

public class FurnitureAreaData
{
	private int AreaId;

	private int MapId;

	protected int Atmosphere;

	protected int MaxAtmosphere;

	protected Dictionary<int, FurnitureSceneSlotData> SceneSlotDataMap = new Dictionary<int, FurnitureSceneSlotData>();

	protected Dictionary<int, int> FurnitureUseCountMap = new Dictionary<int, int>();

	public bool UsePreset;

	public void DeepCopy(FurnitureAreaData other)
	{
		AreaId = other.AreaId;
		MapId = other.MapId;
		Atmosphere = other.Atmosphere;
		MaxAtmosphere = other.MaxAtmosphere;
		SceneSlotDataMap.Clear();
		foreach (KeyValuePair<int, FurnitureSceneSlotData> item in other.SceneSlotDataMap)
		{
			FurnitureSceneSlotData furnitureSceneSlotData = new FurnitureSceneSlotData();
			furnitureSceneSlotData.DeepCopy(item.Value);
			SceneSlotDataMap[item.Key] = furnitureSceneSlotData;
		}
		FurnitureUseCountMap.Clear();
		foreach (KeyValuePair<int, int> item2 in other.FurnitureUseCountMap)
		{
			FurnitureUseCountMap[item2.Key] = item2.Value;
		}
	}

	public bool Compare(FurnitureAreaData other)
	{
		if (AreaId != other.AreaId)
		{
			return false;
		}
		if (MapId != other.MapId)
		{
			return false;
		}
		if (Atmosphere != other.Atmosphere)
		{
			return false;
		}
		if (MaxAtmosphere != other.MaxAtmosphere)
		{
			return false;
		}
		if (SceneSlotDataMap.Count != other.SceneSlotDataMap.Count)
		{
			return false;
		}
		foreach (KeyValuePair<int, FurnitureSceneSlotData> item in SceneSlotDataMap)
		{
			if (!other.SceneSlotDataMap.TryGetValue(item.Key, out FurnitureSceneSlotData value))
			{
				return false;
			}
			if (!item.Value.Compare(value))
			{
				return false;
			}
		}
		if (FurnitureUseCountMap.Count != other.FurnitureUseCountMap.Count)
		{
			return false;
		}
		foreach (KeyValuePair<int, int> item2 in FurnitureUseCountMap)
		{
			if (!other.FurnitureUseCountMap.TryGetValue(item2.Key, out var value2))
			{
				return false;
			}
			if (item2.Value != value2)
			{
				return false;
			}
		}
		return true;
	}

	public void SetAreaId(int areaId)
	{
		AreaId = areaId;
	}

	public void SetMapId(int mapId)
	{
		MapId = mapId;
	}

	public void SetAtmosphere(int atmosphere)
	{
		Atmosphere = atmosphere;
	}

	public void SetMaxAtmosphere(int maxAtmosphere)
	{
		MaxAtmosphere = maxAtmosphere;
	}

	public FurnitureSceneSlotData CreateSceneSlotData(int slotEntityId)
	{
		FurnitureSceneSlotData furnitureSceneSlotData = new FurnitureSceneSlotData();
		furnitureSceneSlotData.SetSceneSlotData(MapId, slotEntityId);
		SceneSlotDataMap[slotEntityId] = furnitureSceneSlotData;
		return furnitureSceneSlotData;
	}

	public void SetSlotPlacedData(int slotEntityId, int subSlotIndex, int furnitureConfigId)
	{
		if (SceneSlotDataMap.TryGetValue(slotEntityId, out FurnitureSceneSlotData value))
		{
			if (subSlotIndex == -1)
			{
				SetSceneSlotPlacedDataInternal(value, furnitureConfigId);
			}
			else
			{
				SetSubSlotPlacedDataInternal(value, subSlotIndex, furnitureConfigId);
			}
		}
	}

	public void ClearSlotPlacedData()
	{
		FurnitureUseCountMap.Clear();
		foreach (FurnitureSceneSlotData value in SceneSlotDataMap.Values)
		{
			value.UnPlaceFurniture();
		}
		Atmosphere = 0;
	}

	private void SetSceneSlotPlacedDataInternal(FurnitureSceneSlotData sceneSlotData, int furnitureConfigId)
	{
		for (int i = 0; i < sceneSlotData.GetSubSlotDataListLength(); i++)
		{
			FurnitureSubSlotData subSlotData = sceneSlotData.GetSubSlotData(i);
			if (subSlotData != null)
			{
				ReduceFurnitureCount(subSlotData.GetPlacedFurnitureConfigId());
			}
		}
		UnPlaceFurnitureInternal(sceneSlotData);
		if (furnitureConfigId > 0)
		{
			PlaceFurnitureInternal(sceneSlotData, furnitureConfigId);
		}
	}

	private void SetSubSlotPlacedDataInternal(FurnitureSceneSlotData sceneSlotData, int subSlotIndex, int furnitureConfigId)
	{
		FurnitureSubSlotData subSlotData = sceneSlotData.GetSubSlotData(subSlotIndex);
		if (subSlotData != null)
		{
			UnPlaceFurnitureInternal(subSlotData);
			if (furnitureConfigId > 0)
			{
				PlaceFurnitureInternal(subSlotData, furnitureConfigId);
			}
		}
	}

	private void PlaceFurnitureInternal(FurnitureSlotDataBase slotData, int furnitureConfigId)
	{
		slotData.PlaceFurniture(furnitureConfigId);
		AddFurnitureCount(furnitureConfigId);
	}

	private void UnPlaceFurnitureInternal(FurnitureSlotDataBase slotData)
	{
		ReduceFurnitureCount(slotData.GetPlacedFurnitureConfigId());
		slotData.UnPlaceFurniture();
	}

	protected void AddFurnitureCount(int furnitureConfigId)
	{
		if (furnitureConfigId > 0)
		{
			FurnitureUseCountMap.TryGetValue(furnitureConfigId, out var value);
			FurnitureUseCountMap[furnitureConfigId] = value + 1;
		}
	}

	protected void ReduceFurnitureCount(int furnitureConfigId)
	{
		if (furnitureConfigId > 0 && FurnitureUseCountMap.ContainsKey(furnitureConfigId))
		{
			int num = (FurnitureUseCountMap.TryGetValue(furnitureConfigId, out var value) ? value : 0) - 1;
			if (num <= 0)
			{
				FurnitureUseCountMap.Remove(furnitureConfigId);
			}
			else
			{
				FurnitureUseCountMap[furnitureConfigId] = num;
			}
		}
	}

	public int GetPlacedFurnitureConfigId(int slotEntityId, int subSlotIndex)
	{
		return GetSlotData(slotEntityId, subSlotIndex)?.GetPlacedFurnitureConfigId() ?? 0;
	}

	public FurnitureSceneSlotData? GetSceneSlotData(int slotEntityId)
	{
		if (!SceneSlotDataMap.TryGetValue(slotEntityId, out FurnitureSceneSlotData value))
		{
			return null;
		}
		return value;
	}

	public FurnitureSlotDataBase? GetSlotData(int slotEntityId, int subSlotIndex)
	{
		if (subSlotIndex == -1)
		{
			return GetSceneSlotData(slotEntityId);
		}
		return GetSceneSlotData(slotEntityId)?.GetSubSlotData(subSlotIndex);
	}

	public IReadOnlyDictionary<int, FurnitureSceneSlotData> GetSceneSlotDataMap()
	{
		return SceneSlotDataMap;
	}

	public int GetAreaId()
	{
		return AreaId;
	}

	public int GetMapId()
	{
		return MapId;
	}

	public int GetAtmosphere()
	{
		return Atmosphere;
	}

	public int GetMaxAtmosphere()
	{
		return MaxAtmosphere;
	}

	public int GetFurnitureUseCount(int furnitureConfigId)
	{
		if (!FurnitureUseCountMap.TryGetValue(furnitureConfigId, out var value))
		{
			return 0;
		}
		return value;
	}

	public int GetPlacedSceneSlotCount()
	{
		int num = 0;
		foreach (FurnitureSceneSlotData value in SceneSlotDataMap.Values)
		{
			if (value.IsPlaced())
			{
				num++;
			}
		}
		return num;
	}

	public int GetPlacedSlotCount()
	{
		int num = 0;
		foreach (FurnitureSceneSlotData value in SceneSlotDataMap.Values)
		{
			if (value.IsPlaced())
			{
				num += 1 + GetPlacedSubSlotCount(value);
			}
		}
		return num;
	}

	public int GetPlacedSubSlotCount(FurnitureSceneSlotData sceneSlotData)
	{
		int num = 0;
		foreach (FurnitureSubSlotData subSlotData in sceneSlotData.GetSubSlotDataList())
		{
			if (subSlotData.IsPlaced())
			{
				num++;
			}
		}
		return num;
	}

	public void UpdateAtmosphere()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (KeyValuePair<int, int> item in FurnitureUseCountMap)
		{
			Nullable furnitureConfig = FurnitureConfig.Instance.GetFurnitureConfig(item.Key);
			if (furnitureConfig.HasValue)
			{
				int num2 = num;
				Furniture value = furnitureConfig.Value;
				num = num2 + value.Atmosphere * item.Value;
			}
		}
		Atmosphere = num;
	}
}
