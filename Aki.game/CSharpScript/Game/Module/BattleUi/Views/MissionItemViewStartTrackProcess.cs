namespace CSharpScript.Game.Module.BattleUi.Views;

public class MissionItemViewStartTrackProcess(IMissionItemViewShowData showData, ETreeTextExpressReason reason, bool isSkipAnim) : TPendingProcess
{
	public readonly IMissionItemViewShowData ShowData = showData;

	public readonly ETreeTextExpressReason Reason = reason;

	public override EMissionProcessType ProcessType => EMissionProcessType.MissionItemViewStartTrack;

	public override bool IsSkipAnim { get; } = isSkipAnim;
}
