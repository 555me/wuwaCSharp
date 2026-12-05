public class FailSdkPayEvent : PlayerCommonLogData
{
	public string s_sdk_pay_order = "";

	public string s_reason = "";

	public override string event_id { get; set; } = "1042";
}
