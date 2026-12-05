using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class FlowerPollutionComponent : IComponentBase
{
	private IFlowerPollutionComponent Instance;

	private IFlowerPollutionSplineConfig? _SplineConfigsCache;

	private bool _SplineConfigsInited;

	private IFlowerPollutionPointLightConfig? _PointLightConfigCache;

	private bool _PointLightConfigInited;

	private List<int> _ObstacleEntityIdsCache;

	private bool _ObstacleEntityIdsInited;

	private List<int> _PollutionSourceEntityIdsCache;

	private bool _PollutionSourceEntityIdsInited;

	private List<ActionInfo>? _OnEnterPollutionRangeActionsCache;

	private bool _OnEnterPollutionRangeActionsInited;

	private List<ActionInfo>? _OnLeavePollutionRangeActionsCache;

	private bool _OnLeavePollutionRangeActionsInited;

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

	public virtual IFlowerPollutionSplineConfig SplineConfigs
	{
		get
		{
			if (_SplineConfigsInited)
			{
				return _SplineConfigsCache;
			}
			_SplineConfigsInited = true;
			_SplineConfigsCache = IFlowerPollutionSplineConfig.Create(Instance.SplineConfigs);
			return _SplineConfigsCache;
		}
	}

	public virtual IFlowerPollutionPointLightConfig PointLightConfig
	{
		get
		{
			if (_PointLightConfigInited)
			{
				return _PointLightConfigCache;
			}
			_PointLightConfigInited = true;
			_PointLightConfigCache = IFlowerPollutionPointLightConfig.Create(Instance.PointLightConfig);
			return _PointLightConfigCache;
		}
	}

	public virtual List<int> ObstacleEntityIds
	{
		get
		{
			if (_ObstacleEntityIdsInited)
			{
				return _ObstacleEntityIdsCache;
			}
			_ObstacleEntityIdsInited = true;
			int obstacleEntityIdsLength = Instance.ObstacleEntityIdsLength;
			_ObstacleEntityIdsCache = new List<int>(obstacleEntityIdsLength);
			for (int i = 0; i < obstacleEntityIdsLength; i++)
			{
				_ObstacleEntityIdsCache.Add(Instance.ObstacleEntityIds(i));
			}
			return _ObstacleEntityIdsCache;
		}
	}

	public virtual List<int> PollutionSourceEntityIds
	{
		get
		{
			if (_PollutionSourceEntityIdsInited)
			{
				return _PollutionSourceEntityIdsCache;
			}
			_PollutionSourceEntityIdsInited = true;
			int pollutionSourceEntityIdsLength = Instance.PollutionSourceEntityIdsLength;
			_PollutionSourceEntityIdsCache = new List<int>(pollutionSourceEntityIdsLength);
			for (int i = 0; i < pollutionSourceEntityIdsLength; i++)
			{
				_PollutionSourceEntityIdsCache.Add(Instance.PollutionSourceEntityIds(i));
			}
			return _PollutionSourceEntityIdsCache;
		}
	}

	public virtual List<ActionInfo>? OnEnterPollutionRangeActions
	{
		get
		{
			if (_OnEnterPollutionRangeActionsInited)
			{
				return _OnEnterPollutionRangeActionsCache;
			}
			_OnEnterPollutionRangeActionsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int onEnterPollutionRangeActionsLength = Instance.OnEnterPollutionRangeActionsLength;
			_OnEnterPollutionRangeActionsCache = new List<ActionInfo>(onEnterPollutionRangeActionsLength);
			for (int i = 0; i < onEnterPollutionRangeActionsLength; i++)
			{
				_OnEnterPollutionRangeActionsCache.Add(ActionInfo.Create(Instance.OnEnterPollutionRangeActions(i)));
			}
			return _OnEnterPollutionRangeActionsCache;
		}
	}

	public virtual List<ActionInfo>? OnLeavePollutionRangeActions
	{
		get
		{
			if (_OnLeavePollutionRangeActionsInited)
			{
				return _OnLeavePollutionRangeActionsCache;
			}
			_OnLeavePollutionRangeActionsInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int onLeavePollutionRangeActionsLength = Instance.OnLeavePollutionRangeActionsLength;
			_OnLeavePollutionRangeActionsCache = new List<ActionInfo>(onLeavePollutionRangeActionsLength);
			for (int i = 0; i < onLeavePollutionRangeActionsLength; i++)
			{
				_OnLeavePollutionRangeActionsCache.Add(ActionInfo.Create(Instance.OnLeavePollutionRangeActions(i)));
			}
			return _OnLeavePollutionRangeActionsCache;
		}
	}

	public virtual string BakeData => Instance.BakeData;

	public static FlowerPollutionComponent Create(IFlowerPollutionComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FlowerPollutionComponent
		{
			Instance = instance.Value
		};
	}
}
