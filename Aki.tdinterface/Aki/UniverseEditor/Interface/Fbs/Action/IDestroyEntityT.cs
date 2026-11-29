using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDestroyEntityT
{
	public List<int> EntityIds { get; set; }

	public bool DelayDestroy { get; set; }

	public byte NullMask { get; set; }

	public IDestroyEntityT()
	{
		EntityIds = null;
		DelayDestroy = false;
		NullMask = 0;
	}
}
