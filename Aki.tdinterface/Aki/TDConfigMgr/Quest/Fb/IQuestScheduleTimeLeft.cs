using Aki.TDConfigMgr.Action;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestScheduleTimeLeft : IQuestScheduleType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleTimeLeft Instance;

	public override EQuestScheduleType Type => (EQuestScheduleType)Instance.Type;

	public virtual ETimerType TimerType => (ETimerType)Instance.TimerType;

	public virtual int TimeLeft => Instance.TimeLeft;

	public virtual ETimeLeftIconType IconType => (ETimeLeftIconType)Instance.IconType;

	public virtual bool? ShowTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ShowTime;
		}
	}

	public static IQuestScheduleTimeLeft Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleTimeLeft? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestScheduleTimeLeft
		{
			Instance = instance.Value
		};
	}
}
