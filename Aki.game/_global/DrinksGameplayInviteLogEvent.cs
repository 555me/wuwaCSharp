public class DrinksGameplayInviteLogEvent : PlayerCommonLogData
{
	public int i_activity_id;

	public int i_role_id;

	public int i_inst_id;

	public int i_first_pass;

	public string s_trace_id = "";

	public override string event_id { get; set; } = "1833";
}
