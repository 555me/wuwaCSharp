using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ClientSetSeasonState : ActionParams
{
	private IClientSetSeasonState Instance;

	private Aki.TDConfigMgr.Action.IClientSetSeasonStateConfig _ConfigCache;

	private bool _ConfigInited;

	public virtual int VolumeId => Instance.VolumeId;

	public virtual Aki.TDConfigMgr.Action.IClientSetSeasonStateConfig Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ActionReadHelper.ReadClientSetSeasonState_Config(Instance);
			return _ConfigCache;
		}
	}

	public static ClientSetSeasonState Create(IClientSetSeasonState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClientSetSeasonState
		{
			Instance = instance.Value
		};
	}
}
