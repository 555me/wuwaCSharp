using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IVisionSystemQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public TVisionSystemQuestUnion Quest { get; set; }

	public IVisionSystemQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Quest = null;
	}
}
