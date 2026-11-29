public class SubPackageClearSpaceLogEvent : CommonLogData
{
	public int i_task_id;

	public bool b_if_storage_alert;

	public int i_required_space;

	public override string event_id { get; set; } = "1710";
}
