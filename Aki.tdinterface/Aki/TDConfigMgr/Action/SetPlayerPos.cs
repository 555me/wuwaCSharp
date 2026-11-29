using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetPlayerPos : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetPlayerPos? FbInstance;

	protected SetPlayerPos_SetValue? PocoInterface;

	private ITelePortAfterTimeOut _TeammateTeleportConfigCache;

	private bool _TeammateTeleportConfigInited;

	public virtual ITeleportConfig TelePortConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TelePortConfig;
			}
			return PocoInterface?.TelePortConfig;
		}
		set
		{
			GetOrCreatePoco().TelePortConfig = value;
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
			if (FbInstance != null)
			{
				_TeammateTeleportConfigCache = ITelePortAfterTimeOut.Create(FbInstance.TeammateTeleportConfig);
			}
			else
			{
				_TeammateTeleportConfigCache = PocoInterface?.TeammateTeleportConfig;
			}
			return _TeammateTeleportConfigCache;
		}
		set
		{
			GetOrCreatePoco().TeammateTeleportConfig = value;
			_TeammateTeleportConfigInited = false;
		}
	}

	public virtual ITeleportTransitionType? TransitionOption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TransitionOption;
			}
			return PocoInterface?.TransitionOption;
		}
		set
		{
			GetOrCreatePoco().TransitionOption = value;
		}
	}

	public virtual bool? DisableAutoFadeInScreen
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableAutoFadeInScreen;
			}
			return PocoInterface?.DisableAutoFadeInScreen;
		}
		set
		{
			GetOrCreatePoco().DisableAutoFadeInScreen = value;
		}
	}

	public virtual bool? OnlinePreciseTransport
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OnlinePreciseTransport;
			}
			return PocoInterface?.OnlinePreciseTransport;
		}
		set
		{
			GetOrCreatePoco().OnlinePreciseTransport = value;
		}
	}

	public virtual bool? IsBanMapSound
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsBanMapSound;
			}
			return PocoInterface?.IsBanMapSound;
		}
		set
		{
			GetOrCreatePoco().IsBanMapSound = value;
		}
	}

	private SetPlayerPos_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetPlayerPos 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetPlayerPos_SetValue());
	}

	public static SetPlayerPos Create(Aki.TDConfigMgr.Action.Fb.SetPlayerPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetPlayerPos
		{
			FbInstance = instance
		};
	}

	public static SetPlayerPos CreateFromSetValue(SetPlayerPos_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetPlayerPos
		{
			PocoInterface = value
		};
	}

	public SetPlayerPos_SetValue ToSetValue()
	{
		return new SetPlayerPos_SetValue
		{
			TelePortConfig = TelePortConfig,
			TeammateTeleportConfig = TeammateTeleportConfig,
			TransitionOption = TransitionOption,
			DisableAutoFadeInScreen = DisableAutoFadeInScreen,
			OnlinePreciseTransport = OnlinePreciseTransport,
			IsBanMapSound = IsBanMapSound
		};
	}
}
