using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetPlayerPos : ActionParams
{
	private ISetPlayerPos Instance;

	private Aki.TDConfigMgr.Action.ITeleportConfig _TelePortConfigCache;

	private bool _TelePortConfigInited;

	private ITelePortAfterTimeOut? _TeammateTeleportConfigCache;

	private bool _TeammateTeleportConfigInited;

	private Aki.TDConfigMgr.Action.ITeleportTransitionType _TransitionOptionCache;

	private bool _TransitionOptionInited;

	public virtual Aki.TDConfigMgr.Action.ITeleportConfig TelePortConfig
	{
		get
		{
			if (_TelePortConfigInited)
			{
				return _TelePortConfigCache;
			}
			_TelePortConfigInited = true;
			_TelePortConfigCache = ActionReadHelper.ReadSetPlayerPos_TelePortConfig(Instance);
			return _TelePortConfigCache;
		}
	}

	public virtual ITelePortAfterTimeOut? TeammateTeleportConfig
	{
		get
		{
			if (_TeammateTeleportConfigInited)
			{
				return _TeammateTeleportConfigCache;
			}
			_TeammateTeleportConfigInited = true;
			_TeammateTeleportConfigCache = ITelePortAfterTimeOut.Create(Instance.TeammateTeleportConfig);
			return _TeammateTeleportConfigCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ITeleportTransitionType TransitionOption
	{
		get
		{
			if (_TransitionOptionInited)
			{
				return _TransitionOptionCache;
			}
			_TransitionOptionInited = true;
			_TransitionOptionCache = ActionReadHelper.ReadSetPlayerPos_TransitionOption(Instance);
			return _TransitionOptionCache;
		}
	}

	public virtual bool? DisableAutoFadeInScreen
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DisableAutoFadeInScreen;
		}
	}

	public virtual bool? OnlinePreciseTransport
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.OnlinePreciseTransport;
		}
	}

	public virtual bool? IsBanMapSound
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsBanMapSound;
		}
	}

	public static SetPlayerPos Create(ISetPlayerPos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetPlayerPos
		{
			Instance = instance.Value
		};
	}
}
