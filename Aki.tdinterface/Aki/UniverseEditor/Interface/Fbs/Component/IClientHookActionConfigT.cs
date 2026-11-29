using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IClientHookActionConfigT
{
	public List<IActionInfoT> HookActions { get; set; }

	public List<IActionInfoT> ExitHookActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public byte NullMask { get; set; }

	public IClientHookActionConfigT()
	{
		HookActions = null;
		ExitHookActions = null;
		FinishActions = null;
		NullMask = 0;
	}
}
