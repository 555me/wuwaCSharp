using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICompareVarConditionInChildQuestT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public EConditionCount Count { get; set; }

	public List<ICompareVarInChildQuestT> Conditions { get; set; }

	public ICompareVarConditionInChildQuestT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Count = EConditionCount.All;
		Conditions = null;
	}
}
