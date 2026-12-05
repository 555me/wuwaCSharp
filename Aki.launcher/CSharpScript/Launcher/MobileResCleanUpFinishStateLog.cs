namespace CSharpScript.Launcher;

public class MobileResCleanUpFinishStateLog : HotPatchLogData
{
	public string s_trace_id = "";

	public MobileResCleanUpFinishStateLog(string uniqueId, string traceId, string? playerId = null)
		: base("1714", uniqueId, playerId)
	{
		s_trace_id = traceId;
	}
}
