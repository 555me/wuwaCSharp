using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideSpecifyEntityGroupT
{
	public EHideType Type { get; set; }

	public List<int> EntityIds { get; set; }

	public bool ForceClean { get; set; }

	public byte NullMask { get; set; }

	public IHideSpecifyEntityGroupT()
	{
		Type = EHideType.WorldMonsterAndMonsterTreasure;
		EntityIds = null;
		ForceClean = false;
		NullMask = 0;
	}
}
