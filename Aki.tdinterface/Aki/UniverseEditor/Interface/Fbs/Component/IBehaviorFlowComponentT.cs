using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBehaviorFlowComponentT
{
	public bool Disabled { get; set; }

	public bool _Folded { get; set; }

	public int InitStateId { get; set; }

	public IFlowInfoT FlowInfo { get; set; }

	public byte NullMask { get; set; }

	public IBehaviorFlowComponentT()
	{
		Disabled = false;
		_Folded = false;
		InitStateId = 0;
		FlowInfo = null;
		NullMask = 0;
	}
}
