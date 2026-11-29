namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public interface IMowingBuffOverviewData
{
	IMowingBuffIntroduceData IntroduceData { get; set; }

	IMowingBuffGridGroupData[] BuffGroupData { get; set; }
}
