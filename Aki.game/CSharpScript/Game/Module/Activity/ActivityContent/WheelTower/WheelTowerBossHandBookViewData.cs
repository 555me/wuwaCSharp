namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerBossHandBookViewData : IWheelTowerBossHandBookViewData
{
	public bool IsEndless { get; set; }

	public int BossId { get; set; }

	public int BossRound { get; set; }

	public int TeamRound { get; set; }
}
