using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerSettlementViewData : IWheelTowerSettlementViewData
{
	public bool EndlessMode { get; set; }

	public int TotalRound { get; set; }

	public int CurrentRound { get; set; }

	public int TotalScore { get; set; }

	public int CurrentScore { get; set; }

	public List<IBossItemData> BossInfoList { get; set; } = new List<IBossItemData>();

	public int MaxBossWaveNum { get; set; }

	public List<RoleDataWithBranch> RoleList { get; set; } = new List<RoleDataWithBranch>();

	public List<int> FinishedSeasonTaskIds { get; set; } = new List<int>();

	public IWheelTowerSettlementViewButtonData? LeftButtonData { get; set; }

	public IWheelTowerSettlementViewButtonData? CenterButtonData { get; set; }

	public IWheelTowerSettlementViewButtonData? RightButtonData { get; set; }

	public bool? ShowEndlessUnlockTips { get; set; }
}
