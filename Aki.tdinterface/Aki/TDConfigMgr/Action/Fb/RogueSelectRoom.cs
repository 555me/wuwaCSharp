using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RogueSelectRoom : ActionParams
{
	private IRogueSelectRoom Instance;

	private IRogueRoleSelectRoom? _ConfigCache;

	private bool _ConfigInited;

	public virtual IRogueRoleSelectRoom Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = IRogueRoleSelectRoom.Create(Instance.Config);
			return _ConfigCache;
		}
	}

	public static RogueSelectRoom Create(IRogueSelectRoom? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RogueSelectRoom
		{
			Instance = instance.Value
		};
	}
}
