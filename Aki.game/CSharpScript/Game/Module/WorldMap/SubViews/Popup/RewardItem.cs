using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Popup;

public class RewardItem : LoopScrollSmallItemGrid<TPreviewItem>
{
	public int ConfigId;

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		ItemController.Instance?.OpenItemTipsByItemId(ConfigId);
	}

	protected override void OnRefresh(TPreviewItem data, bool isSelected, int gridIndex)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = data.ItemId;
		int count = data.Count;
		if (InventoryConfig.Instance?.GetItemDataTypeByConfigId(ConfigId) == InventoryDefine.EItemDataType.RoleItem)
		{
			Nullable val = RoleConfig.Instance?.GetRoleConfig(ConfigId);
			CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				BottomText = ((count > 0) ? count.ToString() : "")
			};
			int value;
			if (!val.HasValue)
			{
				value = 0;
			}
			else
			{
				RoleInfo valueOrDefault = val.GetValueOrDefault();
				value = valueOrDefault.QualityId;
			}
			characterSmallItemGrid.QualityId = value;
			CharacterSmallItemGrid parameters = characterSmallItemGrid;
			Apply(parameters);
		}
		else
		{
			PropSmallItemGrid parameters2 = new PropSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				BottomText = ((count > 0) ? count.ToString() : "")
			};
			Apply(parameters2);
		}
	}
}
