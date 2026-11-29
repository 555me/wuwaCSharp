using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideWorldEntityAndLevelPlayT
{
	public EHideType Type { get; set; }

	public List<int> ExcludeEntities { get; set; }

	public byte NullMask { get; set; }

	public IHideWorldEntityAndLevelPlayT()
	{
		Type = EHideType.WorldMonsterAndMonsterTreasure;
		ExcludeEntities = null;
		NullMask = 0;
	}
}
