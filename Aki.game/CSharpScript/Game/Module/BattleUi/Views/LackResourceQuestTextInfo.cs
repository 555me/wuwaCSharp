namespace CSharpScript.Game.Module.BattleUi.Views;

public class LackResourceQuestTextInfo : MissionViewStepTextInfoBase
{
	public override EMissionItemViewDataSource ShowSource => EMissionItemViewDataSource.LackResourceQuest;

	public override string TidTitle => InnerTidTitle;

	public string QuestScheduleType => "FishingEntrust";

	public LackResourceQuestTextInfo(string tidTitle)
		: base(tidTitle)
	{
	}
}
