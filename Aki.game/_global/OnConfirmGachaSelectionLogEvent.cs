public class OnConfirmGachaSelectionLogEvent : PlayerCommonLogData
{
	public int i_type;

	public int i_roleid_id;

	public int i_time_left;

	public override string event_id { get; set; } = "1855";
}
