using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISubScreenModeAdjust_SetValue
{
	public ESubScreenOperationType Type;

	public List<ISetSubScreenData> AdjustConfigs;
}
