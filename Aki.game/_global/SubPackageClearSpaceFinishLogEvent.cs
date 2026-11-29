public class SubPackageClearSpaceFinishLogEvent : CommonLogData
{
	public int i_task_id;

	public int i_required_space;

	public int i_remaining_space;

	public bool b_if_storage_alert;

	public override string event_id { get; set; } = "1711";
}
