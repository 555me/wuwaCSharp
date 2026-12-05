using CSharpScript.Game.Module.Item;

public class ActivityTowerGuideRewardGrid : LoopScrollSmallItemGrid<ITowerGuideRewardItem>
{
	private int ItemConfigId;

	protected override void OnRefresh(ITowerGuideRewardItem data, bool isSelected, int gridIndex)
	{
		ItemConfigId = data.Item.ItemData.ItemId;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			IsLockVisible = data.IsLock,
			BottomText = data.Item.Count.ToString(),
			ItemConfigId = data.Item.ItemData.ItemId,
			IsDisable = data.IsLock,
			IsReceivableVisible = data.IsReceivableVisible
		};
		Apply(parameters);
		SetDisableComponentColor("365988", data.IsLock);
		SetSelected(bSelected: false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		ItemController.Instance.OpenItemTipsByItemId(ItemConfigId);
	}
}
