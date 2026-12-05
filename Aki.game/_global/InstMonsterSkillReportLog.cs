public class InstMonsterSkillReportLog : MonsterSkillReportLog
{
	public int i_inst_id;

	public string s_fight_id = "";

	public override string event_id { get; set; } = "102808";

	public InstMonsterSkillReportLog(int monsterId, string pbModelConfigId, int inst_id, string fight_id)
		: base(monsterId, pbModelConfigId)
	{
		i_inst_id = inst_id;
		s_fight_id = fight_id;
	}
}
