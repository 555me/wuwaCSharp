using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IQuestStateEqualConditionT
{
	public ECondition Type { get; set; }

	public int QuestId { get; set; }

	public EQuestState State { get; set; }

	public ECompare Compare { get; set; }

	public IQuestStateEqualConditionT()
	{
		Type = ECondition.CompareVar;
		QuestId = 0;
		State = EQuestState.InActive;
		Compare = ECompare.Eq;
	}
}
