public class GuessJokerExitSaveReport : PlayerCommonLogData
{
	public int i_level_id;

	public string s_trace_id = "";

	public int i_turn_id;

	public int i_role_hp;

	public int i_enemy_hp;

	public override string event_id { get; set; } = "1837";
}
