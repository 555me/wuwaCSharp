using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class ISilentAreaOccupationDataT
{
	public EOccupationType Type { get; set; }

	public List<int> LevelPlayIds { get; set; }

	public List<int> AssociatedEntities { get; set; }

	public ISilentAreaOccupationDataT()
	{
		Type = EOccupationType.Npc;
		LevelPlayIds = null;
		AssociatedEntities = null;
	}
}
