using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ILeaveDungeonConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public ILeaveDungeonConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
	}
}
