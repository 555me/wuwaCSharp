using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestScheduleType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleType Instance;

	public virtual EQuestScheduleType Type => (EQuestScheduleType)Instance.Type;

	public static IQuestScheduleType Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestScheduleType
		{
			Instance = instance.Value
		};
	}
}
