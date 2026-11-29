using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineFrameT
{
	public int Frame { get; set; }

	public int FrameInterval { get; set; }

	public List<TShowTimelineUnion> Entries { get; set; }

	public byte NullMask { get; set; }

	public IShowTimelineFrameT()
	{
		Frame = 0;
		FrameInterval = 0;
		Entries = null;
		NullMask = 0;
	}
}
