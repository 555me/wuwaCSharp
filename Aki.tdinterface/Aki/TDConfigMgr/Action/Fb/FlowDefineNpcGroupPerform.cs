using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FlowDefineNpcGroupPerform : ActionParams
{
	private IFlowDefineNpcGroupPerform Instance;

	private Aki.TDConfigMgr.Action.IFlowDefineNpcGroupPerformType _PerformTypeCache;

	private bool _PerformTypeInited;

	public virtual Aki.TDConfigMgr.Action.IFlowDefineNpcGroupPerformType PerformType
	{
		get
		{
			if (_PerformTypeInited)
			{
				return _PerformTypeCache;
			}
			_PerformTypeInited = true;
			_PerformTypeCache = ActionReadHelper.ReadFlowDefineNpcGroupPerform_PerformType(Instance);
			return _PerformTypeCache;
		}
	}

	public static FlowDefineNpcGroupPerform Create(IFlowDefineNpcGroupPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FlowDefineNpcGroupPerform
		{
			Instance = instance.Value
		};
	}
}
