using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;

[Config(0)]
public class GachaConfig : ConfigBase
{
	private static GachaConfig? _Instance;

	public static GachaConfig Instance => _Instance;

	public int? PrimaryCurrency()
	{
		return ConfigCommonParamById.GetIntConfig("PrimaryCurrency");
	}

	public int? SecondCurrency()
	{
		return ConfigCommonParamById.GetIntConfig("SecondCurrency");
	}

	public float? GachaRecordActiveAlpha()
	{
		return ConfigCommonParamById.GetFloatConfig("GachaRecordActiveAlpha");
	}

	public float? GachaRecordNoActiveAlpha()
	{
		return ConfigCommonParamById.GetFloatConfig("GachaRecordNoActiveAlpha");
	}

	public int? GetGachaResultDelay()
	{
		return ConfigCommonParamById.GetIntConfig("GachaResultDelay");
	}

	public Nullable GetGachaConfig(int gachaId)
	{
		return ConfigGachaById.GetConfig(gachaId, true);
	}

	public IReadOnlyList<Gacha>? GetGachaList()
	{
		return ConfigGachaAll.GetConfigList(true);
	}

	public Nullable GetGachaPoolConfig(int gachaPoolId)
	{
		return ConfigGachaPoolById.GetConfig(gachaPoolId, true);
	}

	public InventoryDefine.EItemDataType GetItemIdType(int itemId)
	{
		return InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId);
	}

	public Nullable GetGachaEffectConfigByTimesAndQuality(int times, int quality)
	{
		return ConfigGachaEffectConfigByTimesAndQuality.GetConfig(times, quality, true);
	}

	public string? GetTextIdByType(GachaDefine.EAwardType awardType)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (!GachaDefine.textKeyMap.TryGetValue(awardType, out string value))
		{
			Log.Instance.Error((ELogModule)157, (ELogAuthor)8, "无法找到此奖品的文本Id", new ReadOnlySpan<(string, object)>(("awardType", (object)awardType)));
			return null;
		}
		Nullable config = ConfigTextById.GetConfig(value, true);
		if (!config.HasValue)
		{
			return null;
		}
		Text valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.TextContent;
	}

	public Nullable GetRoleQualityConfig(int qualityId)
	{
		return ConfigRoleQualityInfoById.GetConfig(qualityId, true);
	}

	public Nullable GetRoleInfoById(int itemId)
	{
		InventoryConfig instance = InventoryConfig.Instance;
		if (instance.GetItemDataTypeByConfigId(itemId) == InventoryDefine.EItemDataType.RoleItem)
		{
			return RoleConfig.Instance.GetRoleConfig(itemId);
		}
		ItemConfig itemConfigData = instance.GetItemConfigData(itemId);
		if (itemConfigData == null)
		{
			return null;
		}
		if (!itemConfigData.Parameters.TryGetValue(5, out var value))
		{
			return null;
		}
		return RoleConfig.Instance.GetRoleConfig(value);
	}

	public string? GetGachaPoolNameId(int gachaPoolId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable gachaViewInfo = GetGachaViewInfo(gachaPoolId);
		if (!gachaViewInfo.HasValue)
		{
			return null;
		}
		GachaViewInfo valueOrDefault = gachaViewInfo.GetValueOrDefault();
		return valueOrDefault.SummaryTitle;
	}

	public GachaDefine.EGachaViewType? GetGachaViewType(int gachaPoolId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Nullable gachaViewInfo = GetGachaViewInfo(gachaPoolId);
		if (!gachaViewInfo.HasValue)
		{
			Log.Instance.Error((ELogModule)157, (ELogAuthor)44, "奖池界面信息配置为空", new ReadOnlySpan<(string, object)>(("gachaPoolId", (object)gachaPoolId)));
			return null;
		}
		GachaViewInfo value = gachaViewInfo.Value;
		return (GachaDefine.EGachaViewType)value.Type;
	}

	public Nullable GetGachaViewInfo(int gachaPoolId)
	{
		Nullable config = ConfigGachaViewInfoById.GetConfig(gachaPoolId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)157, (ELogAuthor)44, "奖池界面信息配置为空", new ReadOnlySpan<(string, object)>(("gachaPoolId", (object)gachaPoolId)));
		}
		return config;
	}

	public Nullable GetGachaTextureInfo(int itemId)
	{
		Nullable config = ConfigGachaTextureInfoById.GetConfig(itemId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)157, (ELogAuthor)44, "抽卡贴图信息表没有配置", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
		}
		return config;
	}

	public string? GetGachaElementTexturePath(int elementId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigElementInfoById.GetConfig(elementId, true);
		if (!config.HasValue)
		{
			return null;
		}
		ElementInfo valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.Icon2;
	}

	public string? GetGachaElementSpritePath(int elementId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigElementInfoById.GetConfig(elementId, true);
		if (!config.HasValue)
		{
			return null;
		}
		ElementInfo valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.GachaSpritePath;
	}

	public Nullable GetGachaSequenceConfigById(int id)
	{
		return ConfigGachaSequenceConfigById.GetConfig(id, true);
	}

	public Nullable GetGachaWeaponSeqConfigById(int id)
	{
		return ConfigGachaWeaponSeqConfigById.GetConfig(id, true);
	}

	public Nullable GetGachaWeaponTransformConfig(int id)
	{
		return ConfigGachaWeaponTransformById.GetConfig(id, true);
	}

	public Nullable GetGachaViewTypeConfig(int type)
	{
		return ConfigGachaViewTypeInfoByType.GetConfig(type, true);
	}

	public int GetShopIdByGachaItemId(int gachaItemId)
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("GachaItemIdToShopId");
		if (intArrayConfig == null || intArrayConfig.Count == 0)
		{
			Log.Instance.Error((ELogModule)157, (ELogAuthor)44, "GachaItemIdToShopId配置为空", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		for (int i = 0; i < intArrayConfig.Count; i += 2)
		{
			if (intArrayConfig[i] == gachaItemId)
			{
				return intArrayConfig[i + 1];
			}
		}
		return 0;
	}

	public IReadOnlyList<int> GetGachaRolePreviewTypeList()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("GachaRolePreviewTypeList");
		return intArrayConfig ?? new List<int>();
	}

	public IReadOnlyList<int> GetGachaWeaponPreviewTypeList()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("GachaWeaponPreviewTypeList");
		return intArrayConfig ?? new List<int>();
	}

	public static GachaConfig GetOrCreateInstance()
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
		_Instance = new GachaConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GachaConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
