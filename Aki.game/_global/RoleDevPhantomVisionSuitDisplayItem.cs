using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

public class RoleDevPhantomVisionSuitDisplayItem : LoopScrollSmallItemGrid<IRoleDevPhantomSuitDisplayItemData>
{
	private IRoleDevPhantomSuitDisplayItemData? ItemData;

	protected override void OnRefresh(IRoleDevPhantomSuitDisplayItemData data, bool isSelected, int gridIndex)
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
		SetSelected(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	private void RefreshRewardItem(IDropRewardItemData data)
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

	protected override void OnExtendToggleClicked()
	{
		IDropRewardItemData dropRewardItemData = ItemData?.RewardData;
		if (dropRewardItemData != null)
		{
			ItemController.Instance.OpenItemTipsByItemId(dropRewardItemData.ItemId);
			return;
		}
		IPhantomMonsterItemData phantomMonsterItemData = ItemData?.MonsterData;
		if (phantomMonsterItemData != null)
		{
			AdventureGuideController.Instance.TryJumpToTargetViewByMonsterId(phantomMonsterItemData.MonsterId);
		}
	}

	private void RefreshMonsterItem(IPhantomMonsterItemData data)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		bool flag = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Phantom, data.MonsterId) != null;
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(data.RoleId);
		int? visionRoleHeadInfo = null;
		if (roleInstanceById != null)
		{
			Dictionary<int, PhantomDataBase> dictionary = roleInstanceById.GetPhantomData()?.GetDataMap();
			if (dictionary != null)
			{
				foreach (KeyValuePair<int, PhantomDataBase> item in dictionary)
				{
					PhantomDataBase value = item.Value;
					if (value != null)
					{
						PhantomItem config = value.GetConfig();
						if (config.MonsterId == data.MonsterId)
						{
							visionRoleHeadInfo = roleInstanceById.GetRoleId();
							break;
						}
					}
				}
			}
		}
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(data.MonsterId);
		if (!calabashDevelopRewardByMonsterId.HasValue)
		{
			return;
		}
		int? itemConfigId = null;
		if (data.QualityId > 0)
		{
			int[] phantomItemIdArrayByMonsterId = PhantomBattleModel.Instance.GetPhantomItemIdArrayByMonsterId(data.MonsterId);
			if (phantomItemIdArrayByMonsterId != null && phantomItemIdArrayByMonsterId.Length != 0 && data.QualityId - 1 < phantomItemIdArrayByMonsterId.Length)
			{
				itemConfigId = phantomItemIdArrayByMonsterId[data.QualityId - 1];
			}
		}
		PhantomSmallItemGrid phantomSmallItemGrid = new PhantomSmallItemGrid
		{
			Data = data,
			ItemConfigId = itemConfigId,
			BottomText = "",
			IsNotFoundVisible = !flag
		};
		CalabashDevelopReward value2 = calabashDevelopRewardByMonsterId.Value;
		phantomSmallItemGrid.MonsterId = value2.MonsterInfoId;
		phantomSmallItemGrid.IconHidden = !flag;
		phantomSmallItemGrid.VisionRoleHeadInfo = visionRoleHeadInfo;
		PhantomSmallItemGrid parameters = phantomSmallItemGrid;
		Apply(parameters);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}
}
