using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ToggleRideFlyingCarUiGameplay : ActionParams
{
	private IToggleRideFlyingCarUiGameplay Instance;

	private Aki.TDConfigMgr.Action.IToggleRideFlyingCarUiGameplayConfig _ConfigCache;

	private bool _ConfigInited;

	public virtual Aki.TDConfigMgr.Action.IToggleRideFlyingCarUiGameplayConfig Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadToggleRideFlyingCarUiGameplay_Config(Instance);
			return _ConfigCache;
		}
	}

	public static ToggleRideFlyingCarUiGameplay Create(IToggleRideFlyingCarUiGameplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ToggleRideFlyingCarUiGameplay
		{
			Instance = instance.Value
		};
	}
}
