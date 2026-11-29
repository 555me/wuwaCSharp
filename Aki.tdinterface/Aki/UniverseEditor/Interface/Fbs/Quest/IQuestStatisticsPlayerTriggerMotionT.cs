using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestStatisticsPlayerTriggerMotionT
{
	public EStatisticsEventType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public EPlayerTriggerMotion MotionType { get; set; }

	public IQuestStatisticsPlayerTriggerMotionT()
	{
		Type = EStatisticsEventType.Collect;
		Var = null;
		MotionType = EPlayerTriggerMotion.GroundSprint;
	}
}
