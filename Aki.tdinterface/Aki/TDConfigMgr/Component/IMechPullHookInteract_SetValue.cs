using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IMechPullHookInteract_SetValue
{
	public EMechHookInteractType Type;

	public List<ActionInfo>? HookActions;

	public List<ActionInfo>? ExitHookActions;

	public List<ActionInfo>? FinishActions;

	public IClientHookActionConfig? ClientHookActionConfig;

	public bool? IsPlayPullProgress;

	public float? PullMoveSpeed;

	public bool? IsFixedWhenNotMech;

	public bool? DisableAreaEffect;

	public bool? DisableCollectEffect;
}
