using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IProbabilityRefreshGroupT
{
	public string CheckOccupation { get; set; }

	public List<IProbabilityRefreshItemT> RefreshItems { get; set; }

	public IProbabilityRefreshGroupT()
	{
		CheckOccupation = null;
		RefreshItems = null;
	}
}
