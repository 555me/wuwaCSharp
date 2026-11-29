using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideSpecificEntitiesT
{
	public List<int> EntityIds { get; set; }

	public IHideSpecificEntitiesT()
	{
		EntityIds = null;
	}
}
