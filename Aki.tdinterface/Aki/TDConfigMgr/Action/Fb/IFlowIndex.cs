using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowIndex
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowIndex Instance;

	public virtual string FlowListName => Instance.FlowListName;

	public virtual int FlowId => Instance.FlowId;

	public static IFlowIndex Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowIndex? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowIndex
		{
			Instance = instance.Value
		};
	}
}
