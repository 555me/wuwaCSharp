using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IMotorEjectHook_SetValue
{
	public EHookInteractType Type;

	public List<ActionInfo>? HookActions;

	public List<ActionInfo>? ExitHookActions;

	public List<ActionInfo>? FinishActions;

	public IClientHookActionConfig? ClientHookActionConfig;

	public float MinPitchAngle;

	public float DefaultPitchAngle;

	public float MaxPitchAngle;

	public float MaxYawAngleDelta;

	public float MaxEjectDistance;

	public float InterpSpeed;

	public IMotorAutoEjectConfigBase? AutoEjectConfig;
}
