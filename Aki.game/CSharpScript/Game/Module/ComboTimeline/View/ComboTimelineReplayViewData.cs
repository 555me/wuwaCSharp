using System.Collections.Generic;

namespace CSharpScript.Game.Module.ComboTimeline.View;

public class ComboTimelineReplayViewData
{
	public string RollbackRoleNameTextId = "";

	public int StartSegmentIndex = -1;

	public int StartFrame;

	public EComboTimelineReplayPresentation Presentation;

	public bool IsFastForward;

	public int FastForwardTargetSegmentIndex = -1;

	public List<ComboTimelineReplayRoleData> Roles = new List<ComboTimelineReplayRoleData>();

	public List<ComboTimelineReplayShortcutData> Shortcuts = new List<ComboTimelineReplayShortcutData>();
}
