namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingBuffOverviewData : IMowingBuffOverviewData
{
	public IMowingBuffIntroduceData IntroduceData { get; set; }

	public IMowingBuffGridGroupData[] BuffGroupData { get; set; }
}
