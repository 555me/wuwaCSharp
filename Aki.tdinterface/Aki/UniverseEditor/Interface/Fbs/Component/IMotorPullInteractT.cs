using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorPullInteractT
{
	public EHookInteractType Type { get; set; }

	public List<IActionInfoT> HookActions { get; set; }

	public List<IActionInfoT> ExitHookActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public IClientHookActionConfigT ClientHookActionConfig { get; set; }

	public bool IsPlayPullProgress { get; set; }

	public float PullMoveSpeed { get; set; }

	public bool IsFixedWhenNotRide { get; set; }

	public bool DisableAreaEffect { get; set; }

	public bool DisableCollectEffect { get; set; }

	public byte NullMask { get; set; }

	public IMotorPullInteractT()
	{
		Type = EHookInteractType.FixedPointHook;
		HookActions = null;
		ExitHookActions = null;
		FinishActions = null;
		ClientHookActionConfig = null;
		IsPlayPullProgress = false;
		PullMoveSpeed = 0f;
		IsFixedWhenNotRide = false;
		DisableAreaEffect = false;
		DisableCollectEffect = false;
		NullMask = 0;
	}
}
