public class TetrisRoundLogEvent : PlayerCommonLogData
{
	public int i_activity_id;

	public int i_inst_id;

	public int i_type;

	public int i_first_pass;

	public string s_trace_id = "";

	public int i_if_back;

	public int i_inst_diff;

	public int i_round;

	public int i_result;

	public int i_display_mode;

	public int i_get_score;

	public int if_con_combo;

	public int i_combo_max;

	public string o_reward_items_new = "";

	public string i_first_tab = "";

	public int i_count;

	public int i_cost_time;

	public string o_line_start1 = "";

	public string o_line_start2 = "";

	public string o_line_start3 = "";

	public string o_line_start4 = "";

	public string o_line_start5 = "";

	public string o_line_start6 = "";

	public string o_line_start7 = "";

	public string o_line_start8 = "";

	public string o_line_end1 = "";

	public string o_line_end2 = "";

	public string o_line_end3 = "";

	public string o_line_end4 = "";

	public string o_line_end5 = "";

	public string o_line_end6 = "";

	public string o_line_end7 = "";

	public string o_line_end8 = "";

	public int i_rotate_count1;

	public int i_rotate_count2;

	public int i_rotate_count3;

	public int i_rotate_count4;

	public int i_explosion_count;

	public override string event_id { get; set; } = "1915";
}
