public class DartsGameStartLogData : PlayerCommonLogData
{
	private const string EVENT_ID = "2118";

	public int i_challenge_id;

	public int i_role_id;

	public int i_type;

	public string s_inst_unique_id = string.Empty;

	public override string event_id { get; set; } = "2118";
}
