using System.Collections.Generic;

public class DrinksGameplayResultLogEvent : PlayerCommonLogData
{
	public int i_activity_id;

	public int i_role_id;

	public int i_inst_id;

	public int i_first_pass;

	public int i_result;

	public int i_first_tab;

	public int i_first_count;

	public int i_second_tab;

	public int i_second_count;

	public int i_third_tab = -1;

	public int i_fourth_tab = -1;

	public int i_fifth_tab = -1;

	public int i_cost_time;

	public int i_require_id;

	public List<int> o_score_buff = new List<int>();

	public string s_trace_id = "";

	public override string event_id { get; set; } = "1834";
}
