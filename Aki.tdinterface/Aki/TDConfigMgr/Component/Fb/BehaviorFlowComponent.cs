using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class BehaviorFlowComponent : IComponentBase
{
	private IBehaviorFlowComponent Instance;

	private IFlowInfo? _FlowInfoCache;

	private bool _FlowInfoInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual bool? _Folded
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance._Folded;
		}
	}

	public virtual int InitStateId => Instance.InitStateId;

	public virtual IFlowInfo FlowInfo
	{
		get
		{
			if (_FlowInfoInited)
			{
				return _FlowInfoCache;
			}
			_FlowInfoInited = true;
			_FlowInfoCache = IFlowInfo.Create(Instance.FlowInfo);
			return _FlowInfoCache;
		}
	}

	public static BehaviorFlowComponent Create(IBehaviorFlowComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new BehaviorFlowComponent
		{
			Instance = instance.Value
		};
	}
}
