using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestScheduleRoleTowerChallengeTitle : IQuestScheduleType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleRoleTowerChallengeTitle Instance;

	private Aki.TDConfigMgr.Quest.IRoleTowerChallengeTitleTypeBase _TitleTypeCache;

	private bool _TitleTypeInited;

	public override EQuestScheduleType Type => (EQuestScheduleType)Instance.Type;

	public virtual Aki.TDConfigMgr.Quest.IRoleTowerChallengeTitleTypeBase TitleType
	{
		get
		{
			if (_TitleTypeInited)
			{
				return _TitleTypeCache;
			}
			_TitleTypeInited = true;
			_TitleTypeCache = QuestReadHelper.ReadIQuestScheduleRoleTowerChallengeTitle_TitleType(Instance);
			return _TitleTypeCache;
		}
	}

	public static IQuestScheduleRoleTowerChallengeTitle Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleRoleTowerChallengeTitle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestScheduleRoleTowerChallengeTitle
		{
			Instance = instance.Value
		};
	}
}
