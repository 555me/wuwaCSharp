public class OnClickShortMessageLogEvent : PlayerCommonLogData
{
	public int i_id;

	public int i_type;

	public int i_role_id;

	public long l_received_time;

	public int i_config_id;

	public override string event_id { get; set; } = "1860";
}
