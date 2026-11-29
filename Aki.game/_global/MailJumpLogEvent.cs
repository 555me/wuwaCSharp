public class MailJumpLogEvent : PlayerCommonLogData
{
	public string s_mail_id = "";

	public int i_level;

	public long l_received_time;

	public int i_reason;

	public long l_take_time;

	public override string event_id { get; set; } = "1934";
}
