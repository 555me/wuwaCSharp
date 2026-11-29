using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class FlowComponent : IComponentBase
{
	private IFlowComponent Instance;

	private PlayFlow? _InitStateCache;

	private bool _InitStateInited;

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

	public virtual PlayFlow InitState
	{
		get
		{
			if (_InitStateInited)
			{
				return _InitStateCache;
			}
			_InitStateInited = true;
			_InitStateCache = PlayFlow.Create(Instance.InitState);
			return _InitStateCache;
		}
	}

	public static FlowComponent Create(IFlowComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FlowComponent
		{
			Instance = instance.Value
		};
	}
}
