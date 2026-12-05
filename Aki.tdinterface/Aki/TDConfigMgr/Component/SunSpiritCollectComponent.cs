using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SunSpiritCollectComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SunSpiritCollectComponent? FbInstance;

	protected new SunSpiritCollectComponent_SetValue? PocoInterface;

	private ISunSpiritPlayerBattleConfig _PlayerBattleConfigCache;

	private bool _PlayerBattleConfigInited;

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

	public virtual int AreaId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AreaId;
		}
		set
		{
			GetOrCreatePoco().AreaId = value;
		}
	}

	public virtual float? SunSpiritScale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SunSpiritScale;
			}
			return PocoInterface?.SunSpiritScale;
		}
		set
		{
			GetOrCreatePoco().SunSpiritScale = value;
		}
	}

	public virtual ISunSpiritPlayerBattleConfig? PlayerBattleConfig
	{
		get
		{
			if (_PlayerBattleConfigInited)
			{
				return _PlayerBattleConfigCache;
			}
			_PlayerBattleConfigInited = true;
			if (FbInstance != null)
			{
				_PlayerBattleConfigCache = ISunSpiritPlayerBattleConfig.Create(FbInstance.PlayerBattleConfig);
			}
			else
			{
				_PlayerBattleConfigCache = PocoInterface?.PlayerBattleConfig;
			}
			return _PlayerBattleConfigCache;
		}
		set
		{
			GetOrCreatePoco().PlayerBattleConfig = value;
			_PlayerBattleConfigInited = false;
		}
	}

	private SunSpiritCollectComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SunSpiritCollectComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SunSpiritCollectComponent_SetValue());
	}

	public static SunSpiritCollectComponent Create(Aki.TDConfigMgr.Component.Fb.SunSpiritCollectComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SunSpiritCollectComponent
		{
			FbInstance = instance
		};
	}

	public static SunSpiritCollectComponent CreateFromSetValue(SunSpiritCollectComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SunSpiritCollectComponent
		{
			PocoInterface = value
		};
	}

	public new SunSpiritCollectComponent_SetValue ToSetValue()
	{
		return new SunSpiritCollectComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			AreaId = AreaId,
			SunSpiritScale = SunSpiritScale,
			PlayerBattleConfig = PlayerBattleConfig
		};
	}
}
