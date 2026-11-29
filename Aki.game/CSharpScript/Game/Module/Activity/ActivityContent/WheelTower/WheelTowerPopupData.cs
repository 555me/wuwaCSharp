using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerPopupData : IWheelTowerPopupData
{
	public int TotalScore { get; set; }

	public int RoundScore { get; set; }

	public int ScoreRecord { get; set; }

	public List<int> TeamRoleIdList { get; set; } = new List<int>();

	public int BuffId { get; set; }
}
