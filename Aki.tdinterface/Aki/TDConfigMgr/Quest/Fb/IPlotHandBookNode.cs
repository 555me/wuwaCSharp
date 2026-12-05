using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IPlotHandBookNode
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IPlotHandBookNode Instance;

	private IFlowStateIndex? _FlowCache;

	private bool _FlowInited;

	public virtual string TidTip => Instance.TidTip;

	public virtual IFlowStateIndex Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			_FlowCache = IFlowStateIndex.Create(Instance.Flow);
			return _FlowCache;
		}
	}

	public virtual bool IsHideUi => Instance.IsHideUi;

	public static IPlotHandBookNode Create(Aki.UniverseEditor.Interface.Fbs.Quest.IPlotHandBookNode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlotHandBookNode
		{
			Instance = instance.Value
		};
	}
}
