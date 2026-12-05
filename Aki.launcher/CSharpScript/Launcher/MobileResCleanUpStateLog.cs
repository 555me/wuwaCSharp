using System.Collections.Generic;

namespace CSharpScript.Launcher;

public class MobileResCleanUpStateLog : HotPatchLogData
{
	public int i_required_space;

	public List<MobileResCleanUpStateLogContentData> o_content = new List<MobileResCleanUpStateLogContentData>();

	public int i_type;

	public string s_trace_id = "";

	public MobileResCleanUpStateLog(int cleanUpSpace, string uniqueId, string traceId, List<MobileResCleanUpStateLogContentData> content, int type, string? playerId = null)
		: base("1713", uniqueId, playerId)
	{
		i_required_space = cleanUpSpace;
		s_trace_id = traceId;
		o_content = content;
		i_type = type;
	}
}
