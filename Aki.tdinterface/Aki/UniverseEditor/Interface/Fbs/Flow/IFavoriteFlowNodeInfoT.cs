using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public class IFavoriteFlowNodeInfoT
{
	public string HighLightPath { get; set; }

	public IFlowStateIndexT FlowStateIndex { get; set; }

	public string Desc { get; set; }

	public IFavoriteFlowNodeInfoT()
	{
		HighLightPath = null;
		FlowStateIndex = null;
		Desc = null;
	}
}
