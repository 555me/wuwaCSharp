namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineRoleSegment
{
	public int SegmentIndex;

	public int DisplayRoleId;

	public int StartOperationIndex;

	public int FastForwardEndOperationId = -1;

	public ComboTimelineCheckpointInfo Checkpoint;
}
