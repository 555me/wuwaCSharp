namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingBuffProgressData : IMowingBuffProgressData
{
	public int ArtifactId { get; set; }

	public int CurBasicBuffCount { get; set; }

	public int MaxBasicBuffCount { get; set; }

	public string CountTextId { get; set; }

	public string[] CountTextArgs { get; set; }

	public float ProgressPercentage { get; set; }

	public IMowingBuffUnitData[] SuperBuffList { get; set; }

	public IMowingBuffIntroduceData IntroduceData { get; set; }
}
