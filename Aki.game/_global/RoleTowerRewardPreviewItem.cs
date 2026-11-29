using CSharpScript.Game.Module.Item;

public class RoleTowerRewardPreviewItem : LoopScrollSmallItemGrid<RoleTowerRewardPreviewData>
{
	private int TipsItemId;

	protected override void OnRefresh(RoleTowerRewardPreviewData data, bool isSelected, int gridIndex)
	{
		TipsItemId = data.ItemId;
		Apply(new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = data.ItemId,
			BottomText = data.Count.ToString()
		});
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		if (TipsItemId > 0)
		{
			ItemController.Instance.OpenItemTipsByItemId(TipsItemId);
		}
	}
}
