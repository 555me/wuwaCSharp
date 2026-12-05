public class StartSdkPayEvent : PlayerCommonLogData
{
	public string s_sdk_pay_order = "";

	public string s_sdk_callback_url = "";

	public override string event_id { get; set; } = "1040";
}
