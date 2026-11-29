public class MotorTechTaskNode
{
	public int TaskId { get; set; }

	public int TreeType { get; set; }

	public EMotorTechTaskType Type { get; set; }

	public long StartTime { get; set; }

	public long EndTime { get; set; }

	public MotorTechTaskProcess ProcessInfo { get; set; } = new MotorTechTaskProcess();

	public MotorTechTaskReward RewardInfo { get; set; } = new MotorTechTaskReward();
}
