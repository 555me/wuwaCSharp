public class QuestStateConditionImpl : ISkipQuestStateCondition, ISkipCondition<ESkipConditionType>
{
	public ESkipConditionType ConditionType { get; set; }

	public int QuestId { get; set; }

	public ESkipQuestState CheckQuestState { get; set; }
}
