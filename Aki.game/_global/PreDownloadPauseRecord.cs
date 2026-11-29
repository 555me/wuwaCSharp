public class PreDownloadPauseRecord : PlayerCommonLogData
{
	public int i_pause_reason;

	public override string event_id { get; set; } = "1056";

	public PreDownloadPauseRecord(int Id)
	{
		i_pause_reason = Id;
	}
}
