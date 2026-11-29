using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IUnlockEntityForGmT
{
	public EGmCommand Type { get; set; }

	public List<int> EntityIds { get; set; }

	public IUnlockEntityForGmT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		EntityIds = null;
	}
}
