using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITuningStandGridBoardT
{
	public List<ETuningStandGridType> Grids { get; set; }

	public ITuningStandGridBoardT()
	{
		Grids = null;
	}
}
