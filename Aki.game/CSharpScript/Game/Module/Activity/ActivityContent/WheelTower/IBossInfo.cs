namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IBossInfo
{
	int WaveConfigId { get; set; }

	int Round { get; set; }

	double HpPercentage { get; set; }

	double? LoseHpPercentage { get; set; }
}
