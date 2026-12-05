public class CustomServiceLogEvent : PlayerCommonLogData
{
	public string s_trace_id = "";

	public int log_status;

	public override string event_id { get; set; } = "1810";
}
