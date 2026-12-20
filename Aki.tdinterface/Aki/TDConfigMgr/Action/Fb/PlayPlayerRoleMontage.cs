using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlayPlayerRoleMontage : ActionParams
{
	private IPlayPlayerRoleMontage Instance;

	private Aki.TDConfigMgr.Action.IPlayerRoleMontageControl _ConfigCache;

	private bool _ConfigInited;

	public virtual Aki.TDConfigMgr.Action.IPlayerRoleMontageControl Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadPlayPlayerRoleMontage_Config(Instance);
			return _ConfigCache;
		}
	}

	public static PlayPlayerRoleMontage Create(IPlayPlayerRoleMontage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlayPlayerRoleMontage
		{
			Instance = instance.Value
		};
	}
}
