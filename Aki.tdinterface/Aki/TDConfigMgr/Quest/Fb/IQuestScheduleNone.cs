using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestScheduleNone : IQuestScheduleType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleNone Instance;

	public override EQuestScheduleType Type => (EQuestScheduleType)Instance.Type;

	public static IQuestScheduleNone Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleNone? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestScheduleNone
		{
			Instance = instance.Value
		};
	}
}
