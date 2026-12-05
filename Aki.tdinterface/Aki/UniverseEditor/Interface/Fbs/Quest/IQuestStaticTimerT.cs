using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestStaticTimerT
{
	public EStatisticsEventType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public ETimerType TimerType { get; set; }

	public IQuestStaticTimerT()
	{
		Type = EStatisticsEventType.Collect;
		Var = null;
		TimerType = ETimerType.CountDownChallenge;
	}
}
