using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IFlyingFeather_SetValue
{
	public EHookInteractType Type;

	public List<ActionInfo>? HookActions;

	public List<ActionInfo>? ExitHookActions;

	public List<ActionInfo>? FinishActions;

	public IClientHookActionConfig? ClientHookActionConfig;

	public int? EntityId;
}
