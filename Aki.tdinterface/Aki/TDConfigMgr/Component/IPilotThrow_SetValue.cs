using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IPilotThrow_SetValue
{
	public EHookInteractType Type;

	public List<ActionInfo>? HookActions;

	public List<ActionInfo>? ExitHookActions;

	public List<ActionInfo>? FinishActions;

	public IClientHookActionConfig? ClientHookActionConfig;

	public int TitanEntityId;

	public float MinPitchAngle;

	public float DefaultPitchAngle;

	public float MaxPitchAngle;

	public float MaxYawAngleDelta;

	public float FlySpeed;

	public float? Gravity;

	public List<IPilotThrowTarget> TargetList;

	public EPilotThrowAutoThrowType? AutoThrowType;

	public bool? IsAutoRide;

	public bool? DisableInterrupt;
}
