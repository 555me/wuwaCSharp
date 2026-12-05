public class PreDownloadEntranceRecord : PlayerCommonLogData
{
	public int i_entrance_id;

	public override string event_id { get; set; } = "1054";

	public PreDownloadEntranceRecord(int entranceId)
	{
		i_entrance_id = entranceId;
	}
}
