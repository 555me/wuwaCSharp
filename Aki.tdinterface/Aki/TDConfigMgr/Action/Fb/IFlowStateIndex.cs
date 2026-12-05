using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowStateIndex : IFlowIndex
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowStateIndex Instance;

	public override string FlowListName => Instance.FlowListName;

	public override int FlowId => Instance.FlowId;

	public virtual int StateId => Instance.StateId;

	public static IFlowStateIndex Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowStateIndex? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowStateIndex
		{
			Instance = instance.Value
		};
	}
}
