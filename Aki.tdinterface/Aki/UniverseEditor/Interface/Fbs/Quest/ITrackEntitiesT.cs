using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackEntitiesT
{
	public ETrackType Type { get; set; }

	public TGravityDirectionUnion GravityDirection { get; set; }

	public List<int> EntityIds { get; set; }

	public IOutOfRangeTrackTargetT OutOfRangeTrackTargetLocation { get; set; }

	public IOutOfRangeTrackEntityT OutOfRangeTrackTarget { get; set; }

	public ITrackEntitiesT()
	{
		Type = ETrackType.Locations;
		GravityDirection = null;
		EntityIds = null;
		OutOfRangeTrackTargetLocation = null;
		OutOfRangeTrackTarget = null;
	}
}
