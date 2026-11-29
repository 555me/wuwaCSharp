using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPilotThrowT
{
	public EHookInteractType Type { get; set; }

	public List<IActionInfoT> HookActions { get; set; }

	public List<IActionInfoT> ExitHookActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public IClientHookActionConfigT ClientHookActionConfig { get; set; }

	public int TitanEntityId { get; set; }

	public float MinPitchAngle { get; set; }

	public float DefaultPitchAngle { get; set; }

	public float MaxPitchAngle { get; set; }

	public float MaxYawAngleDelta { get; set; }

	public float FlySpeed { get; set; }

	public float Gravity { get; set; }

	public List<IPilotThrowTargetT> TargetList { get; set; }

	public EPilotThrowAutoThrowType AutoThrowType { get; set; }

	public bool IsAutoRide { get; set; }

	public bool DisableInterrupt { get; set; }

	public byte NullMask { get; set; }

	public IPilotThrowT()
	{
		Type = EHookInteractType.FixedPointHook;
		HookActions = null;
		ExitHookActions = null;
		FinishActions = null;
		ClientHookActionConfig = null;
		TitanEntityId = 0;
		MinPitchAngle = 0f;
		DefaultPitchAngle = 0f;
		MaxPitchAngle = 0f;
		MaxYawAngleDelta = 0f;
		FlySpeed = 0f;
		Gravity = 0f;
		TargetList = null;
		AutoThrowType = EPilotThrowAutoThrowType.LowAngle;
		IsAutoRide = false;
		DisableInterrupt = false;
		NullMask = 0;
	}
}
