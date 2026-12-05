using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUnlockEntityT
{
	public List<int> EntityIds { get; set; }

	public IUnlockEntityT()
	{
		EntityIds = null;
	}
}
