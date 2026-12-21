using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardSmallItemGrid : LoopScrollSmallItemGrid<RewardItemData>
{
	private RewardItemData? ItemData;

	protected override void OnStart()
	{
		SetUseFixedAsync(bUseFixedAsync: true);
	}

	protected override void OnAddEvents()
	{
		base.OnAddEvents();
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, OnFuncValueChange);
	}

	protected override void OnRemoveEvents()
	{
		base.OnRemoveEvents();
		EventSystem.Instance.Remove(EEventName.OnItemFuncValueChange, (Delegate)new Action<int>(OnFuncValueChange));
	}

	protected override void OnRefresh(RewardItemData data, bool isSelected, int gridIndex)
	{
		RefreshByData(data);
	}

	private void RefreshByData(RewardItemData data)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		ItemConfig config = data.GetConfig();
		int configId = data.ConfigId;
		string topRightTextId = null;
		string topRightTextBgColor = null;
		string topRightTextColor = null;
		EDropItemType dropItemType = data.GetDropItemType();
		bool value = false;
		switch (dropItemType)
		{
		case EDropItemType.Activity:
			if (!data.IsDailyActivityReward || !DailyActivityModel.Instance.ShouldShowLivenessRewardDoubleTag(configId))
			{
				topRightTextId = "Reward_Tag_Extra";
				topRightTextBgColor = ConfigCommonParamById.GetStringConfig("Reward_Tag_Extra_Bg_Color");
				topRightTextColor = ConfigCommonParamById.GetStringConfig("Reward_Tag_Extra_Text_Color");
			}
			else
			{
				value = true;
			}
			break;
		case EDropItemType.MultiTimeExchange:
			topRightTextId = "Reward_Tag_Magnification";
			topRightTextBgColor = ConfigCommonParamById.GetStringConfig("Reward_Tag_Magnification_Bg_Color");
			topRightTextColor = ConfigCommonParamById.GetStringConfig("Reward_Tag_Magnification_Text_Color");
			break;
		}
		bool flag = true;
		switch (config.ItemDataType)
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(configId);
			CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid
			{
				Data = data,
				ItemConfigId = configId
			};
			RoleInfo value3 = roleConfig.Value;
			characterSmallItemGrid.BottomTextId = value3.Name;
			value3 = roleConfig.Value;
			characterSmallItemGrid.QualityId = value3.QualityId;
			characterSmallItemGrid.TopRightTextId = topRightTextId;
			characterSmallItemGrid.TopRightTextBgColor = topRightTextBgColor;
			characterSmallItemGrid.TopRightTextColor = topRightTextColor;
			characterSmallItemGrid.IsDoubleRewardVisible = value;
			CharacterSmallItemGrid parameters2 = characterSmallItemGrid;
			Apply(parameters2);
			return;
		}
		case InventoryDefine.EItemDataType.PhantomItem:
		{
			PhantomItem value2 = PhantomBattleConfig.Instance.GetPhantomItemById(configId).Value;
			if (value2.ParentMonsterId == 0)
			{
				PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(data.UniqueId);
				PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(data.UniqueId);
				if (phantomItemData != null && phantomBattleData != null)
				{
					PhantomSmallItemGrid parameters = new PhantomSmallItemGrid
					{
						Data = data,
						ItemConfigId = configId,
						TopRightTextId = topRightTextId,
						TopRightTextBgColor = topRightTextBgColor,
						TopRightTextColor = topRightTextColor,
						FetterGroupId = phantomBattleData.GetFetterGroupId(),
						IsPhantomLock = phantomItemData.GetIsLock(),
						IsPhantomDeprecate = phantomItemData.GetIsDeprecated(),
						IsDoubleRewardVisible = value,
						BottomText = ((data.Count > 1) ? $"x{data.Count}" : null)
					};
					Apply(parameters);
					return;
				}
			}
			break;
		}
		case InventoryDefine.EItemDataType.MotorStickerItem:
		case InventoryDefine.EItemDataType.MotorFrameItem:
		case InventoryDefine.EItemDataType.MotorDecorationItem:
		case InventoryDefine.EItemDataType.MotorSkinItem:
		case InventoryDefine.EItemDataType.MechaModelItem:
		case InventoryDefine.EItemDataType.MechaPartItem:
		case InventoryDefine.EItemDataType.MechaDyeColorItem:
		case InventoryDefine.EItemDataType.MechaChromaItem:
			flag = false;
			break;
		}
		PropSmallItemGrid parameters3 = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = configId,
			BottomText = (flag ? $"x{data.Count}" : ""),
			TopRightTextId = topRightTextId,
			TopRightTextBgColor = topRightTextBgColor,
			TopRightTextColor = topRightTextColor,
			RoleDevelopStateTagType = data.GetRoleDevelopStateTagType(),
			IsTimeFlagVisible = data.GetShowTimeFlag(),
			IsDoubleRewardVisible = value
		};
		Apply(parameters3);
	}

	private void OnFuncValueChange(int uniqueId)
	{
		if (ItemData != null && ItemData.UniqueId == uniqueId)
		{
			RefreshByData(ItemData);
		}
	}
}
