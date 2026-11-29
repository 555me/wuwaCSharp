public class SheriffQuestLogEvent : PlayerCommonLogData
{
	public int i_area_id;

	public int i_quest_id;

	public int i_quest_status;

	public override string event_id { get; set; } = "1930";
}
