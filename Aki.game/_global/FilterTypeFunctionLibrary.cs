using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;

public class FilterTypeFunctionLibrary
{
	public static FilterItemData[] GetElementFilterData(int[] idList)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (ElementInfo config in ElementInfoConfig.Instance.GetConfigList(idList))
		{
			ElementInfo current = config;
			string elementInfoLocalName = ElementInfoConfig.Instance.GetElementInfoLocalName(current.Name);
			list.Add(new FilterItemData(current.Id, elementInfoLocalName, current.Icon4));
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetWeaponFilterData(int[] idList)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (Mapping weaponConf in MappingConfig.Instance.GetWeaponConfList())
		{
			Mapping current = weaponConf;
			if (Array.IndexOf(idList, current.Value) >= 0)
			{
				string weaponConfComment = MappingConfig.Instance.GetWeaponConfComment(current.Comment);
				list.Add(new FilterItemData(current.Value, weaponConfComment, current.Icon));
			}
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetPhantomFilterData(int[] idList)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			string monsterNameByMonsterId = CalabashConfig.Instance.GetMonsterNameByMonsterId(num);
			PhantomItem val = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(num)[0];
			int skillId = val.SkillId;
			Nullable phantomSkillBySkillId = PhantomBattleConfig.Instance.GetPhantomSkillBySkillId(skillId);
			object obj;
			if (!phantomSkillBySkillId.HasValue)
			{
				obj = null;
			}
			else
			{
				PhantomSkill valueOrDefault = phantomSkillBySkillId.GetValueOrDefault();
				obj = valueOrDefault.BattleViewIcon;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			string iconPath = (string)obj;
			FilterItemData item = new FilterItemData(num, monsterNameByMonsterId, iconPath);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetDetectFilterData(int[] idList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			string localFilterTextById = AdventureGuideConfig.Instance.GetLocalFilterTextById(num);
			FilterItemData item = new FilterItemData(num, localFilterTextById);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetCookMenuFilterData(int[] idList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int filterId in idList)
		{
			string textById = TextConfig.Instance.GetTextById("Recipe");
			FilterItemData item = new FilterItemData(filterId, textById);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetCookTypeFilterData(int[] idList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			string textById = TextConfig.Instance.GetTextById(num switch
			{
				2 => "Defense", 
				1 => "Attack", 
				_ => "Explore", 
			});
			FilterItemData item = new FilterItemData(num, textById);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetComposeFilterData(int[] idList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int filterId in idList)
		{
			string textById = TextConfig.Instance.GetTextById("Formula");
			FilterItemData item = new FilterItemData(filterId, textById);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetPhantomRarityFilterData(int[] idList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		for (int i = 0; i < idList.Length; i++)
		{
			int filterId = idList[i];
			string id = "CalabashCatchGain_" + filterId;
			string textById = TextConfig.Instance.GetTextById(id);
			FilterItemData item = new FilterItemData(filterId, textById);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetPhantomFettersEquipFilterData(int[] idList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			string id = ((num == 1) ? "PhantomFettersEquip" : "PhantomFettersUnEquip");
			string textById = TextConfig.Instance.GetTextById(id);
			string iconPath = ((num == 1) ? PhantomBattleConfig.Instance.GetFilterEquipTexture() : PhantomBattleConfig.Instance.GetFilterNoEquipTexture());
			FilterItemData item = new FilterItemData(num, textById, iconPath);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetPhantomFettersHasFilterData(int[] idList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			string id = ((num == 1) ? "PhantomFettersHas" : "PhantomFettersUnHas");
			string textById = TextConfig.Instance.GetTextById(id);
			string iconPath = ((num == 1) ? PhantomBattleConfig.Instance.GetFilterOwnTexture() : PhantomBattleConfig.Instance.GetFilterNotOwnTexture());
			FilterItemData item = new FilterItemData(num, textById, iconPath);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetPhantomRarityZeroFilterData(int[] idList)
	{
		return GetPhantomRarityFilterDataByRare(idList, 0);
	}

	private static FilterItemData[] GetPhantomRarityFilterDataByRare(int[] idList, int rare)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			IReadOnlyList<PhantomItem> phantomItemByMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(num);
			if (phantomItemByMonsterId == null || phantomItemByMonsterId.Count == 0)
			{
				continue;
			}
			PhantomBattleConfig instance = PhantomBattleConfig.Instance;
			PhantomItem val = phantomItemByMonsterId[0];
			PhantomRarity value = instance.GetPhantomRareConfig(val.Rarity).Value;
			if (value.Rare == rare)
			{
				string monsterNameByMonsterId = CalabashConfig.Instance.GetMonsterNameByMonsterId(num);
				val = phantomItemByMonsterId[0];
				int skillId = val.SkillId;
				Nullable phantomSkillBySkillId = PhantomBattleConfig.Instance.GetPhantomSkillBySkillId(skillId);
				object obj;
				if (!phantomSkillBySkillId.HasValue)
				{
					obj = null;
				}
				else
				{
					PhantomSkill valueOrDefault = phantomSkillBySkillId.GetValueOrDefault();
					obj = valueOrDefault.BattleViewIcon;
				}
				if (obj == null)
				{
					obj = string.Empty;
				}
				string iconPath = (string)obj;
				FilterItemData item = new FilterItemData(num, monsterNameByMonsterId, iconPath);
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetPhantomRarityOneFilterData(int[] idList)
	{
		return GetPhantomRarityFilterDataByRare(idList, 1);
	}

	public static FilterItemData[] GetPhantomRarityTwoFilterData(int[] idList)
	{
		return GetPhantomRarityFilterDataByRare(idList, 2);
	}

	public static FilterItemData[] GetPhantomRarityThreeFilterData(int[] idList)
	{
		return GetPhantomRarityFilterDataByRare(idList, 3);
	}

	public static FilterItemData[] GetItemQualityFilterData(int[] idList)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			Nullable qualityConfig = ItemConfig.Instance.GetQualityConfig(num);
			QualityInfo val = qualityConfig.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(val.Name, (string)null);
			object iconPath;
			if (!qualityConfig.HasValue)
			{
				iconPath = null;
			}
			else
			{
				val = qualityConfig.GetValueOrDefault();
				iconPath = val.FilterIconPath;
			}
			list.Add(new FilterItemData(num, localTextNew, (string?)iconPath));
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetVisionDestroyCostData(int[] idList)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			PhantomRarity value = PhantomBattleConfig.Instance.GetPhantomRareConfig(num).Value;
			int cost = value.Cost;
			string id = StringUtils.Format("Cost{0}", new string[1] { cost.ToString() });
			string textById = TextConfig.Instance.GetTextById(id);
			string visionDestroyCostSpriteByCost = PhantomBattleConfig.Instance.GetVisionDestroyCostSpriteByCost(cost);
			FilterItemData item = new FilterItemData(num, textById, visionDestroyCostSpriteByCost);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetVisionDestroyQualityData(int[] idList)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			Nullable qualityConfig = ItemConfig.Instance.GetQualityConfig(num);
			QualityInfo val = qualityConfig.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(val.Name, (string)null);
			object iconPath;
			if (!qualityConfig.HasValue)
			{
				iconPath = null;
			}
			else
			{
				val = qualityConfig.GetValueOrDefault();
				iconPath = val.FilterIconPath;
			}
			list.Add(new FilterItemData(num, localTextNew, (string?)iconPath));
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetVisionDestroyFetterGroupData(int[] idList)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(num);
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(fetterGroupById.FetterGroupName, (string)null);
			list.Add(new FilterItemData(num, localTextNew, fetterGroupById.FetterElementPath));
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetVisionDestroyAttribute(int[] idList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			int sortRuleAttributeId = SortConfig.Instance.GetSortRuleAttributeId(num, ESortDataType.Phantom);
			string propertyIndexIcon = PropertyIndexConfig.Instance.GetPropertyIndexIcon(sortRuleAttributeId);
			string sortRuleName = SortConfig.Instance.GetSortRuleName(num, ESortDataType.Phantom);
			list.Add(new FilterItemData(num, sortRuleName, propertyIndexIcon));
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetRoleTagFilterList(int[] idList)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			Nullable roleTagConfig = RoleConfig.Instance.GetRoleTagConfig(num);
			RoleTag value = roleTagConfig.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.TagName, (string)null);
			value = roleTagConfig.Value;
			list.Add(new FilterItemData(num, localTextNew, value.TagIcon));
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetItemDeprecateFilterList(int[] idList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			string text = "";
			switch (num)
			{
			case 1:
				text = "EchoAbandoned";
				break;
			case 2:
				text = "PhantomLocked";
				break;
			case 0:
				text = "PhantomNotLabeled";
				break;
			}
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(text, (string)null);
			string iconPath = ((num == 1) ? PhantomBattleConfig.Instance.GetVisionRecoveryDesperateIcon() : PhantomBattleConfig.Instance.GetVisionRecoveryUnDesperateIcon());
			FilterItemData item = new FilterItemData(num, localTextNew, iconPath);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetVisionGroupAttributeFilterList(int[] idList)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int ruleId in idList)
		{
			int sortRuleAttributeId = SortConfig.Instance.GetSortRuleAttributeId(ruleId, ESortDataType.Attribute);
			int sortRuleAddType = SortConfig.Instance.GetSortRuleAddType(ruleId, ESortDataType.Attribute);
			PropertyIndex value = PropertyIndexConfig.Instance.GetPropertyIndexInfo(sortRuleAttributeId).Value;
			string icon = value.Icon;
			string sortRuleName = SortConfig.Instance.GetSortRuleName(ruleId, ESortDataType.Attribute);
			FilterItemData item = new FilterItemData(sortRuleAttributeId * 10 + sortRuleAddType, sortRuleName, icon);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetFishingTechData(int[] idList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		for (int i = 0; i < idList.Length; i++)
		{
			int filterId = idList[i];
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Fishing_TagName" + filterId, (string)null);
			FilterItemData item = new FilterItemData(filterId, localTextNew);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetFishingTimeData(int[] idList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(FishingDefine.fishingItemTimeText[num], (string)null);
			FilterItemData item = new FilterItemData(num, localTextNew);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetFishingAreaData(int[] idList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		for (int i = 0; i < idList.Length; i++)
		{
			int filterId = idList[i];
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Area_" + filterId + "_Title", (string)null);
			FilterItemData item = new FilterItemData(filterId, localTextNew);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetFishingTypeData(int[] idList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(FishingDefine.fishingItemTypeText[num], (string)null);
			FilterItemData item = new FilterItemData(num, localTextNew);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetDangoAbyssPluginQualityData(int[] idList)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			Nullable abyssQualityById = DangoAbyssConfig.Instance.GetAbyssQualityById(num);
			TextConfig instance = TextConfig.Instance;
			AbyssQuality val = abyssQualityById.Value;
			string multiTextByKey = instance.GetMultiTextByKey(val.Name);
			object iconPath;
			if (!abyssQualityById.HasValue)
			{
				iconPath = null;
			}
			else
			{
				val = abyssQualityById.GetValueOrDefault();
				iconPath = val.FilterIconPath;
			}
			FilterItemData item = new FilterItemData(num, multiTextByKey, (string?)iconPath);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetDangoAbyssPluginPropData(int[] idList)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(num);
			TextConfig instance = TextConfig.Instance;
			PropertyIndex value = propertyIndexInfo.Value;
			string multiTextByKey = instance.GetMultiTextByKey(value.Name);
			value = propertyIndexInfo.Value;
			FilterItemData item = new FilterItemData(num, multiTextByKey, value.Icon);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetDangoAbyssPluginTagData(int[] idList)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			Nullable dangoPluginPropDescById = DangoAbyssConfig.Instance.GetDangoPluginPropDescById(num);
			TextConfig instance = TextConfig.Instance;
			AbyssPluginPropDesc value = dangoPluginPropDescById.Value;
			string multiTextByKey = instance.GetMultiTextByKey(value.Name);
			value = dangoPluginPropDescById.Value;
			FilterItemData item = new FilterItemData(num, multiTextByKey, value.Icon);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetDangoAbyssPluginLockStateData(int[] idList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			string key = ((num == 1) ? "AbyssItem_Lock1" : "AbyssItem_UnLock1");
			string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(key);
			FilterItemData item = new FilterItemData(num, multiTextByKey);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetPhantomManageFirstMainPropData(int[] sortRuleIdList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in sortRuleIdList)
		{
			int sortRuleAttributeId = SortConfig.Instance.GetSortRuleAttributeId(num, ESortDataType.Phantom);
			string propertyIndexIcon = PropertyIndexConfig.Instance.GetPropertyIndexIcon(sortRuleAttributeId);
			string sortRuleName = SortConfig.Instance.GetSortRuleName(num, ESortDataType.Phantom);
			list.Add(new FilterItemData(num, sortRuleName, propertyIndexIcon));
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetPhantomManageCostData(int[] costList)
	{
		List<FilterItemData> list = new List<FilterItemData>();
		for (int i = 0; i < costList.Length; i++)
		{
			int num = costList[i];
			string id = StringUtils.Format("Cost{0}", new string[1] { num.ToString() });
			string textById = TextConfig.Instance.GetTextById(id);
			string visionDestroyCostSpriteByCost = PhantomBattleConfig.Instance.GetVisionDestroyCostSpriteByCost(num);
			FilterItemData item = new FilterItemData(num, textById, visionDestroyCostSpriteByCost);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetPinballRoleBdData(int[] bdIdList)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in bdIdList)
		{
			Nullable pinballBdConfigById = PinballConfig.Instance.GetPinballBdConfigById(num);
			TextConfig instance = TextConfig.Instance;
			PinballBdConfig val = pinballBdConfigById.Value;
			string multiTextByKey = instance.GetMultiTextByKey(val.BdName);
			object iconPath;
			if (!pinballBdConfigById.HasValue)
			{
				iconPath = null;
			}
			else
			{
				val = pinballBdConfigById.GetValueOrDefault();
				iconPath = val.Icon;
			}
			FilterItemData item = new FilterItemData(num, multiTextByKey, (string?)iconPath);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetPinballRoleClassData(int[] classIdList)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in classIdList)
		{
			Nullable pinballClassConfigById = PinballConfig.Instance.GetPinballClassConfigById(num);
			TextConfig instance = TextConfig.Instance;
			PinballClassConfig val = pinballClassConfigById.Value;
			string multiTextByKey = instance.GetMultiTextByKey(val.PinballClassName);
			object iconPath;
			if (!pinballClassConfigById.HasValue)
			{
				iconPath = null;
			}
			else
			{
				val = pinballClassConfigById.GetValueOrDefault();
				iconPath = val.Icon;
			}
			FilterItemData item = new FilterItemData(num, multiTextByKey, (string?)iconPath);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetPinballWeaponTypeData(int[] typeIdList)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in typeIdList)
		{
			Nullable pinballWeaponTypeConfigById = PinballConfig.Instance.GetPinballWeaponTypeConfigById(num);
			TextConfig instance = TextConfig.Instance;
			PinballWeaponType val = pinballWeaponTypeConfigById.Value;
			string multiTextByKey = instance.GetMultiTextByKey(val.Name);
			object iconPath;
			if (!pinballWeaponTypeConfigById.HasValue)
			{
				iconPath = null;
			}
			else
			{
				val = pinballWeaponTypeConfigById.GetValueOrDefault();
				iconPath = val.Icon3;
			}
			FilterItemData item = new FilterItemData(num, multiTextByKey, (string?)iconPath);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetPinballWeaponQualityData(int[] qualityIdList)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in qualityIdList)
		{
			Nullable pinballWeaponQualityConfigById = PinballConfig.Instance.GetPinballWeaponQualityConfigById(num);
			TextConfig instance = TextConfig.Instance;
			PinballWeaponQuality value = pinballWeaponQualityConfigById.Value;
			string multiTextByKey = instance.GetMultiTextByKey(value.Name);
			FilterItemData filterItemData = new FilterItemData(num, multiTextByKey);
			value = pinballWeaponQualityConfigById.Value;
			filterItemData.ChangeColor = value.Color;
			list.Add(filterItemData);
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetRoleLangCustomData(int[] idList)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			Nullable roleLangCustomConfigById = MenuBaseConfig.Instance.GetRoleLangCustomConfigById(num);
			PublicUtil instance = PublicUtil.Instance;
			RoleVoiceLanguage value = roleLangCustomConfigById.Value;
			string configTextByKey = instance.GetConfigTextByKey(value.Text);
			list.Add(new FilterItemData(num, configTextByKey));
		}
		return list.ToArray();
	}

	public static FilterItemData[] GetDiceGameRarityData(int[] idList)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		List<FilterItemData> list = new List<FilterItemData>();
		foreach (int num in idList)
		{
			Nullable rarity = DiceGameConfig.Instance.GetRarity(num);
			object obj;
			if (!rarity.HasValue)
			{
				obj = null;
			}
			else
			{
				DiceGameRarity valueOrDefault = rarity.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew((string)obj, (string)null);
			list.Add(new FilterItemData(num, localTextNew ?? string.Empty));
		}
		return list.ToArray();
	}
}
