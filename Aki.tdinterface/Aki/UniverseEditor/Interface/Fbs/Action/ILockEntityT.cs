using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILockEntityT
{
	public List<int> EntityIds { get; set; }

	public ILockEntityT()
	{
		EntityIds = null;
	}
}
