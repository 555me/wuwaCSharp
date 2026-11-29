using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineTrackT
{
	public List<IShowTimelineFrameT> Frames { get; set; }

	public IShowTimelineTrackT()
	{
		Frames = null;
	}
}
