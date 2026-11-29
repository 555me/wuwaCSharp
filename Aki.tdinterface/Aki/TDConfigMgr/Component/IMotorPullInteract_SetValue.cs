using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IMotorPullInteract_SetValue
{
	public EHookInteractType Type;

	public List<ActionInfo>? HookActions;

	public List<ActionInfo>? ExitHookActions;

	public List<ActionInfo>? FinishActions;

	public IClientHookActionConfig? ClientHookActionConfig;

	public bool? IsPlayPullProgress;

	public float? PullMoveSpeed;

	public bool? IsFixedWhenNotRide;

	public bool? DisableAreaEffect;

	public bool? DisableCollectEffect;
}
