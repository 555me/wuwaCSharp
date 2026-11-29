using System.Collections.Generic;

public class ShipTowerRecordShareData
{
	public required string AreaTitle;

	public required int TotalScore;

	public required int TotalWave;

	public string? GradeResId;

	public required List<ShipTowerRecordItemData> RecordList;

	public required string DateText;
}
