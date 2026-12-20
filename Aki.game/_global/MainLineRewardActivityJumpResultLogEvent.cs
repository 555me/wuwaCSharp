public class MainLineRewardActivityJumpResultLogEvent : PlayerCommonLogData
{
	public int i_activity_id;

	public int i_activity_type;

	public int i_quest_id;

	public int i_trigger;

	public int i_result;

	public override string event_id { get; set; } = "1946";
}
