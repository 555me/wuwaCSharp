public class SubPackageDownLoadLogEvent : CommonLogData
{
	public string s_suit_name = "";

	public bool b_if_storage_alert;

	public int i_peak_speed;

	public int i_download_time;

	public int i_download_status;

	public int i_resource_type;

	public int i_resource_size;

	public int i_state;

	public int i_role_id;

	public override string event_id { get; set; } = "1706";
}
