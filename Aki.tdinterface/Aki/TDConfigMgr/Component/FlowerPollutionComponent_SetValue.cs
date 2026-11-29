using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class FlowerPollutionComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public IFlowerPollutionSplineConfig SplineConfigs;

	public IFlowerPollutionPointLightConfig PointLightConfig;

	public List<int> ObstacleEntityIds;

	public List<int> PollutionSourceEntityIds;

	public List<ActionInfo>? OnEnterPollutionRangeActions;

	public List<ActionInfo>? OnLeavePollutionRangeActions;

	public string BakeData;
}
