public class RecallDownLoadDialogLogEvent : CommonLogData
{
	public int i_recall_id;

	public bool b_if_storage_alert;

	public int i_required_space;

	public int i_remaining_space;

	public string s_trace_id = "";

	public override string event_id { get; set; } = "1716";
}
