using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMechFixedPointHookInteractT
{
	public EMechHookInteractType Type { get; set; }

	public List<IActionInfoT> HookActions { get; set; }

	public List<IActionInfoT> ExitHookActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public IClientHookActionConfigT ClientHookActionConfig { get; set; }

	public IMechBehaviorConfigT MechBehaviorConfig { get; set; }

	public byte NullMask { get; set; }

	public IMechFixedPointHookInteractT()
	{
		Type = EMechHookInteractType.FixedPointHook;
		HookActions = null;
		ExitHookActions = null;
		FinishActions = null;
		ClientHookActionConfig = null;
		MechBehaviorConfig = null;
		NullMask = 0;
	}
}
