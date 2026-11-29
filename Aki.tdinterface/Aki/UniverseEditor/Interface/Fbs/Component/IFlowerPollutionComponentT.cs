using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFlowerPollutionComponentT
{
	public bool Disabled { get; set; }

	public IFlowerPollutionSplineConfigT SplineConfigs { get; set; }

	public IFlowerPollutionPointLightConfigT PointLightConfig { get; set; }

	public List<int> ObstacleEntityIds { get; set; }

	public List<int> PollutionSourceEntityIds { get; set; }

	public List<IActionInfoT> OnEnterPollutionRangeActions { get; set; }

	public List<IActionInfoT> OnLeavePollutionRangeActions { get; set; }

	public string BakeData { get; set; }

	public byte NullMask { get; set; }

	public IFlowerPollutionComponentT()
	{
		Disabled = false;
		SplineConfigs = null;
		PointLightConfig = null;
		ObstacleEntityIds = null;
		PollutionSourceEntityIds = null;
		OnEnterPollutionRangeActions = null;
		OnLeavePollutionRangeActions = null;
		BakeData = null;
		NullMask = 0;
	}
}
