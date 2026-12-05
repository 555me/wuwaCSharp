public interface ISkipQuestStateCondition : ISkipCondition<ESkipConditionType>
{
	int QuestId { get; set; }

	ESkipQuestState CheckQuestState { get; set; }
}
