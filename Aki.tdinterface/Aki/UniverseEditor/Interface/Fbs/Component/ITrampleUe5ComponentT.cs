using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITrampleUe5ComponentT
{
	public bool Disabled { get; set; }

	public bool IsDisposable { get; set; }

	public List<IActionInfoT> TriggerActions { get; set; }

	public List<IActionInfoT> RecoveryActions { get; set; }

	public byte NullMask { get; set; }

	public ITrampleUe5ComponentT()
	{
		Disabled = false;
		IsDisposable = false;
		TriggerActions = null;
		RecoveryActions = null;
		NullMask = 0;
	}
}
