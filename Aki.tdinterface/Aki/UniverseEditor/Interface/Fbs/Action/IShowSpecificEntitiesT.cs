using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowSpecificEntitiesT
{
	public List<int> EntityIds { get; set; }

	public bool DelayShow { get; set; }

	public IShowSpecificEntitiesT()
	{
		EntityIds = null;
		DelayShow = false;
	}
}
