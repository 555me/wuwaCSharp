public class GolemHackingStartEvent : PlayerCommonLogData
{
	public int i_id;

	public int i_type;

	public int i_first_pass;

	public string s_trace_id = "";

	public override string event_id { get; set; } = "1921";
}
