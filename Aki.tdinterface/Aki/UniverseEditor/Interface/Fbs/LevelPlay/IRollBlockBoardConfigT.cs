using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockBoardConfigT
{
	public List<TRollBlockGridUnion> Grids { get; set; }

	public IVector2T BoardSize { get; set; }

	public IRollBlockBoardConfigT()
	{
		Grids = null;
		BoardSize = null;
	}
}
