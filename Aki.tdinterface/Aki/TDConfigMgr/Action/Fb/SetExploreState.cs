using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetExploreState : ActionParams
{
	private ISetExploreState Instance;

	private ITeleControlConfig? _ConfigCache;

	private bool _ConfigInited;

	public virtual ITeleControlConfig Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ITeleControlConfig.Create(Instance.Config);
			return _ConfigCache;
		}
	}

	public static SetExploreState Create(ISetExploreState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetExploreState
		{
			Instance = instance.Value
		};
	}
}
