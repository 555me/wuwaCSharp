using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckEntityStateQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public List<IEntityStateConditionT> Conditions { get; set; }

	public ICheckEntityStateQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Conditions = null;
	}
}
