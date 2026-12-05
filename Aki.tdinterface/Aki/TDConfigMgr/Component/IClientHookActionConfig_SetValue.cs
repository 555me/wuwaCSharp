using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IClientHookActionConfig_SetValue
{
	public List<ActionInfo>? HookActions;

	public List<ActionInfo>? ExitHookActions;

	public List<ActionInfo>? FinishActions;
}
