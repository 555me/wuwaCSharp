using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class RoadNetworkNavigationComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.RoadNetworkNavigationComponent? FbInstance;

	protected new RoadNetworkNavigationComponent_SetValue? PocoInterface;

	private ITrafficNavigationConfig _BasicConfigCache;

	private bool _BasicConfigInited;

	private IObstacleDetectionConfig _ObstacleConfigCache;

	private bool _ObstacleConfigInited;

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

	public virtual bool? KeepSelf
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepSelf;
			}
			return PocoInterface?.KeepSelf;
		}
		set
		{
			GetOrCreatePoco().KeepSelf = value;
		}
	}

	public virtual ITrafficNavigationConfig BasicConfig
	{
		get
		{
			if (_BasicConfigInited)
			{
				return _BasicConfigCache;
			}
			_BasicConfigInited = true;
			if (FbInstance != null)
			{
				_BasicConfigCache = ITrafficNavigationConfig.Create(FbInstance.BasicConfig);
			}
			else
			{
				_BasicConfigCache = PocoInterface?.BasicConfig;
			}
			return _BasicConfigCache;
		}
		set
		{
			GetOrCreatePoco().BasicConfig = value;
			_BasicConfigInited = false;
		}
	}

	public virtual IObstacleDetectionConfig ObstacleConfig
	{
		get
		{
			if (_ObstacleConfigInited)
			{
				return _ObstacleConfigCache;
			}
			_ObstacleConfigInited = true;
			if (FbInstance != null)
			{
				_ObstacleConfigCache = IObstacleDetectionConfig.Create(FbInstance.ObstacleConfig);
			}
			else
			{
				_ObstacleConfigCache = PocoInterface?.ObstacleConfig;
			}
			return _ObstacleConfigCache;
		}
		set
		{
			GetOrCreatePoco().ObstacleConfig = value;
			_ObstacleConfigInited = false;
		}
	}

	private RoadNetworkNavigationComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RoadNetworkNavigationComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RoadNetworkNavigationComponent_SetValue());
	}

	public static RoadNetworkNavigationComponent Create(Aki.TDConfigMgr.Component.Fb.RoadNetworkNavigationComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RoadNetworkNavigationComponent
		{
			FbInstance = instance
		};
	}

	public static RoadNetworkNavigationComponent CreateFromSetValue(RoadNetworkNavigationComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RoadNetworkNavigationComponent
		{
			PocoInterface = value
		};
	}

	public new RoadNetworkNavigationComponent_SetValue ToSetValue()
	{
		return new RoadNetworkNavigationComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			KeepSelf = KeepSelf,
			BasicConfig = BasicConfig,
			ObstacleConfig = ObstacleConfig
		};
	}
}
