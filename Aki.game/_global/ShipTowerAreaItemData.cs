using System.Collections.Generic;

public class ShipTowerAreaItemData
{
	public required int Id;

	public int? Index;

	public required string Name;

	public required string Desc;

	public string? TimeContent;

	public bool? IsFinish;

	public bool? IsRedPoint;

	public bool? IsEndless;

	public int? MaxScore;

	public List<ShipTowerRewardItemData>? RewardList;

	public List<ShipTowerRecordItemData>? RecordList;
}
