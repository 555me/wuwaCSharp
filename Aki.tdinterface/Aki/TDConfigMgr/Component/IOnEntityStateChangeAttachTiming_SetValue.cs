using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IOnEntityStateChangeAttachTiming_SetValue
{
	public EAttachTimingType Type;

	public List<IAttachTimingEntityStateConfig> StateConfigs;
}
