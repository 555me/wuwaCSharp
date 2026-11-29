using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestScheduleProgressValue : IQuestScheduleType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleProgressValue Instance;

	public override EQuestScheduleType Type => (EQuestScheduleType)Instance.Type;

	public virtual int TargetProgressEntity => Instance.TargetProgressEntity;

	public static IQuestScheduleProgressValue Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleProgressValue? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestScheduleProgressValue
		{
			Instance = instance.Value
		};
	}
}
