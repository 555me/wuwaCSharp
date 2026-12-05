public class QuestTreeClickLogEvent : PlayerCommonLogData
{
	public int i_chapter_id;

	public int i_quest_id;

	public int i_quest_status;

	public int i_quest_type;

	public override string event_id { get; set; } = "1912";
}
