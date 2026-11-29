using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoPressureTriggerT
{
	public EWuWaGoEntityType Type { get; set; }

	public IWuWaGoGridLinkDataT LinkData { get; set; }

	public List<IActionInfoT> EnterActionList { get; set; }

	public List<IActionInfoT> ExitActionList { get; set; }

	public IWuWaGoPressureTriggerT()
	{
		Type = EWuWaGoEntityType.LevelCenter;
		LinkData = new IWuWaGoGridLinkDataT();
		EnterActionList = null;
		ExitActionList = null;
	}
}
