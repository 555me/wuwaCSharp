public class ActivityRecommendGotoLogEvent : PlayerCommonLogData
{
	public int i_task_type;

	public int i_goto_id;

	public override string event_id { get; set; } = "2006";
}
