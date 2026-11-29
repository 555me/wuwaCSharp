using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public class IPlotPosFlowStateT
{
	public IFlowStateIndexT Flow { get; set; }

	public IVectorInfoT Pos { get; set; }

	public IPlotPosFlowStateT()
	{
		Flow = null;
		Pos = null;
	}
}
