using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckActivityStateConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int ActivityId { get; set; }

	public ECompare Compare { get; set; }

	public EActivityState ActivityState { get; set; }

	public ICheckActivityStateConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		ActivityId = 0;
		Compare = ECompare.Eq;
		ActivityState = EActivityState.BeforeOpen;
	}
}
