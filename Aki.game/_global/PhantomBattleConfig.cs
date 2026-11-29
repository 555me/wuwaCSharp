using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;

[Config(0)]
public class PhantomBattleConfig : ConfigBase
{
	private readonly Dictionary<int, TrailPhantomProp> TrialPhantomPropMap;

	private static PhantomBattleConfig? _Instance;

	public static PhantomBattleConfig Instance => _Instance;

	public PhantomBattleConfig()
	{
		TrialPhantomPropMap = new Dictionary<int, TrailPhantomProp>();
	}

	public IReadOnlyList<PhantomItem> GetPhantomItemList()
	{
		IReadOnlyList<PhantomItem> configList = ConfigPhantomItemAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "获取幻象道具配置列表失败, 请检查配置表", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public Nullable GetPhantomItemById(int id)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhantomItemByItemId.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "获取幻象道具配置失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config.Value;
	}

	public IReadOnlyList<PhantomItem>? GetPhantomItemByMonsterId(int monsterId)
	{
		return ConfigPhantomItemByMonsterId.GetConfigList(monsterId, true);
	}

	public IReadOnlyList<PhantomItem>? GetPhantomItemByParentMonsterId(int parentMonsterId)
	{
		return ConfigPhantomItemByParentMonsterId.GetConfigList(parentMonsterId, true);
	}

	public IReadOnlyList<PhantomSkill> GetPhantomSkillList(int skillId)
	{
		IReadOnlyList<PhantomSkill> configList = ConfigPhantomSkillByPhantomSkillId.GetConfigList(skillId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "获取幻象技能配置列表失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
		}
		return configList;
	}

