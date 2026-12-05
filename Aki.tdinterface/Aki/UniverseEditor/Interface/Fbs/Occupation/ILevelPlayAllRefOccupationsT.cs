using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class ILevelPlayAllRefOccupationsT
{
	public int LevelPlayId { get; set; }

	public List<INodeRefOccupationDataT> LevelPlayOpenOccupations { get; set; }

	public List<INodeRefOccupationsT> NodeOccupations { get; set; }

	public ILevelPlayAllRefOccupationsT()
	{
		LevelPlayId = 0;
		LevelPlayOpenOccupations = null;
		NodeOccupations = null;
	}
}
