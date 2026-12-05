using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;

public class InventoryGiftCellItem : SmallItemGrid
{
	private GiftItemData? GiftItemData;

	public void RefreshByConfigId(GiftItemData giftItemData)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		GiftItemData = giftItemData;
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(giftItemData.ItemId) == InventoryDefine.EItemDataType.RoleItem)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(giftItemData.ItemId);
			CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid
			{
				Data = null,
				ItemConfigId = giftItemData.ItemId,
				BottomText = ""
			};
			RoleInfo value = roleConfig.Value;
			characterSmallItemGrid.QualityId = value.QualityId;
			characterSmallItemGrid.IsReceivedVisible = false;
			CharacterSmallItemGrid parameters = characterSmallItemGrid;
			Apply(parameters);
		}
		else if (GiftItemData.PhantomItemData != null)
		{
			PhantomSmallItemGrid parameters2 = new PhantomSmallItemGrid
			{
				Data = null,
				ItemConfigId = giftItemData.ItemId,
				BottomText = "",
				IsReceivedVisible = false,
				FetterGroupId = GiftItemData.PhantomItemData.FetterGroupId
			};
			Apply(parameters2);
		}
		else
		{
			PropSmallItemGrid parameters3 = new PropSmallItemGrid
			{
				Data = null,
				ItemConfigId = giftItemData.ItemId,
				BottomText = "",
				IsReceivedVisible = false
			};
			Apply(parameters3);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		bool canSkip = UiManager.Instance.IsViewShow(EUiViewName.InventoryView);
		if (GiftItemData.PhantomItemData != null)
		{
			ItemController.Instance.OpenItemTipsByExtraParam(GiftItemData.IncId, GiftItemData.PhantomItemData.Id, GiftItemData.PhantomItemData, canSkip);
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemUid(GiftItemData.IncId, GiftItemData.ItemId, canSkip);
		}
	}
}
