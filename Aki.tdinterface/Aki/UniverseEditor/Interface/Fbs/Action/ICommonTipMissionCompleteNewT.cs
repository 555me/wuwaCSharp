namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonTipMissionCompleteNewT
{
	public ECommonTipType Type { get; set; }

	public EQuestCommonTipType QuestType { get; set; }

	public string TipTextKey { get; set; }

	public ICommonTipMissionCompleteNewT()
	{
		Type = ECommonTipType.ChallengeCondition;
		QuestType = EQuestCommonTipType.Branch;
		TipTextKey = null;
	}
}
