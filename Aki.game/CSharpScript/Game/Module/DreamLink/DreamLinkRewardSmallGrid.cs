using CSharpScript.Game.Module.Item;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkRewardSmallGrid : LoopScrollSmallItemGrid<IDreamLinkRewardGridData>
{
	private IDreamLinkRewardGridData? RewardData;

	private int ConfigId;

	protected override void OnRefresh(IDreamLinkRewardGridData data, bool isSelected, int gridIndex)
	{
		RewardData = data;
		TItem item = data.Item;
		int count = item.Count;
		ConfigId = item.ItemData.ItemId;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = ConfigId,
			BottomText = ((count > 0) ? $"{count}" : ""),
			IsReceivedVisible = (data.Status == EActivityTaskState.FinishedAndClaimed)
		};
		Apply(parameters);
		SetReceivableVisible(data.Status == EActivityTaskState.FinishedAndUnclaimed);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		if (RewardData.Status == EActivityTaskState.FinishedAndUnclaimed)
		{
			RewardData.ReceiveDelegate();
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(ConfigId);
		}
	}
}
