using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelBuildingGridConfigT
{
	public int LevelId { get; set; }

	public int CellSize { get; set; }

	public List<ILevelBuildingGridT> Grids { get; set; }

	public int _MaxGridId { get; set; }

	public ILevelBuildingGridConfigT()
	{
		LevelId = 0;
		CellSize = 0;
		Grids = null;
		_MaxGridId = 0;
	}
}
