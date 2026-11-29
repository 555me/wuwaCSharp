using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDetectCombatState2ConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public EConditionCount Count { get; set; }

	public List<ICombatState2ConditionT> Conditions { get; set; }

	public IDetectCombatState2ConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Count = EConditionCount.All;
		Conditions = null;
	}
}
