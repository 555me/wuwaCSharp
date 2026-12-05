using CSharpScript.Game.Module.Inventory;

public class GachaSmallItemGrid : LoopScrollSmallItemGrid<int>
{
	protected override void OnRefresh(int itemId, bool isSelected, int gridIndex)
	{
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId) == InventoryDefine.EItemDataType.RoleItem)
		{
			CharacterSmallItemGrid parameters = new CharacterSmallItemGrid
			{
				ItemConfigId = itemId,
				Data = null
			};
			Apply(parameters);
		}
		else
		{
			PropSmallItemGrid parameters2 = new PropSmallItemGrid
			{
				Data = null,
				ItemConfigId = itemId
			};
			Apply(parameters2);
			SetToggleInteractive(state: false);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
	}
}
