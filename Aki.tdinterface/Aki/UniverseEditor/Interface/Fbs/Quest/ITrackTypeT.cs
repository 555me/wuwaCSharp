using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackTypeT
{
	public ETrackType Type { get; set; }

	public TGravityDirectionUnion GravityDirection { get; set; }

	public ITrackTypeT()
	{
		Type = ETrackType.Locations;
		GravityDirection = null;
	}
}
