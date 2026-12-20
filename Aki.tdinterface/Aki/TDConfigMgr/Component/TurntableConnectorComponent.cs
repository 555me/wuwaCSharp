using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class TurntableConnectorComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.TurntableConnectorComponent? FbInstance;

	protected new TurntableConnectorComponent_SetValue? PocoInterface;

	private ICircuitConnect _GameplayCache;

	private bool _GameplayInited;

	private ITurntableConnectorNormalDiskSockets _DiskSocketsCache;

	private bool _DiskSocketsInited;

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

	public virtual ICircuitConnect Gameplay
	{
		get
		{
			if (_GameplayInited)
			{
				return _GameplayCache;
			}
			_GameplayInited = true;
			if (FbInstance != null)
			{
				_GameplayCache = ICircuitConnect.Create(FbInstance.Gameplay);
			}
			else
			{
				_GameplayCache = PocoInterface?.Gameplay;
			}
			return _GameplayCache;
		}
		set
		{
			GetOrCreatePoco().Gameplay = value;
			_GameplayInited = false;
		}
	}

	public virtual ITurntableConnectorNormalDiskSockets DiskSockets
	{
		get
		{
			if (_DiskSocketsInited)
			{
				return _DiskSocketsCache;
			}
			_DiskSocketsInited = true;
			if (FbInstance != null)
			{
				_DiskSocketsCache = ITurntableConnectorNormalDiskSockets.Create(FbInstance.DiskSockets);
			}
			else
			{
				_DiskSocketsCache = PocoInterface?.DiskSockets;
			}
			return _DiskSocketsCache;
		}
		set
		{
			GetOrCreatePoco().DiskSockets = value;
			_DiskSocketsInited = false;
		}
	}

	private TurntableConnectorComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new TurntableConnectorComponent_SetValue());
	}

	public static TurntableConnectorComponent Create(Aki.TDConfigMgr.Component.Fb.TurntableConnectorComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TurntableConnectorComponent
		{
			FbInstance = instance
		};
	}

	public static TurntableConnectorComponent CreateFromSetValue(TurntableConnectorComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TurntableConnectorComponent
		{
			PocoInterface = value
		};
	}

	public new TurntableConnectorComponent_SetValue ToSetValue()
	{
		return new TurntableConnectorComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Gameplay = Gameplay,
			DiskSockets = DiskSockets
		};
	}
}
