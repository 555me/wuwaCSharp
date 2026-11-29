namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IWheelTowerBossHandBookViewData
{
	bool IsEndless { get; set; }

	int BossId { get; set; }

	int BossRound { get; set; }

	int TeamRound { get; set; }
}
