using System.Collections.Generic;

public class DropCatchGameplayEndReport : PlayerCommonLogData
{
	public int i_activity_id;

	public int i_inst_id;

	public int i_first_pass;

	public string s_trace_id = "";

	public int i_result;

	public int i_reason;

	public int i_get_score;

	public int i_skill_times;

	public int i_cost_time;

	public int i_add_time;

	public List<int>? o_item_report;

	public override string event_id { get; set; } = "1849";
}
