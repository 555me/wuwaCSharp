public class PreDownloadDownloadModeSwitchRecord : PlayerCommonLogData
{
	public int i_download_mode;

	public override string event_id { get; set; } = "1055";

	public PreDownloadDownloadModeSwitchRecord(int Id)
	{
		i_download_mode = Id;
	}
}
