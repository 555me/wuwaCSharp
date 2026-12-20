public class DartsGameFinishLogData : PlayerCommonLogData
{
	private const string EVENT_ID = "2120";

	public int i_challenge_id;

	public string s_inst_unique_id = string.Empty;

	public int i_result;

	public int i_round;

	public int i_role_hp;

	public int i_enemy_hp;

	public override string event_id { get; set; } = "2120";
}
