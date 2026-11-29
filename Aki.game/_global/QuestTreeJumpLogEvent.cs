public class QuestTreeJumpLogEvent : PlayerCommonLogData
{
	public int i_chapter_id;

	public int i_quest_id;

	public int i_quest_status;

	public int i_quest_type;

	public int i_motion;

	public override string event_id { get; set; } = "1918";
}
