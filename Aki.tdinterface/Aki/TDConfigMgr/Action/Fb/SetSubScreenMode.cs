using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetSubScreenMode : ActionParams
{
	private ISetSubScreenMode Instance;

	private Aki.TDConfigMgr.Action.ISubScreenModeConfig _ConfigCache;

	private bool _ConfigInited;

	public virtual Aki.TDConfigMgr.Action.ISubScreenModeConfig Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadSetSubScreenMode_Config(Instance);
			return _ConfigCache;
		}
	}

	public static SetSubScreenMode Create(ISetSubScreenMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetSubScreenMode
		{
			Instance = instance.Value
		};
	}
}
