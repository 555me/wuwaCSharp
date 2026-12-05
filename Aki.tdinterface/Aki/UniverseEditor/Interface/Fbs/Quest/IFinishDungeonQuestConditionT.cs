using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFinishDungeonQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public TDungeonConditionTypeUnion Condition { get; set; }

	public IFinishDungeonQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Condition = null;
	}
}
