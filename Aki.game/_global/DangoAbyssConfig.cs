using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

[Config(0)]
public class DangoAbyssConfig : ConfigBase
{
	private static DangoAbyssConfig? _Instance;

	public static DangoAbyssConfig Instance => _Instance;

	public Nullable GetDangoAbyssInstById(int id)
	{
		return ConfigAbyssInstById.GetConfig(id, true);
	}

	public Nullable GetDangoAbyssInstByInstId(int id)
	{
		return ConfigAbyssInstByInstId.GetConfig(id, true);
	}

	public IReadOnlyList<AbyssInst> GetDangoAbyssInstListByActivityId(int activityId)
	{
		return ConfigAbyssInstByActivityId.GetConfigList(activityId, true);
	}

	public Nullable GetAbyssRewardById(int id)
	{
		return ConfigAbyssRewardById.GetConfig(id, true);
	}

	public IReadOnlyList<AbyssReward> GetAllAbyssReward()
	{
		return ConfigAbyssRewardAll.GetConfigList(true);
	}

	public Nullable GetAbyssRewardTypeById(int id)
	{
		return ConfigAbyssRewardTypeById.GetConfig(id, true);
	}

	public Nullable GetDangoAbyssRoomById(int id)
	{
		return ConfigAbyssRoomById.GetConfig(id, true);
	}

	public Nullable GetDangoRoleById(int id)
	{
		return ConfigAbyssLittleRoleById.GetConfig(id, true);
	}

	public IReadOnlyList<AbyssLittleRole> GetAllDangoRole()
	{
		return ConfigAbyssLittleRoleAll.GetConfigList(true);
	}

	public Nullable GetDangoLevelConfigByLevelAndGroupId(int level, int groupId)
	{
		return ConfigAbyssRoleLevelByLevelAndGroupId.GetConfig(level, groupId, true);
	}

	public IReadOnlyList<AbyssRoleLevel> GetDangoLevelConfigByGroupId(int groupId)
	{
		return ConfigAbyssRoleLevelByGroupId.GetConfigList(groupId, true);
	}

	public Nullable GetDangoItemById(int id)
	{
		if (id <= 0)
		{
			return null;
		}
		return ConfigAbyssItemById.GetConfig(id, true);
	}

	public DangoAbyssDefine.ESlotType GetSlotTypeByIndex(int slotIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigAbyssRoleSlotById.GetConfig(slotIndex, true);
		if (config.HasValue)
		{
			AbyssRoleSlot value = config.Value;
			return (DangoAbyssDefine.ESlotType)value.SlotType;
		}
		return DangoAbyssDefine.ESlotType.Normal;
	}

	public Nullable GetDangoCastDescById(int id)
	{
		return ConfigAbyssCastDescById.GetConfig(id, true);
	}

	public Nullable GetDangoPluginPropDescById(int id)
	{
		return ConfigAbyssPluginPropDescById.GetConfig(id, true);
	}

	public Nullable GetAbyssQualityById(int id)
	{
		return ConfigAbyssQualityById.GetConfig(id, true);
	}

	public Nullable GetAbyssQualityByPluginItemId(int itemId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangoItemById = GetDangoItemById(itemId);
		if (!dangoItemById.HasValue)
		{
			return null;
		}
		AbyssItem value = dangoItemById.Value;
		return ConfigAbyssQualityById.GetConfig(value.QualityId, true);
	}

	public int? GetWorldInstanceId()
	{
		return ConfigCommonParamById.GetIntConfig("DangoWorldInstanceId");
	}

	public int? GetWorldInstanceEntranceId()
	{
		return ConfigCommonParamById.GetIntConfig("DangoWorldInstanceEntranceId");
	}

	public int? GetWorldTeleportId()
	{
		return ConfigCommonParamById.GetIntConfig("DangoSmallWorldTeleportId");
	}

	public IReadOnlyList<int> GetSmallWorldInsIdList()
	{
		return ConfigCommonParamById.GetIntArrayConfig("DangoSmallWorldInsId");
	}

	public int? GetAbyssKeyItemId()
	{
		return ConfigCommonParamById.GetIntConfig("AbyssKeyId");
	}

	public string GetAbyssLimitRewardTexture()
	{
		return ConfigCommonParamById.GetStringConfig("DangoAbyssLimitRewardTexture");
	}

	public int? GetAbyssLimitRewardRewardId()
	{
		return ConfigCommonParamById.GetIntConfig("DangoAbyssLimitRewardId");
	}

	public Nullable GetAbyssActivityData(int activityId)
	{
		return ConfigAbyssActivityByActivityId.GetConfig(activityId, true);
	}

