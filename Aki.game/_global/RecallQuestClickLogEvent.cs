public class RecallQuestClickLogEvent : PlayerCommonLogData
{
	public int i_recall_id;

	public int i_result;

	public override string event_id { get; set; } = "2007";
}
