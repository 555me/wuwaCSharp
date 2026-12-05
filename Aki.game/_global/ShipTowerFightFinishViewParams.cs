using System.Collections.Generic;
using CSharpScript.Game.Module.ItemReward;

public class ShipTowerFightFinishViewParams
{
	public int TotalScore;

	public string? GradeResId;

	public bool IsNewRecord;

	public bool IsEndless;

	public List<IRewardExploreConfirmButton> ButtonList;

	public List<ShipTowerFightFinishItemData> AreaList;
}
