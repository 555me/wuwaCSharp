using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowSelectedNode
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowSelectedNode Instance;

	public virtual int FlowId => Instance.FlowId;

	public virtual int? StateId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StateId;
		}
	}

	public static IFlowSelectedNode Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowSelectedNode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowSelectedNode
		{
			Instance = instance.Value
		};
	}
}
