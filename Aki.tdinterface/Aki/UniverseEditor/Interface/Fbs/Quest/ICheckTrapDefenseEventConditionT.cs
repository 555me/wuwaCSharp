using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckTrapDefenseEventConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public TCheckTrapDefenseEventUnion Config { get; set; }

	public ICheckTrapDefenseEventConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Config = null;
	}
}
