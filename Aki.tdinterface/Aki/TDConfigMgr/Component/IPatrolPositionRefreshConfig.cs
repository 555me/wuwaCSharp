using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPatrolPositionRefreshConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IPatrolPositionRefreshConfig? FbInstance;

	protected IPatrolPositionRefreshConfig_SetValue? PocoInterface;

	private IPatrolPositionRefreshAtNearestSplinePointToPlayer _RefreshCache;

	private bool _RefreshInited;

	public virtual List<IPatrolPositionRefreshTrigger> TriggerConditions
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerConditions;
			}
			return PocoInterface?.TriggerConditions;
		}
		set
		{
			GetOrCreatePoco().TriggerConditions = value;
		}
	}

	public virtual IPatrolPositionRefreshAtNearestSplinePointToPlayer Refresh
	{
		get
		{
			if (_RefreshInited)
			{
				return _RefreshCache;
			}
			_RefreshInited = true;
			if (FbInstance != null)
			{
				_RefreshCache = IPatrolPositionRefreshAtNearestSplinePointToPlayer.Create(FbInstance.Refresh);
			}
			else
			{
				_RefreshCache = PocoInterface?.Refresh;
			}
			return _RefreshCache;
		}
		set
		{
			GetOrCreatePoco().Refresh = value;
			_RefreshInited = false;
		}
	}

	private IPatrolPositionRefreshConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPatrolPositionRefreshConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPatrolPositionRefreshConfig_SetValue());
	}

	public static IPatrolPositionRefreshConfig Create(Aki.TDConfigMgr.Component.Fb.IPatrolPositionRefreshConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPatrolPositionRefreshConfig
		{
			FbInstance = instance
		};
	}

	public static IPatrolPositionRefreshConfig CreateFromSetValue(IPatrolPositionRefreshConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPatrolPositionRefreshConfig
		{
			PocoInterface = value
		};
	}

	public IPatrolPositionRefreshConfig_SetValue ToSetValue()
	{
		return new IPatrolPositionRefreshConfig_SetValue
		{
			TriggerConditions = TriggerConditions,
			Refresh = Refresh
		};
	}
}
