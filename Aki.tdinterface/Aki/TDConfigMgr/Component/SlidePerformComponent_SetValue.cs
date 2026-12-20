using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class SlidePerformComponent_SetValue
{
	public bool? Disabled;

	public int? SlideSpeed;

	public int? UpSpeed;

	public int? DownSpeed;

	public int RailSplineEntityId;

	public List<IExchangeSlideRailConfig>? ExchangeRailConfigs;

	public List<int>? OwnedEntityIds;

	public bool? EdIsLocked;

	public ISlopeSlidePerform SlidePerformConfig;
}
