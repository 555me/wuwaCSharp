using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IExchangeSlideRailConfig_SetValue
{
	public int? MaxExchangeDistance;

	public int? MaxExchangeHigh;

	public List<INextSlideRail> NextRails;
}
