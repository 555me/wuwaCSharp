using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimelineTrackControlComponentT
{
	public bool Disabled { get; set; }

	public List<ITimelineControlGroupT> ControlGroups { get; set; }

	public byte NullMask { get; set; }

	public ITimelineTrackControlComponentT()
	{
		Disabled = false;
		ControlGroups = null;
		NullMask = 0;
	}
}
