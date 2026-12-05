using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Inventory;

public class CommonTipsComponentUtil
{
	public static WeaponTipsData? GetWeaponTipsDataByUniqueId(int uniqueId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(uniqueId);
		if (attributeItemData == null)
		{
			return null;
		}
		TItemConfig config = attributeItemData.GetConfig();
		if (attributeItemData.GetItemDataType() != InventoryDefine.EItemDataType.WeaponItem)
		{
			return null;
		}
		return GetWeaponTipsData(config.As<WeaponConf>().Value, uniqueId);
	}

	public static PhantomTipsData? GetPhantomTipsDataByUniqueId(int uniqueId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(uniqueId);
		if (attributeItemData == null)
		{
			return null;
		}
		TItemConfig config = attributeItemData.GetConfig();
		if (attributeItemData.GetItemDataType() != InventoryDefine.EItemDataType.PhantomItem)
		{
			return null;
		}
		return GetPhantomTipsData(config.As<PhantomItem>().Value, uniqueId);
	}

	public static CommonTipsBaseData? GetTipsDataByItemId(int itemId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		return InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId) switch
		{
			InventoryDefine.EItemDataType.WeaponItem => (CommonTipsBaseData?)GetWeaponTipsData(InventoryConfig.Instance.GetWeaponItemConfig(itemId).Value, itemId), 
			InventoryDefine.EItemDataType.PhantomItem => GetPhantomTipsData(InventoryConfig.Instance.GetPhantomItemConfig(itemId).Value, itemId), 
			_ => null, 
		};
	}

	public static WeaponTipsData? GetWeaponTipsDataByItemId(int itemId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponItemConfig = InventoryConfig.Instance.GetWeaponItemConfig(itemId);
		if (!weaponItemConfig.HasValue)
		{
			return null;
		}
		return GetWeaponTipsData(weaponItemConfig.Value);
	}

	public static PhantomTipsData? GetPhantomTipsDataByItemId(int itemId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable phantomItemConfig = InventoryConfig.Instance.GetPhantomItemConfig(itemId);
		if (!phantomItemConfig.HasValue)
		{
			return null;
		}
		return GetPhantomTipsData(phantomItemConfig.Value);
	}

	protected static WeaponTipsData GetWeaponTipsData(WeaponConf config, int? incId = null)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		WeaponTipsData weaponTipsData = new WeaponTipsData();
		WeaponInstance weaponInstance = (incId.HasValue ? WeaponModel.Instance.GetWeaponDataByIncId(incId.Value) : null);
		Nullable val = ((weaponInstance != null) ? weaponInstance.GetWeaponConfig() : WeaponConfig.Instance.GetWeaponConfigByItemId(config.ItemId));
		int num = weaponInstance?.GetBreachLevel() ?? 0;
		int resonanceLevel = weaponInstance?.GetResonanceLevel() ?? 1;
		WeaponConf value;
		Nullable val2;
		if (weaponInstance == null)
		{
			WeaponConfig instance = WeaponConfig.Instance;
			value = val.Value;
			val2 = instance.GetWeaponBreach(value.BreachId, num);
		}
		else
		{
			val2 = weaponInstance.GetBreachConfig();
		}
		Nullable val3 = val2;
		int level = weaponInstance?.GetLevel() ?? 1;
		WeaponBreach value2 = val3.Value;
		int levelLimit = value2.LevelLimit;
		string textById = TextConfig.Instance.GetTextById("WeaponLevelUpLevelText");
		value = val.Value;
		int breachId = value.BreachId;
		int weaponBreachMaxLevel = WeaponModel.Instance.GetWeaponBreachMaxLevel(breachId);
		WeaponModel instance2 = WeaponModel.Instance;
		value = val.Value;
		int firstCurve = value.FirstCurve;
		value = val.Value;
		ConfigPropValue value3 = value.FirstPropId.Value;
		float curveValue = instance2.GetCurveValue(firstCurve, value3.Value, level, num);
		CSharpScript.Game.Module.Common.AttributeData attributeData = new CSharpScript.Game.Module.Common.AttributeData();
		value = val.Value;
		value3 = value.FirstPropId.Value;
		attributeData.Id = value3.Id;
		value = val.Value;
		value3 = value.FirstPropId.Value;
		attributeData.IsRatio = value3.IsRatio;
		attributeData.CurValue = curveValue;
		CSharpScript.Game.Module.Common.AttributeData item = attributeData;
		WeaponModel instance3 = WeaponModel.Instance;
		value = val.Value;
		int secondCurve = value.SecondCurve;
		value = val.Value;
		value3 = value.SecondPropId.Value;
		float curveValue2 = instance3.GetCurveValue(secondCurve, value3.Value, level, num);
		CSharpScript.Game.Module.Common.AttributeData attributeData2 = new CSharpScript.Game.Module.Common.AttributeData();
		value = val.Value;
		value3 = value.SecondPropId.Value;
		attributeData2.Id = value3.Id;
		value = val.Value;
		value3 = value.SecondPropId.Value;
		attributeData2.IsRatio = value3.IsRatio;
		attributeData2.CurValue = curveValue2;
		CSharpScript.Game.Module.Common.AttributeData item2 = attributeData2;
		weaponTipsData.IncId = incId;
		weaponTipsData.ConfigId = config.ItemId;
		weaponTipsData.Name = config.WeaponName;
		weaponTipsData.QualityId = config.QualityId;
		weaponTipsData.ItemType = CommonComponentDefine.ECommonTipsType.Weapon;
		weaponTipsData.BgDescription = config.BgDescription;
		weaponTipsData.LevelText = StringUtils.Format(textById, new string[2]
		{
			level.ToString(),
			levelLimit.ToString()
		});
		weaponTipsData.CurrentStar = num;
		weaponTipsData.MaxStar = weaponBreachMaxLevel;
		WeaponConfig instance4 = WeaponConfig.Instance;
		value = val.Value;
		weaponTipsData.Type = instance4.GetWeaponTypeName(value.WeaponType);
		weaponTipsData.AttributeList.Add(item);
		weaponTipsData.AttributeList.Add(item2);
		weaponTipsData.ResonanceLevel = resonanceLevel;
		if (weaponInstance != null)
		{
			weaponTipsData.EquippedId = weaponInstance.GetRoleId();
			if (weaponTipsData.EquippedId != 0)
			{
				RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(weaponTipsData.EquippedId);
				RoleInfo roleConfig = roleDataById.GetRoleConfig();
				weaponTipsData.EquippedIcon = roleConfig.RoleHeadIcon;
				weaponTipsData.EquippedName = roleDataById.GetName();
			}
		}
		return weaponTipsData;
	}

	protected static PhantomTipsData GetPhantomTipsData(PhantomItem config, int? incId = null)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		PhantomTipsData phantomTipsData = new PhantomTipsData();
		PhantomBattleModel instance = PhantomBattleModel.Instance;
		PhantomBattleData phantomBattleData = (incId.HasValue ? instance.GetPhantomBattleData(incId.Value) : null);
		int itemId = config.ItemId;
		PhantomQuality value = PhantomBattleConfig.Instance.GetPhantomQualityByItemQuality(config.QualityId).Value;
		int levelLimit = value.LevelLimit;
		int level = phantomBattleData?.GetPhantomLevel() ?? 1;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(config.TypeDescription, (string)null);
		phantomTipsData.Name = config.MonsterName;
		phantomTipsData.IncId = incId;
		phantomTipsData.ConfigId = itemId;
		phantomTipsData.QualityId = config.QualityId;
		phantomTipsData.ItemType = CommonComponentDefine.ECommonTipsType.Phantom;
		string textById = TextConfig.Instance.GetTextById("LevelShow");
		phantomTipsData.LevelText = StringUtils.Format(textById, new string[1] { level.ToString() });
		string textById2 = TextConfig.Instance.GetTextById("RoleMaxLevel02");
		phantomTipsData.MaxLevelText = StringUtils.Format(textById2, new string[1] { levelLimit.ToString() });
		phantomTipsData.Level = level;
		phantomTipsData.Type = localTextNew ?? "";
		phantomTipsData.PhantomId = config.MonsterId;
		int? equipRole = PhantomBattleController.Instance.GetEquipRole(incId.Value);
		if (equipRole.HasValue)
		{
			phantomTipsData.EquippedId = equipRole.Value;
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(equipRole.Value);
			RoleInfo roleConfig = roleDataById.GetRoleConfig();
			phantomTipsData.EquippedIcon = roleConfig.RoleHeadIcon;
			phantomTipsData.EquippedName = roleDataById.GetName();
		}
		phantomTipsData.RarityId = "CalabashCatchGain_" + config.Rarity;
		Nullable elementConfig = CommonConfig.Instance.GetElementConfig(config.ElementType(0));
		ElementInfo value2 = elementConfig.Value;
		phantomTipsData.PropertyTexture = value2.Icon;
		phantomTipsData.PropertyId = config.ElementType(0);
		PhantomBattleInstance phantomInstanceByItemId = instance.GetPhantomInstanceByItemId(itemId);
		PhantomSkill value3;
		PhantomItem value4;
		if (phantomInstanceByItemId != null)
		{
			Nullable phantomSkillInfoByLevel = phantomInstanceByItemId.GetPhantomSkillInfoByLevel();
			value3 = phantomSkillInfoByLevel.Value;
			phantomTipsData.MainSkillText = value3.DescriptionEx;
			PhantomBattleConfig instance2 = PhantomBattleConfig.Instance;
			value3 = phantomSkillInfoByLevel.Value;
			string[] phantomSkillDescExBySkillIdAndQuality = instance2.GetPhantomSkillDescExBySkillIdAndQuality(value3.Id, config.QualityId);
			phantomTipsData.MainSkillParameter = phantomSkillDescExBySkillIdAndQuality;
			value4 = phantomInstanceByItemId.PhantomItem.Value;
			phantomTipsData.SkillIcon = value4.SkillIcon;
		}
		else
		{
			PhantomBattleConfig instance3 = PhantomBattleConfig.Instance;
			Nullable phantomItemById = instance3.GetPhantomItemById(itemId);
			if (phantomItemById.HasValue)
			{
				value4 = phantomItemById.Value;
				int skillId = value4.SkillId;
				Nullable phantomSkillBySkillId = instance3.GetPhantomSkillBySkillId(skillId);
				if (phantomSkillBySkillId.HasValue)
				{
					value3 = phantomSkillBySkillId.Value;
					phantomTipsData.MainSkillText = value3.DescriptionEx;
					string[] phantomSkillDescExByPhantomSkillIdAndQuality = PhantomBattleConfig.Instance.GetPhantomSkillDescExByPhantomSkillIdAndQuality(skillId, config.QualityId);
					phantomTipsData.MainSkillParameter = phantomSkillDescExByPhantomSkillIdAndQuality;
					value4 = phantomItemById.Value;
					phantomTipsData.SkillIcon = value4.SkillIcon;
				}
			}
		}
		phantomTipsData.IsBreak = false;
		List<PhantomPropInfo> list = phantomBattleData?.GetPhantomMainProp();
		phantomTipsData.IsMain = PhantomBattleController.Instance.CheckIsMain(incId.Value);
		if (list != null && list.Count > 0)
		{
			foreach (PhantomPropInfo item in list)
			{
				PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(item.PhantomPropId);
				Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(phantomMainPropertyItemId.PropId);
				PropertyIndex value5 = propertyIndexInfo.Value;
				bool isPercent = value5.IsPercent;
				List<CommonComponentDefine.TipsAttributeData> mainAttributeList = phantomTipsData.MainAttributeList;
				value5 = propertyIndexInfo.Value;
				mainAttributeList.Add(new CommonComponentDefine.TipsAttributeData(value5.Id, item.Value, isPercent));
			}
		}
		List<PhantomPropInfo> list2 = phantomBattleData?.GetPhantomSubProp();
		phantomTipsData.IsSub = PhantomBattleController.Instance.CheckIsSub(incId.Value);
		if (list2 != null && list2.Count > 0)
		{
			phantomTipsData.IsUnlockSub = true;
			foreach (PhantomPropInfo item2 in list2)
			{
				PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(item2.PhantomPropId);
				bool isRatio = phantomSubPropertyById.AddType == 2;
				phantomTipsData.SubAttributeList.Add(new CommonComponentDefine.TipsAttributeData(item2.PhantomPropId, item2.Value, isRatio));
			}
		}
		return phantomTipsData;
	}
}
