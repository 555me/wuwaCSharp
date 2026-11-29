using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IExportAllRefOccupationsT
{
	public List<IQuestAllRefOccupationsT> Quest { get; set; }

	public List<ILevelPlayAllRefOccupationsT> LevelPlay { get; set; }

	public IExportAllRefOccupationsT()
	{
		Quest = null;
		LevelPlay = null;
	}
}
