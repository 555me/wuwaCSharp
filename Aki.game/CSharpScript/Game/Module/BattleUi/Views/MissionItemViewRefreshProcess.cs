namespace CSharpScript.Game.Module.BattleUi.Views;

public class MissionItemViewRefreshProcess(IMissionItemViewShowData showData, bool isSkipAnim) : TPendingProcess
{
	public readonly IMissionItemViewShowData ShowData = showData;

	public override EMissionProcessType ProcessType => EMissionProcessType.MissionItemViewRefresh;

	public override bool IsSkipAnim { get; } = isSkipAnim;
}
