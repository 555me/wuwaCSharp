using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IChongLouHookT
{
	public EHookInteractType Type { get; set; }

	public List<IActionInfoT> HookActions { get; set; }

	public List<IActionInfoT> ExitHookActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public IClientHookActionConfigT ClientHookActionConfig { get; set; }

	public float HookMoveSpeed { get; set; }

	public float Acceleration { get; set; }

	public float LateralMoveSpeed { get; set; }

	public float LateralAccelerateTime { get; set; }

	public float LateralDecelerateTime { get; set; }

	public float MaxLateralOffset { get; set; }

	public float VerticalMoveSpeed { get; set; }

	public float VerticalAccelerateTime { get; set; }

	public float VerticalDecelerateTime { get; set; }

	public ushort NullMask { get; set; }

	public IChongLouHookT()
	{
		Type = EHookInteractType.FixedPointHook;
		HookActions = null;
		ExitHookActions = null;
		FinishActions = null;
		ClientHookActionConfig = null;
		HookMoveSpeed = 0f;
		Acceleration = 0f;
		LateralMoveSpeed = 0f;
		LateralAccelerateTime = 0f;
		LateralDecelerateTime = 0f;
		MaxLateralOffset = 0f;
		VerticalMoveSpeed = 0f;
		VerticalAccelerateTime = 0f;
		VerticalDecelerateTime = 0f;
		NullMask = 0;
	}
}
