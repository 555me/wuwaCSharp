using System.Collections.Generic;

public class ShipTowerRewardItemData
{
	public required int Id;

	public required string TitleKey;

	public required List<TItem> RewardList;

	public required bool IsReceive;

	public required bool IsProgress;

	public required bool IsCompleted;

	public required int TotalScore;
}
