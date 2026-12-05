namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollCollectSmallItemGrid : LoopScrollSmallItemGrid<IDollRewardItemData>
{
	protected override void OnRefresh(IDollRewardItemData data, bool isSelected, int gridIndex)
	{
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = data.ItemInfo.Id,
			BottomText = data.Count.ToString(),
			IsReceivedVisible = false
		};
		Apply(parameters);
		SetUseFixedAsync(bUseFixedAsync: true);
	}
}
