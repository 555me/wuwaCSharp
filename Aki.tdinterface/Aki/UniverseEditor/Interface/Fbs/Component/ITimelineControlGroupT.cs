using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimelineControlGroupT
{
	public IConditionGroupT Condition { get; set; }

	public string TidContent { get; set; }

	public float SegmentTime { get; set; }

	public List<TTimelineTrackControlConfigUnion> ControlConfigs { get; set; }

	public List<IControlPointEventConfigT> ControlPointEvents { get; set; }

	public string Description { get; set; }

	public byte NullMask { get; set; }

	public ITimelineControlGroupT()
	{
		Condition = null;
		TidContent = null;
		SegmentTime = 0f;
		ControlConfigs = null;
		ControlPointEvents = null;
		Description = null;
		NullMask = 0;
	}
}
