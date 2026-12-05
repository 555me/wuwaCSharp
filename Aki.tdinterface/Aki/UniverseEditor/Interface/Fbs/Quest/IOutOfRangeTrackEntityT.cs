using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IOutOfRangeTrackEntityT
{
	public int TrackEntityId { get; set; }

	public IVectorInfoT Center { get; set; }

	public int Radius { get; set; }

	public bool OverrideChildNodeTrackTarget { get; set; }

	public byte NullMask { get; set; }

	public IOutOfRangeTrackEntityT()
	{
		TrackEntityId = 0;
		Center = null;
		Radius = 0;
		OverrideChildNodeTrackTarget = false;
		NullMask = 0;
	}
}
