public class InitialMobileResCleanUpViewLogEvent : CommonLogData
{
	public int i_remaining_space;

	public int i_type;

	public string s_trace_id = "";

	public string unique_id = "";

	public string player_id = "";

	public override string event_id { get; set; } = "1712";
}