	public Nullable GetAbyssRouteByRouteIdAndFloorId(int routeId, int floorId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<AbyssRoute> configList = ConfigAbyssRouteByRouterAndFloor.GetConfigList(routeId, floorId, true);
		if (configList == null || configList.Count <= 0)
		{
			return null;
		}
		return configList[0];
	}

	public Nullable GetAbyssRewardTabById(int id)
	{
		return ConfigAbyssRewardTabById.GetConfig(id, true);
	}

	public int GetAbyssMarkByActivityId(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		AbyssActivity value = ConfigAbyssActivityByActivityId.GetConfig(id, true).Value;
		return value.MarkId;
	}

	public Nullable GetAbyssSettleById(int id)
	{
		return ConfigAbyssSettleById.GetConfig(id, true);
	}

	public Nullable GetAbyssSynthesisByQualityId(int qualityId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<AbyssSynthesis> configList = ConfigAbyssSynthesisAll.GetConfigList(true);
		if (configList == null)
		{
			return null;
		}
		foreach (AbyssSynthesis item in configList)
		{
			AbyssSynthesis current = item;
			if (current.Quality == qualityId)
			{
				return current;
			}
		}
		return null;
	}

	public int GetDangoShopAngryTime()
	{
		return ConfigCommonParamById.GetIntConfig("DangoShopAngryTime").GetValueOrDefault();
	}

	public int GetDangoShopBuyTime()
	{
		return ConfigCommonParamById.GetIntConfig("DangoShopBuyTime").GetValueOrDefault();
	}

	public int GetDangoShopClickTime()
	{
		return ConfigCommonParamById.GetIntConfig("DangoShopClickTime").GetValueOrDefault();
	}

	public int GetBadDangoMeshId()
	{
		return ConfigCommonParamById.GetIntConfig("BadDangoMesh").GetValueOrDefault();
	}

	public string GetBadDangoStandAni()
	{
		return ConfigCommonParamById.GetStringConfig("BadDangoStandAnimation");
	}

	public string GetBadDangoBuyAni()
	{
		return ConfigCommonParamById.GetStringConfig("BadDangoBuyAnimation");
	}

	public string GetBadDangoBadDangoPinkAni()
	{
		return ConfigCommonParamById.GetStringConfig("BadDangoPinkAnimation");
	}

	public string GetBadDangoBadDangoPinkOverAni()
	{
		return ConfigCommonParamById.GetStringConfig("BadDangoPinkOverAnimation");
	}

	public FTransform GetBadDangoTransform()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		FRotator badDangoRotator = GetBadDangoRotator();
		FVector badDangoLocation = GetBadDangoLocation();
		FVector badDangoZoom = GetBadDangoZoom();
		return new FTransform(ref badDangoRotator, ref badDangoLocation, ref badDangoZoom);
	}

	private FRotator GetBadDangoRotator()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<float> floatArrayConfig = ConfigCommonParamById.GetFloatArrayConfig("BadDangoRotator");
		FRotator result = new FRotator();
		if (floatArrayConfig.Count == 3)
		{
			result.Roll = floatArrayConfig[0];
			result.Pitch = floatArrayConfig[1];
			result.Yaw = floatArrayConfig[2];
		}
		return result;
	}

	private FVector GetBadDangoZoom()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<float> floatArrayConfig = ConfigCommonParamById.GetFloatArrayConfig("BadDangoZoom");
		FVector result = new FVector();
		if (floatArrayConfig.Count == 3)
		{
			result.X = floatArrayConfig[0];
			result.Y = floatArrayConfig[1];
			result.Z = floatArrayConfig[2];
		}
		return result;
	}

	private FVector GetBadDangoLocation()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<float> floatArrayConfig = ConfigCommonParamById.GetFloatArrayConfig("BadDangoLocation");
		FVector result = new FVector();
		if (floatArrayConfig.Count == 3)
		{
			result.X = floatArrayConfig[0];
			result.Y = floatArrayConfig[1];
			result.Z = floatArrayConfig[2];
		}
		return result;
	}

	public string GetItemBgDesc(int itemId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangoItemById = GetDangoItemById(itemId);
		AbyssItem value = dangoItemById.Value;
		string bgDescription = value.BgDescription;
		if (bgDescription == "")
		{
			return "";
		}
		value = dangoItemById.Value;
		Nullable val = value.LevelDescStrArray(0);
		if (val.HasValue)
		{
			StringArray value2 = val.Value;
			int arrayStringLength = value2.ArrayStringLength;
			string[] array = new string[arrayStringLength];
			for (int i = 0; i < arrayStringLength; i++)
			{
				array[i] = value2.ArrayString(i);
			}
			return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(bgDescription, (string)null), array);
		}
		return "";
	}

	public static DangoAbyssConfig GetOrCreateInstance()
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
		_Instance = new DangoAbyssConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DangoAbyssConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
