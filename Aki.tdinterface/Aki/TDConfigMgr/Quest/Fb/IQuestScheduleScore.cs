using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestScheduleScore : IQuestScheduleType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleScore Instance;

	public override EQuestScheduleType Type => (EQuestScheduleType)Instance.Type;

	public static IQuestScheduleScore Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleScore? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestScheduleScore
		{
			Instance = instance.Value
		};
	}
}
