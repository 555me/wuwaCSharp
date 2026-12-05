using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestScheduleEntityHP : IQuestScheduleType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleEntityHP Instance;

	public override EQuestScheduleType Type => (EQuestScheduleType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static IQuestScheduleEntityHP Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleEntityHP? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestScheduleEntityHP
		{
			Instance = instance.Value
		};
	}
}
