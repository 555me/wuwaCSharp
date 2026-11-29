using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ClientSetPlayerPos : ActionParams
{
	private IClientSetPlayerPos Instance;

	private Aki.TDConfigMgr.Action.IClientTeleportConfig _TelePortConfigCache;

	private bool _TelePortConfigInited;

	public virtual Aki.TDConfigMgr.Action.IClientTeleportConfig TelePortConfig
	{
		get
		{
			if (_TelePortConfigInited)
			{
				return _TelePortConfigCache;
			}
			_TelePortConfigInited = true;
			_TelePortConfigCache = ActionReadHelper.ReadClientSetPlayerPos_TelePortConfig(Instance);
			return _TelePortConfigCache;
		}
	}

	public static ClientSetPlayerPos Create(IClientSetPlayerPos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClientSetPlayerPos
		{
			Instance = instance.Value
		};
	}
}
