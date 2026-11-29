using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMechBurrowHookInteractT
{
	public EMechHookInteractType Type { get; set; }

	public List<IActionInfoT> HookActions { get; set; }

	public List<IActionInfoT> ExitHookActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public IClientHookActionConfigT ClientHookActionConfig { get; set; }

	public IVectorInfoT TargetPos { get; set; }

	public bool CanInterrupt { get; set; }

	public byte NullMask { get; set; }

	public IMechBurrowHookInteractT()
	{
		Type = EMechHookInteractType.FixedPointHook;
		HookActions = null;
		ExitHookActions = null;
		FinishActions = null;
		ClientHookActionConfig = null;
		TargetPos = null;
		CanInterrupt = false;
		NullMask = 0;
	}
}
