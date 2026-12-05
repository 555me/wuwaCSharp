namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class BossItemData : IBossItemData
{
	public IBossInfo BossInfo { get; set; } = new BossInfo();

	public float? StartPercent { get; set; }

	public bool? ShowBossRound { get; set; }
}
