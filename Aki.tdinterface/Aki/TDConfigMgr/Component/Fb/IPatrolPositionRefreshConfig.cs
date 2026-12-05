using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPatrolPositionRefreshConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPatrolPositionRefreshConfig Instance;

	private List<Aki.TDConfigMgr.Component.IPatrolPositionRefreshTrigger> _TriggerConditionsCache;

	private bool _TriggerConditionsInited;

	private IPatrolPositionRefreshAtNearestSplinePointToPlayer? _RefreshCache;

	private bool _RefreshInited;

	public virtual List<Aki.TDConfigMgr.Component.IPatrolPositionRefreshTrigger> TriggerConditions
	{
		get
		{
			if (_TriggerConditionsInited)
			{
				return _TriggerConditionsCache;
			}
			_TriggerConditionsInited = true;
			_TriggerConditionsCache = ComponentReadHelper.ReadIPatrolPositionRefreshConfig_TriggerConditions(Instance);
			return _TriggerConditionsCache;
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
			_RefreshCache = IPatrolPositionRefreshAtNearestSplinePointToPlayer.Create(Instance.Refresh);
			return _RefreshCache;
		}
	}

	public static IPatrolPositionRefreshConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IPatrolPositionRefreshConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPatrolPositionRefreshConfig
		{
			Instance = instance.Value
		};
	}
}
