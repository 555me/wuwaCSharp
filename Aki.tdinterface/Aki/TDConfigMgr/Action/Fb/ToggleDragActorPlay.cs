using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ToggleDragActorPlay : ActionParams
{
	private IToggleDragActorPlay Instance;

	private Aki.TDConfigMgr.Action.IToggleDragActorPlayType _ConfigCache;

	private bool _ConfigInited;

	public virtual Aki.TDConfigMgr.Action.IToggleDragActorPlayType Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadToggleDragActorPlay_Config(Instance);
			return _ConfigCache;
		}
	}

	public static ToggleDragActorPlay Create(IToggleDragActorPlay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ToggleDragActorPlay
		{
			Instance = instance.Value
		};
	}
}
