public class MonsterSkillReportLog : PlayerCommonLogData
{
	public string s_battle_id = "";

	public int i_monster_id;

	public int i_monster_level;

	public string s_pb_model_config_id = "";

	public string s_reports = "";

	public override string event_id { get; set; } = "102803";

	public MonsterSkillReportLog(int monsterId, string pbModelConfigId)
	{
		i_monster_id = monsterId;
		s_pb_model_config_id = pbModelConfigId;
	}
}
