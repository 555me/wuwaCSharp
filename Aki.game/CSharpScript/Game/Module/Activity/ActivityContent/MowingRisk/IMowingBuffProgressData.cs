namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public interface IMowingBuffProgressData
{
	int ArtifactId { get; set; }

	int CurBasicBuffCount { get; set; }

	int MaxBasicBuffCount { get; set; }

	string CountTextId { get; set; }

	string[] CountTextArgs { get; set; }

	float ProgressPercentage { get; set; }

	IMowingBuffUnitData[] SuperBuffList { get; set; }

	IMowingBuffIntroduceData IntroduceData { get; set; }
}
