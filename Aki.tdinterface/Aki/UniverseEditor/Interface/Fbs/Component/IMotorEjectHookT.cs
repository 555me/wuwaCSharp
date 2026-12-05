using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorEjectHookT
{
	public EHookInteractType Type { get; set; }

	public List<IActionInfoT> HookActions { get; set; }

	public List<IActionInfoT> ExitHookActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public IClientHookActionConfigT ClientHookActionConfig { get; set; }

	public float MinPitchAngle { get; set; }

	public float DefaultPitchAngle { get; set; }

	public float MaxPitchAngle { get; set; }

	public float MaxYawAngleDelta { get; set; }

	public float MaxEjectDistance { get; set; }

	public float InterpSpeed { get; set; }

	public TMotorAutoEjectConfigUnion AutoEjectConfig { get; set; }

	public byte NullMask { get; set; }

	public IMotorEjectHookT()
	{
		Type = EHookInteractType.FixedPointHook;
		HookActions = null;
		ExitHookActions = null;
		FinishActions = null;
		ClientHookActionConfig = null;
		MinPitchAngle = 0f;
		DefaultPitchAngle = 0f;
		MaxPitchAngle = 0f;
		MaxYawAngleDelta = 0f;
		MaxEjectDistance = 0f;
		InterpSpeed = 0f;
		AutoEjectConfig = null;
		NullMask = 0;
	}
}
