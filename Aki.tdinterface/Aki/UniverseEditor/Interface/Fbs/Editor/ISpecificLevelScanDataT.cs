using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class ISpecificLevelScanDataT
{
	public bool IsEnable { get; set; }

	public List<int> LevelIds { get; set; }

	public ISpecificLevelScanDataT()
	{
		IsEnable = false;
		LevelIds = null;
	}
}
