using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHideSpecifyLevelPlayGroupT
{
	public EHideType Type { get; set; }

	public List<int> LevelPlays { get; set; }

	public IHideSpecifyLevelPlayGroupT()
	{
		Type = EHideType.WorldMonsterAndMonsterTreasure;
		LevelPlays = null;
	}
}
