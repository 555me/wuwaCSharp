using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IListenToEventT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public TCommonEventTypeUnion EventType { get; set; }

	public IListenToEventT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		EventType = null;
	}
}
