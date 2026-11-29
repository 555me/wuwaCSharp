public class OnClickGachaOperationLogEvent : PlayerCommonLogData
{
	public int i_gacha_id;

	public int i_operation_type;

	public override string event_id { get; set; } = "1823";
}
