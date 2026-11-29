public class PreDownloadDownloadNoSpaceBeforeStartRecord : PlayerCommonLogData
{
	public int i_required_space;

	public override string event_id { get; set; } = "1708";

	public PreDownloadDownloadNoSpaceBeforeStartRecord(long space)
	{
		i_required_space = (int)space;
	}
}
