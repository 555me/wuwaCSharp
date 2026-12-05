using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IWheelTowerSettlementViewData
{
	bool EndlessMode { get; set; }

	int TotalRound { get; set; }

	int CurrentRound { get; set; }

	int TotalScore { get; set; }

	int CurrentScore { get; set; }

	List<IBossItemData> BossInfoList { get; set; }

	int MaxBossWaveNum { get; set; }

	List<RoleDataWithBranch> RoleList { get; set; }

	List<int> FinishedSeasonTaskIds { get; set; }

	IWheelTowerSettlementViewButtonData? LeftButtonData { get; set; }

	IWheelTowerSettlementViewButtonData? CenterButtonData { get; set; }

	IWheelTowerSettlementViewButtonData? RightButtonData { get; set; }

	bool? ShowEndlessUnlockTips { get; set; }
}
