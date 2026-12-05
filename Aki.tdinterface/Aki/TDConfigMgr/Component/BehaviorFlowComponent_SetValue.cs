using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class BehaviorFlowComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public bool? _folded;

	public int InitStateId;

	public IFlowInfo FlowInfo;
}
