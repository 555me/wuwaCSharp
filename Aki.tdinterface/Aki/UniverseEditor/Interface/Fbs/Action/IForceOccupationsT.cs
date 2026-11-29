using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IForceOccupationsT
{
	public EOccupationActionType OccupationType { get; set; }

	public List<string> Occupations { get; set; }

	public IForceOccupationsT()
	{
		OccupationType = EOccupationActionType.Request;
		Occupations = null;
	}
}
