namespace CSharpScript.Game.Module.BattleUi.Views;

public class ShowQuestUpdateTipsProcess(QuestUpdateTipsShowData info) : TPendingProcess
{
	public readonly QuestUpdateTipsShowData Info = info;

	public override EMissionProcessType ProcessType => EMissionProcessType.ShowQuestUpdateTips;

	public override bool IsSkipAnim { get; } = info.IsSkipAnim;
}
