public class BabelTowerRankChangeEvent : PlayerCommonLogData
{
	public int i_best_star;

	public int i_current_star;

	public int i_target_star;

	public int i_dungeon_id;

	public string s_trace_id = "";

	public string s_battle_id = "";

	public int i_old_exp;

	public int i_new_exp;

	public int i_old_level;

	public int i_new_level;

	public override string event_id { get; set; } = "1931";
}
