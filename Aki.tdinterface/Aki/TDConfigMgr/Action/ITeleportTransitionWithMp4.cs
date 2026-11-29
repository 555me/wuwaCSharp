using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionWithMp4 : ITeleportTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithMp4? FbInstance;

	protected new ITeleportTransitionWithMp4_SetValue? PocoInterface;

	private IMp4BackgroundColor _BackgroundColorCache;

	private bool _BackgroundColorInited;

	public override ETeleportTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string Mp4Path
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mp4Path;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Mp4Path;
		}
		set
		{
			GetOrCreatePoco().Mp4Path = value;
		}
	}

	public virtual bool? IsFadeInScreenAfterTeleport
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFadeInScreenAfterTeleport;
			}
			return PocoInterface?.IsFadeInScreenAfterTeleport;
		}
		set
		{
			GetOrCreatePoco().IsFadeInScreenAfterTeleport = value;
		}
	}

	public virtual bool? ReplayWhenReLogin
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ReplayWhenReLogin;
			}
			return PocoInterface?.ReplayWhenReLogin;
		}
		set
		{
			GetOrCreatePoco().ReplayWhenReLogin = value;
		}
	}

	public virtual IMp4BackgroundColor? BackgroundColor
	{
		get
		{
			if (_BackgroundColorInited)
			{
				return _BackgroundColorCache;
			}
			_BackgroundColorInited = true;
			if (FbInstance != null)
			{
				_BackgroundColorCache = IMp4BackgroundColor.Create(FbInstance.BackgroundColor);
			}
			else
			{
				_BackgroundColorCache = PocoInterface?.BackgroundColor;
			}
			return _BackgroundColorCache;
		}
		set
		{
			GetOrCreatePoco().BackgroundColor = value;
			_BackgroundColorInited = false;
		}
	}

	public virtual EAfterTeleportScreenColor? AfterTeleportScreenColor
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AfterTeleportScreenColor;
			}
			return PocoInterface?.AfterTeleportScreenColor;
		}
		set
		{
			GetOrCreatePoco().AfterTeleportScreenColor = value;
		}
	}

	private ITeleportTransitionWithMp4_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportTransitionWithMp4 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportTransitionWithMp4_SetValue());
	}

	public static ITeleportTransitionWithMp4 Create(Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithMp4? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportTransitionWithMp4
		{
			FbInstance = instance
		};
	}

	public static ITeleportTransitionWithMp4 CreateFromSetValue(ITeleportTransitionWithMp4_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportTransitionWithMp4
		{
			PocoInterface = value
		};
	}

	public new ITeleportTransitionWithMp4_SetValue ToSetValue()
	{
		return new ITeleportTransitionWithMp4_SetValue
		{
			Type = Type,
			Mp4Path = Mp4Path,
			IsFadeInScreenAfterTeleport = IsFadeInScreenAfterTeleport,
			ReplayWhenReLogin = ReplayWhenReLogin,
			BackgroundColor = BackgroundColor,
			AfterTeleportScreenColor = AfterTeleportScreenColor
		};
	}
}
