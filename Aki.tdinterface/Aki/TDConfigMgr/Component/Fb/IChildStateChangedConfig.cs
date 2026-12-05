using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IChildStateChangedConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IChildStateChangedConfig Instance;

	private IDelayChangeState? _DelayChangeStateCache;

	private bool _DelayChangeStateInited;

	public virtual string State => Instance.State;

	public virtual IDelayChangeState? DelayChangeState
	{
		get
		{
			if (_DelayChangeStateInited)
			{
				return _DelayChangeStateCache;
			}
			_DelayChangeStateInited = true;
			_DelayChangeStateCache = IDelayChangeState.Create(Instance.DelayChangeState);
			return _DelayChangeStateCache;
		}
	}

	public static IChildStateChangedConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IChildStateChangedConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChildStateChangedConfig
		{
			Instance = instance.Value
		};
	}
}
