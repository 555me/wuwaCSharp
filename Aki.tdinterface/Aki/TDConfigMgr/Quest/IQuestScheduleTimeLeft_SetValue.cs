using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Quest;

public class IQuestScheduleTimeLeft_SetValue
{
	public EQuestScheduleType Type;

	public ETimerType TimerType;

	public int TimeLeft;

	public ETimeLeftIconType IconType;

	public bool? ShowTime;
}
