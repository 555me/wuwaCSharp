public interface IMotorLevelConditionData
{
	int ConditionId { get; set; }

	string ConditionTextId { get; set; }

	bool IsFinished { get; set; }

	int AccessId { get; set; }

	int AccessType { get; set; }

	int RecommendQuestId { get; set; }
}
