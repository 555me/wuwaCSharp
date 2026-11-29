public class PreDownloadDownloadModeSuccessRecord : PlayerCommonLogData
{
	public int i_download_mode;

	public override string event_id { get; set; } = "1057";

	public PreDownloadDownloadModeSuccessRecord(int Id)
	{
		i_download_mode = Id;
	}
}
