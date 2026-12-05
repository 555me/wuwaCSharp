using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class OpenQteAction : ActionParams
{
	private IOpenQteAction Instance;

	private Aki.TDConfigMgr.Action.IOpenQteConfig _ConfigCache;

	private bool _ConfigInited;

	public virtual Aki.TDConfigMgr.Action.IOpenQteConfig Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadOpenQteAction_Config(Instance);
			return _ConfigCache;
		}
	}

	public static OpenQteAction Create(IOpenQteAction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new OpenQteAction
		{
			Instance = instance.Value
		};
	}
}
