using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class INodeRefOccupationsT
{
	public int NodeId { get; set; }

	public List<INodeRefOccupationDataT> Occupations { get; set; }

	public INodeRefOccupationsT()
	{
		NodeId = 0;
		Occupations = null;
	}
}
