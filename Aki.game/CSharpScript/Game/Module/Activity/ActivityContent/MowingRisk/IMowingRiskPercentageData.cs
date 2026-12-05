namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public interface IMowingRiskPercentageData
{
	int Count { get; set; }

	int SuperLevel { get; set; }

	float Partial { get; set; }

	float Overall { get; set; }
}
