namespace CSharpScript.Game.Module.BattleUi.Views;

public class MissionItemViewEndTrackProcess(long id, int reason, bool isSkipAnim) : TPendingProcess
{
	public readonly long Id = id;

	public readonly int Reason = reason;

	public override EMissionProcessType ProcessType => EMissionProcessType.MissionItemViewEndTrack;

	public override bool IsSkipAnim { get; } = isSkipAnim;
}
