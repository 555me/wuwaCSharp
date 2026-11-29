using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IChongLouHook_SetValue
{
	public EHookInteractType Type;

	public List<ActionInfo>? HookActions;

	public List<ActionInfo>? ExitHookActions;

	public List<ActionInfo>? FinishActions;

	public IClientHookActionConfig? ClientHookActionConfig;

	public float HookMoveSpeed;

	public float Acceleration;

	public float? LateralMoveSpeed;

	public float? LateralAccelerateTime;

	public float? LateralDecelerateTime;

	public float? MaxLateralOffset;

	public float? VerticalMoveSpeed;

	public float? VerticalAccelerateTime;

	public float? VerticalDecelerateTime;
}
