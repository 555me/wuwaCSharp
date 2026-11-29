using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITetrisBoardT
{
	public List<ITetrisSingleGridT> Grids { get; set; }

	public IRequiredVector2T BoardSize { get; set; }

	public ITetrisBoardT()
	{
		Grids = null;
		BoardSize = null;
	}
}
