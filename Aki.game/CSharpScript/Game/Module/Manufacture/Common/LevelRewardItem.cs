using CSharpScript.Game.Module.Item;

namespace CSharpScript.Game.Module.Manufacture.Common;

public class LevelRewardItem : LoopScrollSmallItemGrid<IRewardData>
{
	protected override void OnRefresh(IRewardData data, bool isSelected, int gridIndex)
	{
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = data.RewardId,
			BottomText = ((data.Count > 0) ? $"{data.Count}" : ""),
			IsReceivedVisible = data.IsGet
		};
		Apply(parameters);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		if (Data is IRewardData rewardData)
		{
			ItemController.Instance.OpenItemTipsByItemId(rewardData.RewardId);
		}
	}
}
