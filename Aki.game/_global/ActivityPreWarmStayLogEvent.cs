public class ActivityPreWarmStayLogEvent : PlayerCommonLogData
{
	public int i_activity_id;

	public int i_chapter_id;

	public double i_cost_time;

	public override string event_id { get; set; } = "1812";
}
