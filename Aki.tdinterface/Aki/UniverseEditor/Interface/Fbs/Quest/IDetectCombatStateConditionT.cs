using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDetectCombatStateConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int EntityId { get; set; }

	public string State { get; set; }

	public ECompare Compare { get; set; }

	public byte NullMask { get; set; }

	public IDetectCombatStateConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		EntityId = 0;
		State = null;
		Compare = ECompare.Eq;
		NullMask = 0;
	}
}
