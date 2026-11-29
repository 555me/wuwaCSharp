public class NewPlayerAdventureJumpLogEvent : PlayerCommonLogData
{
	public int i_roleid_id;

	public int i_inst_type;

	public int i_inst_id;

	public int i_time_left;

	public override string event_id { get; set; } = "2004";
}
