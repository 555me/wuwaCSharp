using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideSpecifyEntityT
{
	public EHideType Type { get; set; }

	public List<int> EntityIds { get; set; }

	public IHideSpecifyEntityT()
	{
		Type = EHideType.WorldMonsterAndMonsterTreasure;
		EntityIds = null;
	}
}
