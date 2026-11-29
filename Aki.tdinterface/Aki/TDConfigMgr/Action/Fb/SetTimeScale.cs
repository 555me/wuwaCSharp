using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetTimeScale : ActionParams
{
	private ISetTimeScale Instance;

	private ISetGlobalTimeScale? _ConfigCache;

	private bool _ConfigInited;

	public virtual ISetGlobalTimeScale Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ISetGlobalTimeScale.Create(Instance.Config);
			return _ConfigCache;
		}
	}

	public static SetTimeScale Create(ISetTimeScale? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetTimeScale
		{
			Instance = instance.Value
		};
	}
}
