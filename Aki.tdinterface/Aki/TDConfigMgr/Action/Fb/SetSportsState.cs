using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetSportsState : ActionParams
{
	private ISetSportsState Instance;

	private Aki.TDConfigMgr.Action.ISportConfig _ConfigCache;

	private bool _ConfigInited;

	public virtual Aki.TDConfigMgr.Action.ISportConfig Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadSetSportsState_Config(Instance);
			return _ConfigCache;
		}
	}

	public static SetSportsState Create(ISetSportsState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetSportsState
		{
			Instance = instance.Value
		};
	}
}
