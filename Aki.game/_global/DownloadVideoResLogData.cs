public class DownloadVideoResLogData : CommonLogData
{
	public int i_task_id;

	public bool b_if_storage_alert;

	public int i_peak_speed;

	public int i_download_time;

	public int i_download_status;

	public int i_role_id;

	public int i_resource_type;

	public double i_resource_size;

	public override string event_id { get; set; } = "1701";
}
