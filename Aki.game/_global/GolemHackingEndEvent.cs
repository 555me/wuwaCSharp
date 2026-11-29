using System.Collections.Generic;

public class GolemHackingEndEvent : PlayerCommonLogData
{
	public int i_id;

	public int i_first_pass;

	public int i_result;

	public int i_pass_time;

	public int i_total_duration;

	public string s_trace_id = "";

	public List<int>? o_path;

	public int i_count;

	public int i_recount;

	public int i_false_count;

	public override string event_id { get; set; } = "1922";
}
