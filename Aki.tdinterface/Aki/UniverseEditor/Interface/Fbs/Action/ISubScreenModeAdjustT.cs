using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubScreenModeAdjustT
{
	public ESubScreenOperationType Type { get; set; }

	public List<ISetSubScreenDataT> AdjustConfigs { get; set; }

	public ISubScreenModeAdjustT()
	{
		Type = ESubScreenOperationType.Init;
		AdjustConfigs = null;
	}
}
