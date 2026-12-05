namespace CSharpScript.Launcher;

public class ResDownloadDeviceStorageState : HotPatchLogData
{
	public int i_download_type;

	public bool b_if_storage_alert;

	public int i_required_space;

	public int i_remaining_space;

	public string s_trace_id = "";

	public int i_type;

	public ResDownloadDeviceStorageState(int downloadType, bool ifStorageAlert, int requiredSpace, int remainingSpace, string uniqueId, string traceId, int chooseByUser, string? playerId = null)
		: base("1702", uniqueId, playerId)
	{
		i_download_type = downloadType;
		b_if_storage_alert = ifStorageAlert;
		if (ifStorageAlert)
		{
			i_required_space = requiredSpace;
			i_remaining_space = remainingSpace;
		}
		else
		{
			i_required_space = 0;
			i_remaining_space = 0;
		}
		s_trace_id = traceId;
		i_type = chooseByUser;
	}
}
