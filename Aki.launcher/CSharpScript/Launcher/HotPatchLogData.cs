namespace CSharpScript.Launcher;

public class HotPatchLogData
{
	public string event_id = "";

	public string unique_id = "";

	public string player_id = "";

	public HotPatchLogData(string eventId, string? uniqueId = null, string? playerId = null)
	{
		event_id = eventId;
		unique_id = uniqueId ?? "";
		player_id = playerId ?? "";
	}

	public void Report()
	{
		HotPatchLogReport.Instance.ReportHotPatchLog(this);
	}
}
