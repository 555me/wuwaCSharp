using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class TeleportComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.TeleportComponent? FbInstance;

	protected new TeleportComponent_SetValue? PocoInterface;

	private PosA _TeleportPosCache;

	private bool _TeleportPosInited;

	private IGravityFlipTeleportConfig _GravityConfigCache;

	private bool _GravityConfigInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual int TeleporterId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TeleporterId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TeleporterId;
		}
		set
		{
			GetOrCreatePoco().TeleporterId = value;
		}
	}

	public virtual PosA TeleportPos
	{
		get
		{
			if (_TeleportPosInited)
			{
				return _TeleportPosCache;
			}
			_TeleportPosInited = true;
			if (FbInstance != null)
			{
				_TeleportPosCache = PosA.Create(FbInstance.TeleportPos);
			}
			else
			{
				_TeleportPosCache = PocoInterface?.TeleportPos;
			}
			return _TeleportPosCache;
		}
		set
		{
			GetOrCreatePoco().TeleportPos = value;
			_TeleportPosInited = false;
		}
	}

	public virtual IGravityFlipTeleportConfig? GravityConfig
	{
		get
		{
			if (_GravityConfigInited)
			{
				return _GravityConfigCache;
			}
			_GravityConfigInited = true;
			if (FbInstance != null)
			{
				_GravityConfigCache = IGravityFlipTeleportConfig.Create(FbInstance.GravityConfig);
			}
			else
			{
				_GravityConfigCache = PocoInterface?.GravityConfig;
			}
			return _GravityConfigCache;
		}
		set
		{
			GetOrCreatePoco().GravityConfig = value;
			_GravityConfigInited = false;
		}
	}

	private TeleportComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TeleportComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TeleportComponent_SetValue());
	}

	public static TeleportComponent Create(Aki.TDConfigMgr.Component.Fb.TeleportComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TeleportComponent
		{
			FbInstance = instance
		};
	}

	public static TeleportComponent CreateFromSetValue(TeleportComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TeleportComponent
		{
			PocoInterface = value
		};
	}

	public new TeleportComponent_SetValue ToSetValue()
	{
		return new TeleportComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			TeleporterId = TeleporterId,
			TeleportPos = TeleportPos,
			GravityConfig = GravityConfig
		};
	}
}
