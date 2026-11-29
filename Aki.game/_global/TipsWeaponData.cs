using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

public class TipsWeaponData : ItemTipsData
{
	public string WeaponType = "";

	public int WeaponLevel;

	public int WeaponLimitLevel;

	public int BreachLevel;

	public int BreachMaxLevel;

	public int WeaponStage;

	public string WeaponSkillName = "";

	public string WeaponEffect = "";

	public string[]? WeaponEffectParam;

	public string WeaponDescription = "";

	public ITipsAttributeItemData[]? AttributeData;

	public bool IsEquip;

	public int? EquippedId;

	public TipsWeaponData(ItemTipsParam data)
		: base(data)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(IncId);
		Nullable val = ((IncId != 0) ? attributeItemData.GetConfig().As<WeaponConf>() : InventoryConfig.Instance.GetWeaponItemConfig(ConfigId));
		if (val.HasValue)
		{
			WeaponInstance weaponInstance = ((IncId != 0) ? WeaponModel.Instance.GetWeaponDataByIncId(IncId) : null);
			WeaponConf value;
			Nullable val2;
			if (weaponInstance == null)
			{
				WeaponConfig instance = WeaponConfig.Instance;
				value = val.Value;
				val2 = instance.GetWeaponConfigByItemId(value.ItemId);
			}
			else
			{
				val2 = weaponInstance.GetWeaponConfig();
			}
			Nullable val3 = val2;
			int num = weaponInstance?.GetBreachLevel() ?? 0;
			int num2 = weaponInstance?.GetResonanceLevel() ?? 1;
			Nullable val4;
			if (weaponInstance == null)
			{
				WeaponConfig instance2 = WeaponConfig.Instance;
				value = val3.Value;
				val4 = instance2.GetWeaponBreach(value.BreachId, num);
			}
			else
			{
				val4 = weaponInstance.GetBreachConfig();
			}
			Nullable val5 = val4;
			value = val3.Value;
			int breachId = value.BreachId;
			WeaponConfig instance3 = WeaponConfig.Instance;
			value = val3.Value;
			Nullable weaponResonanceConfig = instance3.GetWeaponResonanceConfig(value.ResonId, num2);
			ItemType = EItemTipsType.Weapon;
			WeaponConfig instance4 = WeaponConfig.Instance;
			value = val3.Value;
			WeaponType = instance4.GetWeaponTypeName(value.WeaponType);
			int num3 = weaponInstance?.GetLevel() ?? 1;
			WeaponBreach value2 = val5.Value;
			int levelLimit = value2.LevelLimit;
			WeaponLevel = num3;
			WeaponLimitLevel = levelLimit;
			BreachLevel = num;
			int weaponBreachMaxLevel = WeaponModel.Instance.GetWeaponBreachMaxLevel(breachId);
			BreachMaxLevel = weaponBreachMaxLevel;
			WeaponStage = num2;
			WeaponReson value3 = weaponResonanceConfig.Value;
			WeaponSkillName = value3.Name;
			value = val3.Value;
			WeaponEffect = value.Desc;
			string[] weaponConfigDescParams = WeaponModel.Instance.GetWeaponConfigDescParams(val3.Value, num2);
			WeaponEffectParam = weaponConfigDescParams;
			value = val3.Value;
			WeaponDescription = value.AttributesDescription;
			List<ITipsAttributeItemData> list = new List<ITipsAttributeItemData>();
			value = val3.Value;
			ConfigPropValue value4 = value.FirstPropId.Value;
			int id = value4.Id;
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(id);
			WeaponModel instance5 = WeaponModel.Instance;
			value = val3.Value;
			int firstCurve = value.FirstCurve;
			value = val3.Value;
			value4 = value.FirstPropId.Value;
			float curveValue = instance5.GetCurveValue(firstCurve, value4.Value, num3, num);
			TipsAttributeItemData tipsAttributeItemData = new TipsAttributeItemData
			{
				Id = id,
				IsMainAttribute = true
			};
			PropertyIndex value5 = propertyIndexInfo.Value;
			tipsAttributeItemData.Name = value5.Name;
			value5 = propertyIndexInfo.Value;
			tipsAttributeItemData.IconPath = value5.Icon;
			tipsAttributeItemData.Value = curveValue;
			value = val3.Value;
			value4 = value.FirstPropId.Value;
			tipsAttributeItemData.IsRatio = value4.IsRatio;
			TipsAttributeItemData item = tipsAttributeItemData;
			value = val3.Value;
			value4 = value.SecondPropId.Value;
			int id2 = value4.Id;
			propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(id2);
			WeaponModel instance6 = WeaponModel.Instance;
			value = val3.Value;
			int secondCurve = value.SecondCurve;
			value = val3.Value;
			value4 = value.SecondPropId.Value;
			float curveValue2 = instance6.GetCurveValue(secondCurve, value4.Value, num3, num);
			TipsAttributeItemData tipsAttributeItemData2 = new TipsAttributeItemData
			{
				Id = id2,
				IsMainAttribute = true
			};
			value5 = propertyIndexInfo.Value;
			tipsAttributeItemData2.Name = value5.Name;
			value5 = propertyIndexInfo.Value;
			tipsAttributeItemData2.IconPath = value5.Icon;
			tipsAttributeItemData2.Value = curveValue2;
			value = val3.Value;
			value4 = value.SecondPropId.Value;
			tipsAttributeItemData2.IsRatio = value4.IsRatio;
			TipsAttributeItemData item2 = tipsAttributeItemData2;
			list.Add(item);
			list.Add(item2);
			AttributeData = list.ToArray();
			if (weaponInstance != null)
			{
				EquippedId = weaponInstance.GetRoleId();
				IsEquip = EquippedId != 0;
			}
		}
	}

	protected override bool OnIsShowIconBig()
	{
		return true;
	}
}
