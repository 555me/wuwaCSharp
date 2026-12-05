namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class BossInfo : IBossInfo
{
	public int WaveConfigId { get; set; }

	public int Round { get; set; }

	public double HpPercentage { get; set; }

	public double? LoseHpPercentage { get; set; }
}
