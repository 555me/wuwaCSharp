using System.Collections.Generic;

public class MatchThreeLevelSettleLogData : PlayerCommonLogData
{
	public int i_activity_id;

	public int i_activity_type;

	public int i_level_id;

	public int i_inst_diff;

	public string s_trace_id = "";

	public int i_role_id;

	public int i_result;

	public int i_reason;

	public int i_score;

	public int i_score_limit;

	public int i_round;

	public int i_count;

	public int i_first_pass;

	public int i_cost_time;

	public string s_tag = "";

	public List<MatchThreeTargetDetailData> o_target_detail = new List<MatchThreeTargetDetailData>();

	public override string event_id { get; set; } = "1943";
}
