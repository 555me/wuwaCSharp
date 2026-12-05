using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleTimeLeftT
{
	public EQuestScheduleType Type { get; set; }

	public ETimerType TimerType { get; set; }

	public int TimeLeft { get; set; }

	public ETimeLeftIconType IconType { get; set; }

	public bool ShowTime { get; set; }

	public byte NullMask { get; set; }

	public IQuestScheduleTimeLeftT()
	{
		Type = EQuestScheduleType.None;
		TimerType = ETimerType.CountDownChallenge;
		TimeLeft = 0;
		IconType = ETimeLeftIconType.AkiWorld;
		ShowTime = false;
		NullMask = 0;
	}
}
