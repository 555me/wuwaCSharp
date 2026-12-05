using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDartSkillConditionGroupT
{
	public EConditionCount Type { get; set; }

	public List<TDartSkillConditionUnion> Conditions { get; set; }

	public IDartSkillConditionGroupT()
	{
		Type = EConditionCount.All;
		Conditions = null;
	}
}
