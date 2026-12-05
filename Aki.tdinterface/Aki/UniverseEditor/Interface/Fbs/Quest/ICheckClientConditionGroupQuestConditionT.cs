using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckClientConditionGroupQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public IConditionGroupT Condition { get; set; }

	public ICheckClientConditionGroupQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Condition = null;
	}
}
