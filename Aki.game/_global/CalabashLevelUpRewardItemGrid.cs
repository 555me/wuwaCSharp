using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;

public class CalabashLevelUpRewardItemGrid : LoopScrollSmallItemGrid<CalabashRewardItemData>
{
	private int ConfigId;

	protected override void OnRefresh(CalabashRewardItemData data, bool isSelected, int gridIndex)
	{
		ConfigId = data.ItemData.Value.ItemData.ItemId;
		int count = data.ItemData.Value.Count;
		RefreshByConfigId(ConfigId, count, data);
	}

	private void RefreshByConfigId(int itemConfigId, int? count = null, CalabashRewardItemData? data = null)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = itemConfigId;
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(ConfigId) == InventoryDefine.EItemDataType.RoleItem)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(ConfigId);
			CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				BottomText = ((count.GetValueOrDefault() > 0) ? $"{count}" : "")
			};
			RoleInfo value = roleConfig.Value;
			characterSmallItemGrid.QualityId = value.QualityId;
			characterSmallItemGrid.IsReceivedVisible = data != null && data.ReceiveState == ECalabashRewardState.HasReceived;
			CharacterSmallItemGrid parameters = characterSmallItemGrid;
			Apply(parameters);
		}
		else
		{
			PropSmallItemGrid parameters2 = new PropSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				BottomText = ((count.GetValueOrDefault() > 0) ? $"{count}" : ""),
				IsReceivedVisible = (data != null && data.ReceiveState == ECalabashRewardState.HasReceived)
			};
			Apply(parameters2);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		ItemController.Instance.OpenItemTipsByItemId(ConfigId);
	}
}
