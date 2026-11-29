using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;

internal class RewardItem : LoopScrollSmallItemGrid<IRewardItemData>
{
	private int ConfigId = -1;

	protected override void OnRefresh(IRewardItemData data, bool isSelected, int gridIndex)
	{
		InventoryDefine.IGetItemData itemData = data.ItemData.ItemData;
		int count = data.ItemData.Count;
		ConfigId = itemData.ItemId;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			IsReceivedVisible = data.HaveFinish,
			ItemConfigId = ConfigId,
			BottomText = ((count > 0) ? $"{count}" : "")
		};
		Apply(parameters);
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
