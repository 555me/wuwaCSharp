public class RoleSkillReportLog : PlayerCommonLogData
{
	public string s_battle_id = "";

	public int i_role_id;

	public int i_role_level;

	public int i_role_quality;

	public string s_reports = "";

	public override string event_id { get; set; } = "102702";
}
