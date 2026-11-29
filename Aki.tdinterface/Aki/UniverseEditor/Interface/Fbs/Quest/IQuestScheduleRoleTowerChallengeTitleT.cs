namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestScheduleRoleTowerChallengeTitleT
{
	public EQuestScheduleType Type { get; set; }

	public TRoleTowerChallengeTitleTypeUnion TitleType { get; set; }

	public IQuestScheduleRoleTowerChallengeTitleT()
	{
		Type = EQuestScheduleType.None;
		TitleType = null;
	}
}
