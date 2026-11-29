using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class FlowerPollutionComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.FlowerPollutionComponent? FbInstance;

	protected new FlowerPollutionComponent_SetValue? PocoInterface;

	private IFlowerPollutionSplineConfig _SplineConfigsCache;

	private bool _SplineConfigsInited;

	private IFlowerPollutionPointLightConfig _PointLightConfigCache;

	private bool _PointLightConfigInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _OnEnterPollutionRangeActionsCache;

	private bool _OnEnterPollutionRangeActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _OnLeavePollutionRangeActionsCache;

	private bool _OnLeavePollutionRangeActionsInited;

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

	public virtual IFlowerPollutionSplineConfig SplineConfigs
	{
		get
		{
			if (_SplineConfigsInited)
			{
				return _SplineConfigsCache;
			}
			_SplineConfigsInited = true;
			if (FbInstance != null)
			{
				_SplineConfigsCache = IFlowerPollutionSplineConfig.Create(FbInstance.SplineConfigs);
			}
			else
			{
				_SplineConfigsCache = PocoInterface?.SplineConfigs;
			}
			return _SplineConfigsCache;
		}
		set
		{
			GetOrCreatePoco().SplineConfigs = value;
			_SplineConfigsInited = false;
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
			if (FbInstance != null)
			{
				_PointLightConfigCache = IFlowerPollutionPointLightConfig.Create(FbInstance.PointLightConfig);
			}
			else
			{
				_PointLightConfigCache = PocoInterface?.PointLightConfig;
			}
			return _PointLightConfigCache;
		}
		set
		{
			GetOrCreatePoco().PointLightConfig = value;
			_PointLightConfigInited = false;
		}
	}

	public virtual List<int> ObstacleEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ObstacleEntityIds;
			}
			return PocoInterface?.ObstacleEntityIds;
		}
		set
		{
			GetOrCreatePoco().ObstacleEntityIds = value;
		}
	}

	public virtual List<int> PollutionSourceEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PollutionSourceEntityIds;
			}
			return PocoInterface?.PollutionSourceEntityIds;
		}
		set
		{
			GetOrCreatePoco().PollutionSourceEntityIds = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? OnEnterPollutionRangeActions
	{
		get
		{
			if (_OnEnterPollutionRangeActionsInited)
			{
				return _OnEnterPollutionRangeActionsCache;
			}
			_OnEnterPollutionRangeActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> onEnterPollutionRangeActions = FbInstance.OnEnterPollutionRangeActions;
				if (onEnterPollutionRangeActions != null)
				{
					_OnEnterPollutionRangeActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(onEnterPollutionRangeActions.Count);
					for (int i = 0; i < onEnterPollutionRangeActions.Count; i++)
					{
						_OnEnterPollutionRangeActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(onEnterPollutionRangeActions[i]));
					}
				}
			}
			else
			{
				_OnEnterPollutionRangeActionsCache = PocoInterface?.OnEnterPollutionRangeActions;
			}
			return _OnEnterPollutionRangeActionsCache;
		}
		set
		{
			GetOrCreatePoco().OnEnterPollutionRangeActions = value;
			_OnEnterPollutionRangeActionsInited = false;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? OnLeavePollutionRangeActions
	{
		get
		{
			if (_OnLeavePollutionRangeActionsInited)
			{
				return _OnLeavePollutionRangeActionsCache;
			}
			_OnLeavePollutionRangeActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> onLeavePollutionRangeActions = FbInstance.OnLeavePollutionRangeActions;
				if (onLeavePollutionRangeActions != null)
				{
					_OnLeavePollutionRangeActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(onLeavePollutionRangeActions.Count);
					for (int i = 0; i < onLeavePollutionRangeActions.Count; i++)
					{
						_OnLeavePollutionRangeActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(onLeavePollutionRangeActions[i]));
					}
				}
			}
			else
			{
				_OnLeavePollutionRangeActionsCache = PocoInterface?.OnLeavePollutionRangeActions;
			}
			return _OnLeavePollutionRangeActionsCache;
		}
		set
		{
			GetOrCreatePoco().OnLeavePollutionRangeActions = value;
			_OnLeavePollutionRangeActionsInited = false;
		}
	}

	public virtual string BakeData
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BakeData;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.BakeData;
		}
		set
		{
			GetOrCreatePoco().BakeData = value;
		}
	}

	private FlowerPollutionComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FlowerPollutionComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FlowerPollutionComponent_SetValue());
	}

	public static FlowerPollutionComponent Create(Aki.TDConfigMgr.Component.Fb.FlowerPollutionComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FlowerPollutionComponent
		{
			FbInstance = instance
		};
	}

	public static FlowerPollutionComponent CreateFromSetValue(FlowerPollutionComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FlowerPollutionComponent
		{
			PocoInterface = value
		};
	}

	public new FlowerPollutionComponent_SetValue ToSetValue()
	{
		return new FlowerPollutionComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			SplineConfigs = SplineConfigs,
			PointLightConfig = PointLightConfig,
			ObstacleEntityIds = ObstacleEntityIds,
			PollutionSourceEntityIds = PollutionSourceEntityIds,
			OnEnterPollutionRangeActions = OnEnterPollutionRangeActions,
			OnLeavePollutionRangeActions = OnLeavePollutionRangeActions,
			BakeData = BakeData
		};
	}
}
