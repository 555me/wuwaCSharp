using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IWaitUntilLevelSequenceReachMarkT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int EntityId { get; set; }

	public string Mark { get; set; }

	public IWaitUntilLevelSequenceReachMarkT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		EntityId = 0;
		Mark = null;
	}
}
