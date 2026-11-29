using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerResultViewData : IWheelTowerResultViewData
{
	public bool EndlessMode { get; set; }

	public int TotalRound { get; set; }

	public int CurrentRound { get; set; }

	public int TotalScore { get; set; }

	public int CurrentScore { get; set; }

	public List<IBossItemData> BossInfoList { get; set; } = new List<IBossItemData>();

	public IWheelTowerResultViewButtonData? LeftButtonData { get; set; }

	public IWheelTowerResultViewButtonData? CenterButtonData { get; set; }

	public IWheelTowerResultViewButtonData? RightButtonData { get; set; }

	public bool? ShowEndlessUnlockTips { get; set; }
}
