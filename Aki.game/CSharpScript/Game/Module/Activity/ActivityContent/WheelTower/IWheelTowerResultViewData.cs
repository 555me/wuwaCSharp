using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IWheelTowerResultViewData
{
	bool EndlessMode { get; set; }

	int TotalRound { get; set; }

	int CurrentRound { get; set; }

	int TotalScore { get; set; }

	int CurrentScore { get; set; }

	List<IBossItemData> BossInfoList { get; set; }

	IWheelTowerResultViewButtonData? LeftButtonData { get; set; }

	IWheelTowerResultViewButtonData? CenterButtonData { get; set; }

	IWheelTowerResultViewButtonData? RightButtonData { get; set; }

	bool? ShowEndlessUnlockTips { get; set; }
}
