using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class TimeScheduleComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<ITimeScheduleConfig> TimeScheduleConfigs;
}
