using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class WeaponConfig : ConfigBase
{
	private readonly Dictionary<int, WeaponConf> WeaponConfigMap = new Dictionary<int, WeaponConf>();

	private readonly Dictionary<int, WeaponExpItem> WeaponExpItemMap = new Dictionary<int, WeaponExpItem>();

	private readonly Dictionary<int, WeaponQualityInfo> WeaponQualityInfoMap = new Dictionary<int, WeaponQualityInfo>();

	private readonly Dictionary<int, TrialWeaponInfo> TrialWeaponInfoMap = new Dictionary<int, TrialWeaponInfo>();

	private static WeaponConfig? _Instance;

	public static WeaponConfig Instance => _Instance;

	public Nullable GetWeaponConfigByItemId(int itemId)
	{
		return ConfigWeaponConfByItemId.GetConfig(itemId, true);
	}

	public string? GetWeaponName(string weaponNameId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(weaponNameId, (string)null);
	}

	public Nullable GetWeaponPropertyGrowthConfig(int curveId, int level, int breach)
	{
		Nullable config = ConfigWeaponPropertyGrowthByCurveIdLevelAndBreachLevel.GetConfig(curveId, level, breach, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("曲线id", curveId);
			buffer[1] = ("等级", level);
			buffer[2] = ("突破等级", breach);
			instance.Error((ELogModule)13, (ELogAuthor)10, "武器基础配置表格查找武器成长数值失败 WeaponPropertyGrowth", (ReadOnlySpan<(string, object)>)buffer);
		}
		return config;
	}

	public Nullable GetWeaponResonanceConfig(int resonanceId, int level)
	{
		Nullable config = ConfigWeaponResonByResonIdAndLevel.GetConfig(resonanceId, level, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("共鸣组id", resonanceId);
			buffer[1] = ("共鸣等级", level);
			instance.Error((ELogModule)13, (ELogAuthor)38, "武器基础配置表格查找武器共鸣配置[WeaponReson]失败,请查看对应表格", (ReadOnlySpan<(string, object)>)buffer);
		}
		return config;
	}

	public string? GetWeaponResonanceDesc(string descId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(descId, (string)null);
	}

	public string? GetWeaponResonanceName(string resonanceNameId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(resonanceNameId, (string)null);
	}

	public string? GetWeaponTypeName(int typeId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigMappingBySheetNameFieldNameAndValue.GetConfig("WeaponConf", "WeaponType", typeId, true);
		if (config.HasValue)
		{
			Mapping value = config.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.Comment, (string)null);
		}
		return null;
	}

	public string? GetWeaponIconPath(int typeId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<Mapping> configList = ConfigMappingBySheetNameAndFieldName.GetConfigList("WeaponConf", "WeaponType", true);
		if (configList != null)
		{
			foreach (Mapping item in configList)
			{
				Mapping current = item;
				if (typeId == current.Value)
				{
					return current.Icon;
				}
			}
		}
		return null;
	}

	public IReadOnlyList<WeaponBreach>? GetWeaponBreachList(int breachId)
	{
		return ConfigWeaponBreachByBreachId.GetConfigList(breachId, true);
	}

	public IReadOnlyList<WeaponLevel>? GetWeaponLevelList(int levelId)
	{
		return ConfigWeaponLevelByLevelId.GetConfigList(levelId, true);
	}

	public Nullable GetWeaponLevelConfig(int levelId, int level)
	{
		return ConfigWeaponLevelByLevelIdAndLevel.GetConfig(levelId, level, true);
	}

	public Nullable GetWeaponBreach(int breachId, int breachLevel)
	{
		return ConfigWeaponBreachByBreachIdAndLevel.GetConfig(breachId, breachLevel, true);
	}

	public int GetWeaponLevelLimit(int qualityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigWeaponQualityInfoById.GetConfig(qualityId, true);
		if (!config.HasValue)
		{
			return 0;
		}
		WeaponQualityInfo valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.LevelLimit;
	}

	public Nullable GetWeaponExpItemConfig(int itemId)
	{
		return ConfigWeaponExpItemById.GetConfig(itemId, true);
	}

	public Nullable GetWeaponQualityInfo(int qualityId)
	{
		return ConfigWeaponQualityInfoById.GetConfig(qualityId, true);
	}

	public float GetWeaponLevelUpCostRatio()
	{
		return (float)ConfigCommonParamById.GetIntConfig("WeaponLevelUpCoinCost").GetValueOrDefault() / 1000f;
	}

	public float GetWeaponExpCoefficient()
	{
		return (float)ConfigCommonParamById.GetIntConfig("WeaponStrengthenExpCost").GetValueOrDefault() / 1000f;
	}

	public int GetWeaponQualityCheck()
	{
		return ConfigCommonParamById.GetIntConfig("weapon_strengthen_panel_restrain1").GetValueOrDefault();
	}

	public int GetWeaponLevelCheck()
	{
		return ConfigCommonParamById.GetIntConfig("weapon_strengthen_panel_restrain2").GetValueOrDefault();
	}

	public int GetWeaponResonanceCheck()
	{
		return ConfigCommonParamById.GetIntConfig("weapon_quick_strengthen_restrain_num").GetValueOrDefault();
	}

	public int GetMaterialItemMaxCount()
	{
		return ConfigCommonParamById.GetIntConfig("weapon_strengthen_num_limit").GetValueOrDefault();
	}

	public Nullable GetItemQuality(int qualityId)
	{
		return ConfigQualityInfoById.GetConfig(qualityId, true);
	}

	public Nullable GetWeaponModelTransformData(int transformId)
	{
		return ConfigWeaponModelTransformById.GetConfig(transformId, true);
	}

	public Nullable GetTrialWeaponConfig(int id)
	{
		return ConfigTrialWeaponInfoById.GetConfig(id, true);
	}

	public List<WeaponConf>? GetWeaponForHandBook()
	{
		IReadOnlyList<WeaponConf> configList = ConfigWeaponConfByIsShow.GetConfigList(true, true);
		if (configList != null)
		{
			return new List<WeaponConf>(configList);
		}
		return null;
	}

	public List<WeaponSkin>? GetWeaponSkinForHandBook()
	{
		IReadOnlyList<WeaponSkin> configList = ConfigWeaponSkinByIsShow.GetConfigList(true, true);
		if (configList != null)
		{
			return new List<WeaponSkin>(configList);
		}
		return null;
	}

	public WeaponSkin GetWeaponSkinConfig(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigWeaponSkinById.GetConfig(id, true).Value;
	}

	public List<WeaponExpItem>? GetWeaponExpItemList()
	{
		IReadOnlyList<WeaponExpItem> configList = ConfigWeaponExpItemAll.GetConfigList(true);
		if (configList != null)
		{
			return new List<WeaponExpItem>(configList);
		}
		return null;
	}

	protected override bool OnClear()
	{
		WeaponConfigMap.Clear();
		WeaponExpItemMap.Clear();
		WeaponQualityInfoMap.Clear();
		TrialWeaponInfoMap.Clear();
		return true;
	}

	public static WeaponConfig GetOrCreateInstance()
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
		_Instance = new WeaponConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeaponConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
