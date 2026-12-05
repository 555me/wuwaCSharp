using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Quest;

public class ISaveConfig_SetValue
{
	public bool? IsTemp;

	public bool? EnableRollbackWhileSwitchOnlineMode;

	public bool? DisableRollbackWhileReconnect;

	public IPosRollbackConfig? PosRollbackCfg;

	public List<ActionInfo>? EnterActions;

	public List<IInitConditionActions>? InitConditionActions;
}
