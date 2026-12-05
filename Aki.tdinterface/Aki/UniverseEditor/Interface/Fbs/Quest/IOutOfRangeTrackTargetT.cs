using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IOutOfRangeTrackTargetT
{
	public IVectorInfoT TrackPos { get; set; }

	public IVectorInfoT Center { get; set; }

	public int Radius { get; set; }

	public bool OverrideChildNodeTrackTarget { get; set; }

	public byte NullMask { get; set; }

	public IOutOfRangeTrackTargetT()
	{
		TrackPos = null;
		Center = null;
		Radius = 0;
		OverrideChildNodeTrackTarget = false;
		NullMask = 0;
	}
}
