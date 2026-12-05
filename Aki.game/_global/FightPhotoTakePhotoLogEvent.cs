public class FightPhotoTakePhotoLogEvent : PlayerCommonLogData
{
	public int inst_id;

	public int inst_diff;

	public string trace_id = "";

	public int filter_id;

	public int photo_num;

	public int photo_status;

	public override string event_id { get; set; } = "1803";
}
