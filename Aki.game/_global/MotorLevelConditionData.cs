public class MotorLevelConditionData : IMotorLevelConditionData
{
	public int ConditionId { get; set; }

	public string ConditionTextId { get; set; }

	public bool IsFinished { get; set; }

	public int AccessId { get; set; }

	public int AccessType { get; set; }

	public int RecommendQuestId { get; set; }
}
