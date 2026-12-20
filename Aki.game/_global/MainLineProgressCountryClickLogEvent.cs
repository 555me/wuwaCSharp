public class MainLineProgressCountryClickLogEvent : PlayerCommonLogData
{
	public int i_country_id;

	public int i_country_progress;

	public string s_trace_id = "";

	public override string event_id { get; set; } = "1947";
}
