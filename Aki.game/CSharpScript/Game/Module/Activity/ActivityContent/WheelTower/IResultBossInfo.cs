namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IResultBossInfo
{
	IBossItemData BossInfo { get; set; }

	bool IsDead { get; set; }
}
