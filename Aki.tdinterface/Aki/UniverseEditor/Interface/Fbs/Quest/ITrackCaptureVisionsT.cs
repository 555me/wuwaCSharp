using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackCaptureVisionsT
{
	public ETrackType Type { get; set; }

	public TGravityDirectionUnion GravityDirection { get; set; }

	public List<int> VisionDropEntities { get; set; }

	public ITrackCaptureVisionsT()
	{
		Type = ETrackType.Locations;
		GravityDirection = null;
		VisionDropEntities = null;
	}
}
