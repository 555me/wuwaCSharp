using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClearEntityVisibleTagT
{
	public List<int> EntityIds { get; set; }

	public IClearEntityVisibleTagT()
	{
		EntityIds = null;
	}
}
