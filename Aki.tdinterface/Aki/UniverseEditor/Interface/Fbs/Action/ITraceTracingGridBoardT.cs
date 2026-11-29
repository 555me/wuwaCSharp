using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITraceTracingGridBoardT
{
	public List<ETraceTracingGridType> Grids { get; set; }

	public IVector2T BoardSize { get; set; }

	public ITraceTracingGridBoardT()
	{
		Grids = null;
		BoardSize = null;
	}
}
