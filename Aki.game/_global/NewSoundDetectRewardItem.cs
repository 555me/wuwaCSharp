using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

public class NewSoundDetectRewardItem : LoopScrollSmallItemGrid<INewSoundDetectRewardItemData>
{
	private int ConfigId = -1;

	protected override void OnRefresh(INewSoundDetectRewardItemData data, bool isSelected, int gridIndex)
	{
		InventoryDefine.IGetItemData itemData = data.ItemData.ItemData;
		int count = data.ItemData.Count;
		ConfigId = itemData.ItemId;
		bool haveFinish = data.HaveFinish;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			IsReceivedVisible = haveFinish,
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
