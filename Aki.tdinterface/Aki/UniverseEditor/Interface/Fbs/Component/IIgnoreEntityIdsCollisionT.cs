using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IIgnoreEntityIdsCollisionT
{
	public List<int> EntityIds { get; set; }

	public IIgnoreEntityIdsCollisionT()
	{
		EntityIds = null;
	}
}
