namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelinePlaybackProgress
{
	public int StartFrame;

	public int CurrentFrame;

	public int NextOperationIndex;

	public double PlaybackStartNowMs;

	public double PauseStartedNowMs;

	public ComboTimelineReplayOperation? BlockedOperation;

	public double BlockedSinceNowMs;

	public int BlockedFailureCount;

	public bool BlockedTimeoutReported;

	public bool TimelineExhausted;

	public EReplayPhase Phase;
}
