using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IWheelTowerPopupData
{
	int TotalScore { get; set; }

	int RoundScore { get; set; }

	int ScoreRecord { get; set; }

	List<int> TeamRoleIdList { get; set; }

	int BuffId { get; set; }
}
