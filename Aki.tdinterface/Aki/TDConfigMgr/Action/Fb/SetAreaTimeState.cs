using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetAreaTimeState : ActionParams
{
	private ISetAreaTimeState Instance;

	private Aki.TDConfigMgr.Action.ISetAreaTimeBase _SetAreaTimeConfigCache;

	private bool _SetAreaTimeConfigInited;

	public virtual Aki.TDConfigMgr.Action.ISetAreaTimeBase SetAreaTimeConfig
	{
		get
		{
			if (_SetAreaTimeConfigInited)
			{
				return _SetAreaTimeConfigCache;
			}
			_SetAreaTimeConfigInited = true;
			_SetAreaTimeConfigCache = ActionReadHelper.ReadSetAreaTimeState_SetAreaTimeConfig(Instance);
			return _SetAreaTimeConfigCache;
		}
	}

	public static SetAreaTimeState Create(ISetAreaTimeState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetAreaTimeState
		{
			Instance = instance.Value
		};
	}
}
