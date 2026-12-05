using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IGetItemQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public List<IItemConfigT> Items { get; set; }

	public IGetItemQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Items = null;
	}
}
