using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITetrisIndexedBoardT
{
	public List<ITetrisSingleIndexGridT> IndexedGrids { get; set; }

	public IRequiredVector2T BoardSize { get; set; }

	public ITetrisIndexedBoardT()
	{
		IndexedGrids = null;
		BoardSize = null;
	}
}