	public string[] GetPhantomSkillDescExByPhantomSkillIdAndQuality(int phantomSkillId, int quality = 2)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		PhantomSkill val = ConfigPhantomSkillByPhantomSkillId.GetConfigList(phantomSkillId, true)[0];
		int levelDescStrArrayLength = val.LevelDescStrArrayLength;
		int num = 0;
		num = ((quality <= levelDescStrArrayLength) ? (quality - 1) : (levelDescStrArrayLength - 1));
		Nullable val2 = val.LevelDescStrArray(num);
		if (val2.HasValue)
		{
			StringArray value = val2.Value;
			int arrayStringLength = value.ArrayStringLength;
			string[] array = new string[arrayStringLength];
			for (int i = 0; i < arrayStringLength; i++)
			{
				array[i] = value.ArrayString(i);
			}
			return array;
		}
		return new string[0];
	}

	public string[] GetPhantomSkillDescExBySkillIdAndQuality(int skillId, int quality = 2)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		PhantomSkill value = ConfigPhantomSkillById.GetConfig(skillId, true).Value;
		int levelDescStrArrayLength = value.LevelDescStrArrayLength;
		int num = 0;
		num = ((quality <= levelDescStrArrayLength) ? (quality - 1) : (levelDescStrArrayLength - 1));
		Nullable val = value.LevelDescStrArray(num);
		if (val.HasValue)
		{
			StringArray value2 = val.Value;
			int arrayStringLength = value2.ArrayStringLength;
			string[] array = new string[arrayStringLength];
			for (int i = 0; i < arrayStringLength; i++)
			{
				array[i] = value2.ArrayString(i);
			}
			return array;
		}
		return new string[0];
	}

	public string GetPhantomSkillDescStringBySkillIdAndQuality(int skillId, int quality = 2)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		string[] phantomSkillDescExBySkillIdAndQuality = GetPhantomSkillDescExBySkillIdAndQuality(skillId, quality);
		PhantomSkill value = ConfigPhantomSkillById.GetConfig(skillId, true).Value;
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(value.DescriptionEx, (string)null), phantomSkillDescExBySkillIdAndQuality);
	}

	public Nullable GetPhantomSkillBySkillId(int skillId)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomSkill> configList = ConfigPhantomSkillByPhantomSkillId.GetConfigList(skillId, true);
		if (configList == null || configList.Count == 0)
		{
			Log.Instance.Info((ELogModule)61, (ELogAuthor)28, "获取幻象技能配置失败, 请检查配置表, 也可能是探索技能", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
			return null;
		}
		return configList[0];
	}

	public Nullable GetPhantomRareConfig(int rareId)
	{
		return ConfigPhantomRarityByRare.GetConfig(rareId, true);
	}

	public IReadOnlyList<PhantomRarity>? GetPhantomRareConfigAll()
	{
		IReadOnlyList<PhantomRarity> configList = ConfigPhantomRarityAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)76, "获取幻象洗炼材料配置失败, 请检查配置表", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public IReadOnlyList<PhantomVicePolishConfig>? GetPhantomVicePolishConfigAll()
	{
		IReadOnlyList<PhantomVicePolishConfig> configList = ConfigPhantomVicePolishConfigAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)76, "获取幻象辅音洗炼材料配置失败, 请检查配置表", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public Nullable GetPhantomQualityByItemQuality(int itemQuality)
	{
		Nullable config = ConfigPhantomQualityByQuality.GetConfig(itemQuality, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "获取幻象品质配置失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("id", (object)itemQuality)));
		}
		return config;
	}

	public Nullable GetPhantomMainPropertyById(int id)
	{
		Nullable config = ConfigPhantomMainPropertyById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "获取幻象主属性配置失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<PhantomMainProperty>? GetPhantomMainPropertyByRandGroupId(int randGroupId)
	{
		IReadOnlyList<PhantomMainProperty> configList = ConfigPhantomMainPropertyByRandGroupId.GetConfigList(randGroupId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)76, "获取幻象主属性方案组失败, 请检查配表", new ReadOnlySpan<(string, object)>(("id", (object)randGroupId)));
			return null;
		}
		return configList;
	}

	public PhantomMainPropItem GetPhantomMainPropertyItemId(int id)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhantomMainPropItemById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "获取幻象主属性配置失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config.Value;
	}

	public PhantomSubProperty GetPhantomSubPropertyById(int id)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhantomSubPropertyById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "获取幻象属性配置失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config.Value;
	}

	public IReadOnlyList<PhantomFetter> GetPhantomFetterList()
	{
		IReadOnlyList<PhantomFetter> configList = ConfigPhantomFetterAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "获取幻象羁绊配置列表失败, 请检查配置表", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public IReadOnlyList<PhantomFetterGroup> GetPhantomFetterGroupList()
	{
		IReadOnlyList<PhantomFetterGroup> configList = ConfigPhantomFetterGroupAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "获取幻象羁绊配置列表失败, 请检查配置表", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public PhantomFetter GetPhantomFetterById(int id)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhantomFetterById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "获取幻象羁绊配置失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config.Value;
	}

	public int GetPhantomLevelExpByGroupIdAndLevel(int groupId, int level)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhantomLevelByGroupIdAndLevel.GetConfig(groupId, level, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("groupId", groupId);
			buffer[1] = ("level", level);
			instance.Error((ELogModule)61, (ELogAuthor)28, "获取幻象升级消耗配置失败, 请检查配置表", (ReadOnlySpan<(string, object)>)buffer);
		}
		PhantomLevel value = config.Value;
		return value.Exp;
	}

	public IReadOnlyList<PhantomLevel> GetPhantomLevelListByGroupId(int groupId)
	{
		IReadOnlyList<PhantomLevel> configList = ConfigPhantomLevelByGroupId.GetConfigList(groupId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "获取幻象升级消耗配置列表失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("groupId", (object)groupId)));
		}
		return configList;
	}

	public ItemInfo GetItemInfoById(int itemId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigItemInfoById.GetConfig(itemId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "获取道具配置失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
		}
		return config.Value;
	}

	public PhantomExpItem GetPhantomExpItemById(int itemId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhantomExpItemByItemId.GetConfig(itemId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "获取幻象经验道具配置失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
		}
		return config.Value;
	}

	public IReadOnlyList<PhantomExpItem>? GetPhantomExpItemList()
	{
		return ConfigPhantomExpItemAll.GetConfigList(true);
	}

	public IReadOnlyList<PhantomWildItem>? GetPhantomWildItem()
	{
		return ConfigPhantomWildItemAll.GetConfigList(true);
	}

	public int GetPhantomGrowthValueByGrowthIdAndLevel(int growthId, int level)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhantomGrowthByGrowthIdAndLevel.GetConfig(growthId, level, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("growthId", growthId);
			buffer[1] = ("level", level);
			instance.Error((ELogModule)61, (ELogAuthor)28, "获取幻象成长曲线值配置失败, 请检查配置表", (ReadOnlySpan<(string, object)>)buffer);
		}
		PhantomGrowth value = config.Value;
		return value.Value;
	}

	public IReadOnlyList<PhantomSubProperty>? GetPhantomSubPropertyByPropId(int propId)
	{
		return ConfigPhantomSubPropertyByPropId.GetConfigList(propId, true);
	}

	public float GetPhantomLevelUpCostRatio()
	{
		return (float)ConfigCommonParamById.GetIntConfig("PhantomLevelUpCoinCost").Value / 1000f;
	}

	public ConfigPropValue GetTrailPhantomPropItemById(int id)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTrialPhantomPropItemById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)61, (ELogAuthor)28, "获取configTrialPhantomPropItemById, 请检查配置表", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		TrialPhantomPropItem value = config.Value;
		return value.Prop.Value;
	}

	public int GetQualityIdentifyCost(int quality)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		PhantomQuality value = GetPhantomQualityByItemQuality(quality).Value;
		return value.IdentifyCoin;
	}

	public PhantomFetterGroup GetFetterGroupById(int groupId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigPhantomFetterGroupById.GetConfig(groupId, true).Value;
	}

	public int GetFetterGroupMaxCountById(int groupId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterGroup fetterGroupById = GetFetterGroupById(groupId);
		int fetterMapLength = fetterGroupById.FetterMapLength;
		int num = 0;
		for (int i = 0; i < fetterMapLength; i++)
		{
			DicIntInt value = fetterGroupById.FetterMap(i).Value;
			int key = value.Key;
			if (key > num)
			{
				num = key;
			}
		}
		return num;
	}

	public Dictionary<int, int> GetFetterGroupFetterDataById(int groupId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterGroup value = ConfigPhantomFetterGroupById.GetConfig(groupId, true).Value;
		return value.FetterMap();
	}

	public IReadOnlyList<PhantomFetterGroup>? GetFetterGroupArray()
	{
		return ConfigPhantomFetterGroupAll.GetConfigList(true);
	}

	public int[] GetFetterGroupSourceMonster(int groupId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomItem> phantomItemList = GetPhantomItemList();
		List<int> list = new List<int>();
		foreach (PhantomItem item in phantomItemList)
		{
			PhantomItem current = item;
			if (current.PhantomType == 1 && current.ParentMonsterId == 0 && Array.IndexOf(current.FetterGroup(), groupId) >= 0)
			{
				list.Add(current.MonsterId);
			}
		}
		return list.ToArray();
	}

	public Dictionary<int, Dictionary<int, int>> GetFetterMapResultBySuitMap(Dictionary<int, int> suitMap)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, Dictionary<int, int>> dictionary = new Dictionary<int, Dictionary<int, int>>();
		foreach (KeyValuePair<int, int> item in suitMap)
		{
			int key = item.Key;
			int value = item.Value;
			Nullable config = ConfigPhantomFetterGroupById.GetConfig(key, true);
			PhantomFetterGroup value2 = config.Value;
			int fetterMapLength = value2.FetterMapLength;
			int num = 0;
			int value3 = 0;
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
			for (int i = 0; i < fetterMapLength; i++)
			{
				value2 = config.Value;
				Nullable val = value2.FetterMap(i);
				DicIntInt value4 = val.Value;
				int key2 = value4.Key;
				value4 = val.Value;
				int value5 = value4.Value;
				if (value >= key2)
				{
					num = value5;
					value3 = key2;
				}
				if (num > 0)
				{
					dictionary2[num] = value3;
				}
			}
			if (dictionary2.Count > 0)
			{
				dictionary[key] = dictionary2;
			}
		}
		return dictionary;
	}

	public List<int> GetFetterResultBySuitMap(Dictionary<int, int> suitMap)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> item in suitMap)
		{
			int key = item.Key;
			int value = item.Value;
			Nullable config = ConfigPhantomFetterGroupById.GetConfig(key, true);
			PhantomFetterGroup value2 = config.Value;
			int fetterMapLength = value2.FetterMapLength;
			int num = 0;
			for (int i = 0; i < fetterMapLength; i++)
			{
				value2 = config.Value;
				Nullable val = value2.FetterMap(i);
				DicIntInt value3 = val.Value;
				int key2 = value3.Key;
				value3 = val.Value;
				int value4 = value3.Value;
				if (value >= key2)
				{
					num = value4;
				}
			}
			if (num > 0)
			{
				list.Add(num);
			}
		}
		return list;
	}

	public string GetPhantomQualityBgSprite(int quality)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (quality == 0)
		{
			return ConfigCommonParamById.GetStringConfig("VisionQualityDefaultSprite");
		}
		PhantomQuality value = GetPhantomQualityByItemQuality(quality).Value;
		return value.QualitySprite;
	}

	public int[] GetPhantomSlotUnlockLevel(int quality)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		PhantomQuality value = GetPhantomQualityByItemQuality(quality).Value;
		return value.GetSlotUnlockLevelBytes().ToArray();
	}

	public Dictionary<int, int> GetPhantomIdentifyCost(int quality)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		PhantomQuality value = GetPhantomQualityByItemQuality(quality).Value;
		return value.IdentifyCost();
	}

	public string GetMonsterIdName(int monsterId)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem val = GetPhantomItemByMonsterId(monsterId)[0];
		return ConfigMultiTextLang.GetLocalTextNew(val.MonsterName, (string)null);
	}

	public string GetFetterNameByFetterNameId(string fetterNameId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(fetterNameId, (string)null);
	}

	public IReadOnlyList<PhantomManagePlanV2> GetPhantomManagerPlanByFetterId(int fetterId)
	{
		return ConfigPhantomManagePlanV2ByFetterId.GetConfigList(fetterId, true) ?? Array.Empty<PhantomManagePlanV2>();
	}

	public IReadOnlyList<PhantomManagePlanV2> GetPhantomManagerPlanAll()
	{
		return ConfigPhantomManagePlanV2All.GetConfigList(true) ?? Array.Empty<PhantomManagePlanV2>();
	}

	public int GetPhantomManagerShareCodeMax()
	{
		return ConfigCommonParamById.GetIntConfig("PhBaPlanCodeMaxCount") ?? 30;
	}

	public int GetPhantomManagerShareCodeMin()
	{
		return ConfigCommonParamById.GetIntConfig("PhBaPlanCodeMinCount") ?? 20;
	}

	public Nullable GetTrialPhantomPropConfig(int id)
	{
		return ConfigTrailPhantomPropById.GetConfig(id, true);
	}

	public int GetVisionLevelUpQualityLimit()
	{
		return ConfigCommonParamById.GetIntConfig("VisionHighQuality").Value;
	}

	public int GetVisionLevelUpRareLimit()
	{
		return ConfigCommonParamById.GetIntConfig("VisionHighRare").Value;
	}

	public int GetVisionLevelUpLevelLimit()
	{
		return ConfigCommonParamById.GetIntConfig("VisionHighLevel").Value;
	}

	public int GetVisionScrollerMoveDistance()
	{
		return ConfigCommonParamById.GetIntConfig("VisionScrollerMoveDistance").Value;
	}

	public int GetVisionScrollerPressTime()
	{
		return ConfigCommonParamById.GetIntConfig("VisionScrollerLongPressTime").Value;
	}

	public int GetVisionBeforeScrollerLongPressTime()
	{
		return ConfigCommonParamById.GetIntConfig("VisionBeforeScrollerLongPressTime").Value;
	}

	public float GetVisionScrollerOffsetX()
	{
		if (!Info.Instance.IsInTouch())
		{
			return 0f;
		}
		return ConfigCommonParamById.GetFloatConfig("VisionScrollerOffsetX").Value;
	}

	public float GetVisionScrollerOffsetY()
	{
		if (!Info.Instance.IsInTouch())
		{
			return 0f;
		}
		return ConfigCommonParamById.GetFloatConfig("VisionScrollerOffsetY").Value;
	}

	public int GetVisionScrollerOffsetXDir()
	{
		return ConfigCommonParamById.GetIntConfig("VisionScrollerOffsetXDir").Value;
	}

	public int GetVisionScrollerOffsetYDir()
	{
		return ConfigCommonParamById.GetIntConfig("VisionScrollerOffsetYDir").Value;
	}

	public string GetVisionDragCurve()
	{
		return ConfigCommonParamById.GetStringConfig("VisionDragCurve");
	}

	public int GetVisionDragCurveTime()
	{
		return ConfigCommonParamById.GetIntConfig("VisionDragAnimationTime").Value;
	}

	public string GetFilterOwnTexture()
	{
		return ConfigCommonParamById.GetStringConfig("VisionFilterSpriteOwn");
	}

	public string GetFilterNotOwnTexture()
	{
		return ConfigCommonParamById.GetStringConfig("VisionFilterSpriteNotOwn");
	}

	public string GetFilterEquipTexture()
	{
		return ConfigCommonParamById.GetStringConfig("VisionFilterSpriteEquipped");
	}

	public string GetFilterNoEquipTexture()
	{
		return ConfigCommonParamById.GetStringConfig("VisionFilterSpriteNotEquipped");
	}

	public string GetVisionLevelUpTexture()
	{
		return ConfigCommonParamById.GetStringConfig("VisionLevelUpUnlockTexture");
	}

	public string GetVisionHeadSprBgB()
	{
		return ConfigCommonParamById.GetStringConfig("VisionHeadSprBgB");
	}

	public string GetVisionHeadSprBgA()
	{
		return ConfigCommonParamById.GetStringConfig("VisionHeadSprBgA");
	}

	public string GetVisionHeadLightBgA()
	{
		return ConfigCommonParamById.GetStringConfig("VisionHeadLightBgA");
	}

	public string GetVisionHeadLightBgB()
	{
		return ConfigCommonParamById.GetStringConfig("VisionHeadLightBgB");
	}

	public string GetVisionMainRoleHeadSprBgA()
	{
		return ConfigCommonParamById.GetStringConfig("VisionMainRoleHeadSprBgA");
	}

	public string GetVisionMainRoleHeadSprBgB()
	{
		return ConfigCommonParamById.GetStringConfig("VisionMainRoleHeadSprBgB");
	}

	public string GetVisionMainRoleHeadFrameBgA()
	{
		return ConfigCommonParamById.GetStringConfig("VisionMainRoleHeadFrameBgA");
	}

	public string GetVisionMainRoleHeadFrameBgB()
	{
		return ConfigCommonParamById.GetStringConfig("VisionMainRoleHeadFrameBgB");
	}

	public int GetVisionReachableCostMax()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomTotalCost").Value;
	}

	public string GetVisionFetterDefaultColor()
	{
		return ConfigCommonParamById.GetStringConfig("VisionFetterDefaultColor");
	}

	public string GetVisionFetterDefaultTexture()
	{
		return ConfigCommonParamById.GetStringConfig("VisionFetterDefaultTexture");
	}

	public int GetVisionLevelUpDelay()
	{
		return ConfigCommonParamById.GetIntConfig("VisionLevelUpDelay").Value;
	}

	public int GetVisionIdentifyDelay()
	{
		return ConfigCommonParamById.GetIntConfig("VisionIdentifyDelay").Value;
	}

	public string GetVisionCostColorBase()
	{
		return ConfigCommonParamById.GetStringConfig("VisionCostColorBase");
	}

	public string GetVisionCostColorFull()
	{
		return ConfigCommonParamById.GetStringConfig("VisionCostColorFull");
	}

	public string GetVisionCostColorAlert()
	{
		return ConfigCommonParamById.GetStringConfig("VisionCostColorAlert");
	}

	public int GetVisionIdentifyAnimationTime()
	{
		return ConfigCommonParamById.GetIntConfig("VisionIdentifyAnimationTime").Value;
	}

	public int[] GetVisionMainAttributeSortArray()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("VisionMainAttributeSortArray");
		int[] array = new int[intArrayConfig.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = intArrayConfig[i];
		}
		return array;
	}

	public int[] GetVisionMainPercentageAttributeSortArray()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("VisionMainPercentageAttributeSortArray");
		int[] array = new int[intArrayConfig.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = intArrayConfig[i];
		}
		return array;
	}

	public int[] GetVisionSubAttributeSortArray()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("VisionSubAttributeSortArray");
		int[] array = new int[intArrayConfig.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = intArrayConfig[i];
		}
		return array;
	}

	public int[] GetVisionSubPercentageAttributeSortArray()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("VisionSubPercentageAttributeSortArray");
		int[] array = new int[intArrayConfig.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = intArrayConfig[i];
		}
		return array;
	}

	public string GetVisionDestroyCostSpriteByCost(int cost)
	{
		return cost switch
		{
			1 => GetVisionDestroyCost1(), 
			3 => GetVisionDestroyCost3(), 
			_ => GetVisionDestroyCost4(), 
		};
	}

	public string GetVisionDestroyCost1()
	{
		return ConfigCommonParamById.GetStringConfig("VisionFilterSpriteCost1");
	}

	public string GetVisionDestroyCost3()
	{
		return ConfigCommonParamById.GetStringConfig("VisionFilterSpriteCost3");
	}

	public string GetVisionDestroyCost4()
	{
		return ConfigCommonParamById.GetStringConfig("VisionFilterSpriteCost4");
	}

	public string GetVisionRecoveryUnDesperateIcon()
	{
		return ConfigCommonParamById.GetStringConfig("VisionRecoveryUnDesperate");
	}

	public string GetVisionRecoveryDesperateIcon()
	{
		return ConfigCommonParamById.GetStringConfig("VisionRecoveryDesperate");
	}

	public int GetVisionRecommendRuleLevel()
	{
		return ConfigCommonParamById.GetIntConfig("VisionRecommendRuleLevel").Value;
	}

	public int GetPhantomEquipGroupCountMax()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomEquipGroupCount").Value;
	}

	public int GetPhantomEquipHelpGroupId()
	{
		return ConfigCommonParamById.GetIntConfig("VisionEquipHelpGroupId").Value;
	}

	public int GetPhantomRecommendHelpGroupId()
	{
		return ConfigCommonParamById.GetIntConfig("VisionRecommendHelpId").Value;
	}

	public int[] GetVisionAttrSortArray()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("VisionMainViewExtraAttributeForPreset");
		int[] array = new int[intArrayConfig.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = intArrayConfig[i];
		}
		return array;
	}

	public Nullable GetPhantomVicePolishCostByLockCount(int count)
	{
		return ConfigPhantomVicePolishConfigByPropCount.GetConfig(count, true);
	}

	public int GetPhantomSharedCodeCd()
	{
		return ConfigCommonParamById.GetIntConfig("PhBaPlanCodeShareCheckCD") ?? 30;
	}

	protected override bool OnClear()
	{
		TrialPhantomPropMap.Clear();
		return true;
	}

	public static PhantomBattleConfig GetOrCreateInstance()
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
		_Instance = new PhantomBattleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhantomBattleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
