using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Phantom.Vision.View;

public class TipsVisionData : ItemTipsData
{
	public int VisionId;

	public string VisionType = "";

	public int Cost;

	public string UpgradeLevel = "";

	public string MainSkillText = "";

	public string[]? MainSkillParams;

	public string? SkillUniqueText;

	public string[]? SkillUniqueTextParam;

	public int? SkillUniqueRoleId;

	public ITipsAttributeItemData[]? AttributeData;

	public bool IsEquip;

	public int? EquippedId;

	public int StackCount = 1;

	public int SelectedCount;

	public bool CanStack;

	public VisionDetailInfoComponentData? VisionDetailInfoComponentData;

	public TipsVisionData(ItemTipsParam tipsParam)
		: base(tipsParam)
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		object? extraParam = tipsParam.ExtraParam;
		PhantomItem val = (PhantomItem)((extraParam is PhantomItem) ? extraParam : null);
		AttributeItemData attributeItemData = null;
		attributeItemData = ((val == null) ? InventoryModel.Instance.GetAttributeItemData(IncId) : InventoryModel.Instance.GetPhantomItemDataByPhantomItem(val));
		if (val != null)
		{
			StackCount = Math.Max(1, val.StackCount);
		}
		else if (attributeItemData is PhantomItemData phantomItemData)
		{
			StackCount = phantomItemData.GetStackCount();
		}
		Nullable phantomItemConfig = InventoryConfig.Instance.GetPhantomItemConfig(ConfigId);
		Nullable val2 = ((IncId != 0) ? attributeItemData.GetConfig().As<PhantomItem>() : phantomItemConfig);
		if (!val2.HasValue)
		{
			return;
		}
		PhantomBattleModel instance = PhantomBattleModel.Instance;
		PhantomBattleData phantomBattleData = null;
		phantomBattleData = ((val == null) ? ((IncId != 0) ? instance.GetPhantomBattleData(IncId) : null) : PhantomBattleModel.Instance.GetPhantomBattleDataByPhantomItem(val));
		int level = phantomBattleData?.GetPhantomLevel() ?? 0;
		int quality = phantomBattleData?.GetQuality() ?? 1;
		CanStack = PhantomStackUtil.CanStackWithSameSpec(phantomBattleData);
		ItemType = EItemTipsType.Vision;
		PhantomItem value = val2.Value;
		VisionId = value.MonsterId;
		value = val2.Value;
		int rarity = value.Rarity;
		PhantomRarity value2 = ConfigPhantomRarityByRare.GetConfig(rarity, true).Value;
		VisionType = value2.Desc;
		value2 = PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity).Value;
		Cost = value2.Cost;
		ConfigId = phantomBattleData?.GetConfigId(useSkin: true) ?? ConfigId;
		Title = ((phantomBattleData != null) ? phantomBattleData.GetMonsterName() : Title);
		string textById = TextConfig.Instance.GetTextById("VisionLevel");
		UpgradeLevel = StringUtils.Format(textById, new string[1] { level.ToString() });
		VisionDetailInfoComponentData visionDetailInfoComponentData = new VisionDetailInfoComponentData();
		if (phantomItemConfig.HasValue && phantomBattleData == null)
		{
			value = phantomItemConfig.Value;
			int skillId = value.SkillId;
			Nullable phantomSkillBySkillId = PhantomBattleConfig.Instance.GetPhantomSkillBySkillId(skillId);
			if (phantomSkillBySkillId.HasValue)
			{
				PhantomSkill value3 = phantomSkillBySkillId.Value;
				MainSkillText = value3.DescriptionEx;
				MainSkillParams = PhantomBattleConfig.Instance.GetPhantomSkillDescExByPhantomSkillIdAndQuality(skillId, quality);
				foreach (VisionDetailDesc item3 in VisionDetailDesc.ConvertVisionSkillDescToDescData(phantomSkillBySkillId.Value, level, ifMainPosition: true, ifPreview: true, quality))
				{
					visionDetailInfoComponentData.AddDescData(item3);
				}
			}
		}
		List<ITipsAttributeItemData> list = new List<ITipsAttributeItemData>();
		List<AttrListScrollData> list2 = phantomBattleData?.GetMainPropShowAttributeList(CommonComponentDefine.EAttributeType.PhantomType);
		PropertyIndex value4;
		if (list2 != null)
		{
			foreach (AttrListScrollData item4 in list2)
			{
				Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(item4.Id);
				TipsAttributeItemData tipsAttributeItemData = new TipsAttributeItemData
				{
					Id = item4.Id,
					IsMainAttribute = true
				};
				value4 = propertyIndexInfo.Value;
				tipsAttributeItemData.Name = value4.Name;
				value4 = propertyIndexInfo.Value;
				tipsAttributeItemData.IconPath = value4.Icon;
				tipsAttributeItemData.Value = item4.BaseValue;
				tipsAttributeItemData.IsRatio = item4.IsRatio;
				TipsAttributeItemData item = tipsAttributeItemData;
				list.Add(item);
			}
		}
		List<AttrListScrollData> list3 = phantomBattleData?.GetSubPropShowAttributeList(CommonComponentDefine.EAttributeType.PhantomType);
		if (list3 != null)
		{
			foreach (AttrListScrollData item5 in list3)
			{
				Nullable propertyIndexInfo2 = PropertyIndexConfig.Instance.GetPropertyIndexInfo(item5.Id);
				TipsAttributeItemData tipsAttributeItemData2 = new TipsAttributeItemData
				{
					Id = item5.Id,
					IsMainAttribute = false
				};
				value4 = propertyIndexInfo2.Value;
				tipsAttributeItemData2.Name = value4.Name;
				value4 = propertyIndexInfo2.Value;
				tipsAttributeItemData2.IconPath = value4.Icon;
				tipsAttributeItemData2.Value = item5.BaseValue;
				tipsAttributeItemData2.IsRatio = item5.IsRatio;
				TipsAttributeItemData item2 = tipsAttributeItemData2;
				list.Add(item2);
			}
		}
		AttributeData = list.ToArray();
		int? equipRole = PhantomBattleController.Instance.GetEquipRole(IncId);
		if (equipRole.HasValue)
		{
			EquippedId = equipRole;
			IsEquip = EquippedId != 0;
		}
		visionDetailInfoComponentData.DataBase = phantomBattleData;
		int num = -1;
		List<VisionFetterData> list4 = phantomBattleData?.GetPreviewShowFetterList(-1, 0);
		bool ifPreview = true;
		if (phantomBattleData != null)
		{
			foreach (VisionDetailDesc item6 in VisionDetailDesc.ConvertVisionSkillDescToDescData(phantomBattleData.GetNormalSkillConfig().Value, phantomBattleData.GetPhantomLevel(), num == -1, ifPreview, quality))
			{
				visionDetailInfoComponentData.AddDescData(item6);
			}
		}
		if (list4 != null)
		{
			foreach (VisionDetailDesc item7 in VisionDetailDesc.ConvertVisionFetterDataToDetailDescData(list4, ifEquipSameMonster: false))
			{
				visionDetailInfoComponentData.AddDescData(item7);
			}
		}
		VisionDetailInfoComponentData = visionDetailInfoComponentData;
	}

	protected override bool OnIsShowIconBig()
	{
		return true;
	}
}
