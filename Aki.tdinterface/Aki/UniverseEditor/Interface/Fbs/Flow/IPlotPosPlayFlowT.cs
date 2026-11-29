using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public class IPlotPosPlayFlowT
{
	public string Guid { get; set; }

	public IVectorInfoT Pos { get; set; }

	public IPlotPosPlayFlowT()
	{
		Guid = null;
		Pos = null;
	}
}
