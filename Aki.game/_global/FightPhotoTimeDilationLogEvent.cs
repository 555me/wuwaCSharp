public class FightPhotoTimeDilationLogEvent : PlayerCommonLogData
{
	public int inst_id;

	public int inst_diff;

	public string trace_id = "";

	public override string event_id { get; set; } = "1804";
}
