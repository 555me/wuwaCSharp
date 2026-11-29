using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICompareActorVarT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public EConditionCount Count { get; set; }

	public List<ICompareActorVarInChildQuestT> Conditions { get; set; }

	public ICompareActorVarT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Count = EConditionCount.All;
		Conditions = null;
	}
}
