using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackEntityGroupT
{
	public ETrackType Type { get; set; }

	public TGravityDirectionUnion GravityDirection { get; set; }

	public List<int> Entities { get; set; }

	public TTrackRuleTypeUnion TrackRuleType { get; set; }

	public ITrackEntityGroupT()
	{
		Type = ETrackType.Locations;
		GravityDirection = null;
		Entities = null;
		TrackRuleType = null;
	}
}
