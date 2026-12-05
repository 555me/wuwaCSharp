using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITrapDefenseSpawnMonsterConditionGroupT
{
	public EConditionCount Type { get; set; }

	public List<TTrapDefenseSpawnMonsterConditionUnion> Conditions { get; set; }

	public ITrapDefenseSpawnMonsterConditionGroupT()
	{
		Type = EConditionCount.All;
		Conditions = null;
	}
}
