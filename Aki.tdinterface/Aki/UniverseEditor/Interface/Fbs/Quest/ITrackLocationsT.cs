using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackLocationsT
{
	public ETrackType Type { get; set; }

	public TGravityDirectionUnion GravityDirection { get; set; }

	public List<IVectorInfoT> Locations { get; set; }

	public IOutOfRangeTrackTargetT OutOfRangeTrackTarget { get; set; }

	public IOutOfRangeTrackEntityT OutOfRangeTrackTargetEntity { get; set; }

	public ITrackLocationsT()
	{
		Type = ETrackType.Locations;
		GravityDirection = null;
		Locations = null;
		OutOfRangeTrackTarget = null;
		OutOfRangeTrackTargetEntity = null;
	}
}
