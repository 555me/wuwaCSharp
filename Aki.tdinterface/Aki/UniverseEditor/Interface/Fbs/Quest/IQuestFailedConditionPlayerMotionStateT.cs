using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestFailedConditionPlayerMotionStateT
{
	public EPlayerMotionState MotionState { get; set; }

	public ECompare Compare { get; set; }

	public IQuestFailedConditionPlayerMotionStateT()
	{
		MotionState = EPlayerMotionState.Ground;
		Compare = ECompare.Eq;
	}
}
