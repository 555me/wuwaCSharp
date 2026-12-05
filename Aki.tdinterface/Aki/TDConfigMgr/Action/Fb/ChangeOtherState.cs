using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeOtherState : ActionParams
{
	private IChangeOtherState Instance;

	private PlayFlow? _StateCache;

	private bool _StateInited;

	public virtual int EntityId => Instance.EntityId;

	public virtual PlayFlow State
	{
		get
		{
			if (_StateInited)
			{
				return _StateCache;
			}
			_StateInited = true;
			_StateCache = PlayFlow.Create(Instance.State);
			return _StateCache;
		}
	}

	public static ChangeOtherState Create(IChangeOtherState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeOtherState
		{
			Instance = instance.Value
		};
	}
}
