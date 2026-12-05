using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICombatState2ConditionT
{
	public int EntityId { get; set; }

	public string State { get; set; }

	public ECompare Compare { get; set; }

	public EDetectTarget DetectTarget { get; set; }

	public byte NullMask { get; set; }

	public ICombatState2ConditionT()
	{
		EntityId = 0;
		State = null;
		Compare = ECompare.Eq;
		DetectTarget = EDetectTarget.ControlledRole;
		NullMask = 0;
	}
}
