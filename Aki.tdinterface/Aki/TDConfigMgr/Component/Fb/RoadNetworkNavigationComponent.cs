using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class RoadNetworkNavigationComponent : IComponentBase
{
	private IRoadNetworkNavigationComponent Instance;

	private ITrafficNavigationConfig? _BasicConfigCache;

	private bool _BasicConfigInited;

	private IObstacleDetectionConfig? _ObstacleConfigCache;

	private bool _ObstacleConfigInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual bool? KeepSelf
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.KeepSelf;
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
			_BasicConfigCache = ITrafficNavigationConfig.Create(Instance.BasicConfig);
			return _BasicConfigCache;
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
			_ObstacleConfigCache = IObstacleDetectionConfig.Create(Instance.ObstacleConfig);
			return _ObstacleConfigCache;
		}
	}

	public static RoadNetworkNavigationComponent Create(IRoadNetworkNavigationComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RoadNetworkNavigationComponent
		{
			Instance = instance.Value
		};
	}
}
