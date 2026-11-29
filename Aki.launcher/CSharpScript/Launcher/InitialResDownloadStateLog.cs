namespace CSharpScript.Launcher;

public class InitialResDownloadStateLog : HotPatchLogData
{
	public int i_download_type;

	public int i_download_time;

	public int i_download_status;

	public string s_trace_id = "";

	public int i_type;

	public int i_remaining_space;

	public int i_required_space;

	public int i_download_pkg;

	public int i_recommand_pkg;

	public int i_storage_bef;

	public InitialResDownloadStateLog(int downloadType, int downloadTime, int downloadStatus, string uniqueId, string traceId, int chooseByUser, int remainingSpace, int requiredSpace, string? playerId = null)
		: base("1700", uniqueId, playerId)
	{
		i_download_type = downloadType;
		i_download_time = downloadTime;
		i_download_status = downloadStatus;
		s_trace_id = traceId;
		i_type = chooseByUser;
		i_remaining_space = remainingSpace;
		i_required_space = requiredSpace;
	}
}
