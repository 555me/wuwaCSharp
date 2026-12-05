using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISubScreenModeExit_SetValue
{
	public ESubScreenOperationType Type;

	public List<ISetSubScreenData> ExitConfigs;
}
