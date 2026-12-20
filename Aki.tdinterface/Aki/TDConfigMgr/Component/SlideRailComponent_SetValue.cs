using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class SlideRailComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public int? SlideSpeed;

	public int? UpSpeed;

	public int? DownSpeed;

	public int RailSplineEntityId;

	public List<IExchangeSlideRailConfig>? ExchangeRailConfigs;

	public List<int>? OwnedEntityIds;
}
