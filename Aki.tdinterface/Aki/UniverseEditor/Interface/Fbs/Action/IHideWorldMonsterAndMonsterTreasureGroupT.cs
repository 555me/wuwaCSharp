using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideWorldMonsterAndMonsterTreasureGroupT
{
	public EHideType Type { get; set; }

	public List<int> HideRangeEntities { get; set; }

	public IHideWorldMonsterAndMonsterTreasureGroupT()
	{
		Type = EHideType.WorldMonsterAndMonsterTreasure;
		HideRangeEntities = null;
	}
}
