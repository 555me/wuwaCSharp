using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckConditionGroupQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public IConditionGroupT Condition { get; set; }

	public ICheckConditionGroupQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Condition = null;
	}
}
