namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IBossItemData
{
	IBossInfo BossInfo { get; set; }

	float? StartPercent { get; set; }

	bool? ShowBossRound { get; set; }
}
