using System.Collections.Generic;

public class FightPhotoDurationLogEvent : PlayerCommonLogData
{
	public int i_total_duration;

	public int i_add_time;

	public List<int> o_team_character = new List<int>();

	public List<FightPhotoTeamSkinData> o_team_suit = new List<FightPhotoTeamSkinData>();

	public int i_result;

	public int i_inst_id;

	public int i_inst_diff;

	public string s_trace_id = "";

	public override string event_id { get; set; } = "1932";
}
