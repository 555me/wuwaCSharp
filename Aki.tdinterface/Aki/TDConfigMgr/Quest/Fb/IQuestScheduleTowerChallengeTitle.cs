using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestScheduleTowerChallengeTitle : IQuestScheduleType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleTowerChallengeTitle Instance;

	public override EQuestScheduleType Type => (EQuestScheduleType)Instance.Type;

	public static IQuestScheduleTowerChallengeTitle Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleTowerChallengeTitle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestScheduleTowerChallengeTitle
		{
			Instance = instance.Value
		};
	}
}
