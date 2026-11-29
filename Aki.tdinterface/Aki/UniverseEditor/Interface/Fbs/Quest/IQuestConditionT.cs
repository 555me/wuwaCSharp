using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public IQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
	}
}
