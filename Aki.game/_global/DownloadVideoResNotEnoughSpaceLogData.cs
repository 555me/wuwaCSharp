public class DownloadVideoResNotEnoughSpaceLogData : CommonLogData
{
	public int i_popup_type;

	public bool b_if_storage_alert;

	public int i_required_space;

	public int i_remaining_space;

	public override string event_id { get; set; } = "1702";
}
