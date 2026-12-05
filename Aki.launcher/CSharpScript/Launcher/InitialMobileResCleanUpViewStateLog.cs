namespace CSharpScript.Launcher;

public class InitialMobileResCleanUpViewStateLog : HotPatchLogData
{
	public int i_remaining_space;

	public int i_type;

	public string s_trace_id = "";

	public InitialMobileResCleanUpViewStateLog(int canCleanUpSpace, string uniqueId, string traceId, int chooseByUser, string? playerId = null)
		: base("1712", uniqueId, playerId)
	{
		i_remaining_space = canCleanUpSpace;
		s_trace_id = traceId;
		i_type = chooseByUser;
	}
}
