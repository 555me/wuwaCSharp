using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectPhantomVisionSuitListItem : LoopScrollSmallItemGrid<RoleDevelopPhantomVisionSuitListItemData>
{
	private RoleDevelopPhantomVisionSuitListItemData ItemData;

	protected override void OnRefresh(RoleDevelopPhantomVisionSuitListItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		if (data.RewardData != null)
		{
			RefreshRewardItem(data.RewardData);
		}
		else if (data.MonsterData != null)
		{
			RefreshMonsterItem(data.MonsterData);
		}
	}

	private void RefreshRewardItem(DropRewardItemData data)
	{
		if (InventoryConfig.Instance.GetItemConfigData(data.ItemId) != null)
		{
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = data,
				BottomText = ((data.Count == 0) ? "" : data.Count.ToString()),
				ItemConfigId = data.ItemId
			};
			Apply(parameters);
		}
	}

	private void RefreshMonsterItem(PhantomMonsterItemData data)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Phantom, data.MonsterId) != null;
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(data.MonsterId);
		if (calabashDevelopRewardByMonsterId.HasValue)
		{
			int? itemConfigId = null;
			if (data.QualityId > 0)
			{
				int[] phantomItemIdArrayByMonsterId = PhantomBattleModel.Instance.GetPhantomItemIdArrayByMonsterId(data.MonsterId);
				itemConfigId = phantomItemIdArrayByMonsterId[data.QualityId - 1];
			}
			PhantomSmallItemGrid phantomSmallItemGrid = new PhantomSmallItemGrid
			{
				Data = data,
				ItemConfigId = itemConfigId,
				BottomText = "",
				IsNotFoundVisible = !flag
			};
			CalabashDevelopReward value = calabashDevelopRewardByMonsterId.Value;
			phantomSmallItemGrid.MonsterId = value.MonsterInfoId;
			phantomSmallItemGrid.IconHidden = !flag;
			PhantomSmallItemGrid parameters = phantomSmallItemGrid;
			Apply(parameters);
		}
	}

	protected override void OnExtendToggleClicked()
	{
		RoleDevelopPhantomVisionSuitListItemData itemData = ItemData;
		if (itemData != null)
		{
			if (itemData.RewardData != null)
			{
				ItemController.Instance.OpenItemTipsByItemId(itemData.RewardData.ItemId);
			}
			else if (itemData.MonsterData != null)
			{
				AdventureGuideController.Instance.TryJumpToTargetViewByMonsterId(itemData.MonsterData.MonsterId);
			}
		}
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}
}
