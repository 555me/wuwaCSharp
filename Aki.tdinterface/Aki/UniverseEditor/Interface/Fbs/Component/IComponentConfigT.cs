using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IComponentConfigT
{
	public List<EAction> BaseActions { get; set; }

	public string ActionsByComponent { get; set; }

	public IComponentConfigT()
	{
		BaseActions = null;
		ActionsByComponent = null;
	}
}
