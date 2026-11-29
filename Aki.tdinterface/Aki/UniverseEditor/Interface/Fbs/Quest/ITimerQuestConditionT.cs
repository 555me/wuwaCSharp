using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITimerQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int Time { get; set; }

	public TVarRefUnion VarForTime { get; set; }

	public ETimerType TimerType { get; set; }

	public ITimerUiConfigT UiConfig { get; set; }

	public byte NullMask { get; set; }

	public ITimerQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Time = 0;
		VarForTime = null;
		TimerType = ETimerType.CountDownChallenge;
		UiConfig = null;
		NullMask = 0;
	}
}
