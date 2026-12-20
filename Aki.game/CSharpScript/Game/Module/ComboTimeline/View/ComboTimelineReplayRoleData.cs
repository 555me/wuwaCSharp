using System.Collections.Generic;

namespace CSharpScript.Game.Module.ComboTimeline.View;

public class ComboTimelineReplayRoleData
{
	public int SegmentIndex;

	public int StartOperationIndex;

	public string RollbackActionName = "";

	public string RoundTextId = "";

	public ComboTimelineReplayRoleDisplayData DisplayData;

	public List<ComboTimelineReplayNodeData> Nodes = new List<ComboTimelineReplayNodeData>();
}
