using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBubbleIndex : IFlowIndex
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBubbleIndex Instance;

	public override string FlowListName => Instance.FlowListName;

	public override int FlowId => Instance.FlowId;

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

	public static IBubbleIndex Create(Aki.UniverseEditor.Interface.Fbs.Action.IBubbleIndex? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBubbleIndex
		{
			Instance = instance.Value
		};
	}
}
