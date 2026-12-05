using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetTeleControl : ActionParams
{
	private ISetTeleControl Instance;

	private Aki.TDConfigMgr.Action.ISetTeleControlConfig _ConfigCache;

	private bool _ConfigInited;

	public virtual Aki.TDConfigMgr.Action.ISetTeleControlConfig Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadSetTeleControl_Config(Instance);
			return _ConfigCache;
		}
	}

	public static SetTeleControl Create(ISetTeleControl? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetTeleControl
		{
			Instance = instance.Value
		};
	}
}
