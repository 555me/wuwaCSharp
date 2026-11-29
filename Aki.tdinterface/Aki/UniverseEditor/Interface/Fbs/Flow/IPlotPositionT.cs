using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public class IPlotPositionT
{
	public List<IPlotPosPlayFlowT> PlayFlow { get; set; }

	public List<IPlotPosFlowStateT> FlowState { get; set; }

	public IPlotPositionT()
	{
		PlayFlow = null;
		FlowState = null;
	}
}
