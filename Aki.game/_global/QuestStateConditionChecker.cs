public class QuestStateConditionChecker : ISkipConditionChecker
{
	public ISkipCondition<ESkipConditionType> Parse(int[] @params)
	{
		return new QuestStateConditionImpl
		{
			ConditionType = ESkipConditionType.QuestState,
			QuestId = @params[0],
			CheckQuestState = (ESkipQuestState)@params[1]
		};
	}

	public bool Check(int[] @params)
	{
		if (!(Parse(@params) is QuestStateConditionImpl { QuestId: var questId, CheckQuestState: var checkQuestState }))
		{
			return false;
		}
		bool flag = QuestNewModel.Instance.CheckQuestFinished(questId);
		if (checkQuestState == ESkipQuestState.Uncompleted)
		{
			return !flag;
		}
		return flag;
	}
}
