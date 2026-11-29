using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class FurnitureConfig : ConfigBase
{
	private static FurnitureConfig? _Instance;

	public static FurnitureConfig Instance => _Instance;

	public Nullable GetGameplayConfigById(int handleId)
	{
		return ConfigSpringFestivalByActivityId.GetConfig(handleId, true);
	}

	public Nullable GetFurnitureConfig(int furnitureId)
	{
		return ConfigFurnitureById.GetConfig(furnitureId, true);
	}

	public IReadOnlyList<Furniture>? GetFurnitureConfigListByTagId(int tagId)
	{
		return ConfigFurnitureByTagId.GetConfigList(tagId, true);
	}

	public Nullable GetFurnitureAreaConfig(int areaId)
	{
		return ConfigSpringFestivalAreaById.GetConfig(areaId, true);
	}

	public Nullable GetFurnitureTagConfig(int tagId)
	{
		return ConfigFurnitureDiyTagById.GetConfig(tagId, true);
	}

	public bool HasFurnitureLimit(int furnitureId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable furnitureConfig = GetFurnitureConfig(furnitureId);
		if (!furnitureConfig.HasValue)
		{
			return false;
		}
		Furniture value = furnitureConfig.Value;
		return value.LimitCount > 0;
	}

	public Nullable GetFurniturePresetConfig(int areaId)
	{
		return ConfigFurniturePresetConfigByAreaId.GetConfig(areaId, true);
	}

	public IReadOnlyList<FurnitureDiyTag>? GetFurnitureTagConfigList()
	{
		return ConfigFurnitureDiyTagAll.GetConfigList(true);
	}

	public Nullable GetAtmosphereLevelConfig(int handleId, int level)
	{
		return ConfigAtmosphereLevelByActivityIdAndLevel.GetConfig(handleId, level, true);
	}

	public IReadOnlyList<AtmosphereLevel>? GetAtmosphereLevelConfigList(int handleId)
	{
		return ConfigAtmosphereLevelByActivityId.GetConfigList(handleId, true);
	}

	public IReadOnlyList<Furniture>? GetFurnitureConfigListByHandleId(int handleId)
	{
		return ConfigFurnitureByActivityId.GetConfigList(handleId, true);
	}

	public Nullable GetFurnitureQualityConfig(int qualityId)
	{
		return ConfigFurnitureQualityConfigById.GetConfig(qualityId, true);
	}

	public Nullable GetFurnitureFilterConfig(int filterId)
	{
		return ConfigFurnitureFilterConfigById.GetConfig(filterId, true);
	}

	public IReadOnlyList<FurnitureFilterConfig>? GetFurnitureFilterConfigList()
	{
		return ConfigFurnitureFilterConfigAll.GetConfigList(true);
	}

	public IReadOnlyList<Furniture>? GetFurnitureConfigListBySourceTypeAndGetWayId(int sourceType, int getWayId)
	{
		return ConfigFurnitureBySourceTypeAndGetWayId.GetConfigList(sourceType, getWayId, true);
	}

	public IReadOnlyList<SpringFestivalArea>? GetFurnitureAreaConfigListByFloorId(int floorId)
	{
		return ConfigSpringFestivalAreaByFloor.GetConfigList(floorId, true);
	}

	public IReadOnlyList<Furniture>? GetFurnitureConfigList()
	{
		return ConfigFurnitureAll.GetConfigList(true);
	}

	public IReadOnlyList<SpringFestivalArea>? GetFurnitureAreaConfigList()
	{
		return ConfigSpringFestivalAreaByAll.GetConfigList(true);
	}

	public Nullable GetFurnitureAreaConfigBySlotEntityId(int slotEntityId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SpringFestivalArea> furnitureAreaConfigList = GetFurnitureAreaConfigList();
		if (furnitureAreaConfigList == null)
		{
			return null;
		}
		foreach (SpringFestivalArea item in furnitureAreaConfigList)
		{
			SpringFestivalArea current = item;
			int[] slotEntityIdsArray = current.GetSlotEntityIdsArray();
			if (slotEntityIdsArray == null)
			{
				continue;
			}
			for (int i = 0; i < slotEntityIdsArray.Length; i++)
			{
				if (slotEntityIdsArray[i] == slotEntityId)
				{
					return current;
				}
			}
		}
		return null;
	}

	public Nullable GetAreaCameraConfig(int id)
	{
		return ConfigSpringFestivalAreaCameraById.GetConfig(id, true);
	}

	public static FurnitureConfig GetOrCreateInstance()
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
		_Instance = new FurnitureConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FurnitureConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
