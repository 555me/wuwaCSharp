using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFixedPointHookT
{
	public EHookInteractType Type { get; set; }

	public List<IActionInfoT> HookActions { get; set; }

	public List<IActionInfoT> ExitHookActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public IClientHookActionConfigT ClientHookActionConfig { get; set; }

	public float ExitDistance { get; set; }

	public byte NullMask { get; set; }

	public IFixedPointHookT()
	{
		Type = EHookInteractType.FixedPointHook;
		HookActions = null;
		ExitHookActions = null;
		FinishActions = null;
		ClientHookActionConfig = null;
		ExitDistance = 0f;
		NullMask = 0;
	}
}
