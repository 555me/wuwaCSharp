public class MatchThreeLevelEnterLogData : PlayerCommonLogData
{
	public int i_activity_id;

	public int i_activity_type;

	public int i_level_id;

	public int i_inst_diff;

	public string s_trace_id = "";

	public int i_role_id;

	public int i_i_first_pass;

	public override string event_id { get; set; } = "1942";
}
