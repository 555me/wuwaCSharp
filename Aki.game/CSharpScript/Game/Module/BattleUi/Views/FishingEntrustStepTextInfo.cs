namespace CSharpScript.Game.Module.BattleUi.Views;

public class FishingEntrustStepTextInfo(string tidTitle, int progressTargetId) : MissionViewStepTextInfoBase(tidTitle)
{
	public override EMissionItemViewDataSource ShowSource => EMissionItemViewDataSource.FishingEntrust;

	public int ProgressTargetId { get; } = progressTargetId;

	public override string TidTitle => InnerTidTitle;

	public string QuestScheduleType => "FishingEntrust";
}
