using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IManualOccupationsT
{
	public EOccupationActionType OccupationType { get; set; }

	public List<string> Occupations { get; set; }

	public IManualOccupationsT()
	{
		OccupationType = EOccupationActionType.Request;
		Occupations = null;
	}
}
