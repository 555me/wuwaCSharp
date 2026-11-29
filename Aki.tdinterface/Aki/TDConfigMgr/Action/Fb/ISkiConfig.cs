using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISkiConfig : ISportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISkiConfig Instance;

	private Aki.TDConfigMgr.Action.ISkiConfigType _ConfigCache;

	private bool _ConfigInited;

	public override ESportStateType Type => (ESportStateType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.ISkiConfigType Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadISkiConfig_Config(Instance);
			return _ConfigCache;
		}
	}

	public static ISkiConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISkiConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISkiConfig
		{
			Instance = instance.Value
		};
	}
}
