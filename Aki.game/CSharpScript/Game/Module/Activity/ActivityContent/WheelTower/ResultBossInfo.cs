namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class ResultBossInfo : IResultBossInfo
{
	public IBossItemData BossInfo { get; set; } = new BossItemData();

	public bool IsDead { get; set; }
}
