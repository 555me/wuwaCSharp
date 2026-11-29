using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestFailedConditionPlayerMovementModeT
{
	public EPlayerMovementMode Mode { get; set; }

	public ECompare Compare { get; set; }

	public IQuestFailedConditionPlayerMovementModeT()
	{
		Mode = EPlayerMovementMode.Ski;
		Compare = ECompare.Eq;
	}
}
