using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubScreenModeExitT
{
	public ESubScreenOperationType Type { get; set; }

	public List<ISetSubScreenDataT> ExitConfigs { get; set; }

	public ISubScreenModeExitT()
	{
		Type = ESubScreenOperationType.Init;
		ExitConfigs = null;
	}
}
