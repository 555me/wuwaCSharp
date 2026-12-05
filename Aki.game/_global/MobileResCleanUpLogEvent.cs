using System.Collections.Generic;

public class MobileResCleanUpLogEvent : CommonLogData
{
	public int i_required_space;

	public List<MobileResCleanUpLogEventContentData> o_content = new List<MobileResCleanUpLogEventContentData>();

	public int i_type;

	public string s_trace_id = "";

	public string unique_id = "";

	public string player_id = "";

	public override string event_id { get; set; } = "1713";
}
