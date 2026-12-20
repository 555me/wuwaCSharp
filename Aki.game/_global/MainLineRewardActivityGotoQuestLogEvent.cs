public class MainLineRewardActivityGotoQuestLogEvent : PlayerCommonLogData
{
	public int i_activity_id;

	public int i_activity_type;

	public int i_quest_id;

	public int i_trigger;

	public override string event_id { get; set; } = "1945";
}
