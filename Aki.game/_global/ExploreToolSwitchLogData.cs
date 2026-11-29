using System.Collections.Generic;

public class ExploreToolSwitchLogData : PlayerCommonLogData
{
	public int i_explore_tool_id;

	public List<List<int>> o_authorization = new List<List<int>>();

	public List<ExploreToolAuthorizationLogData> o_new_authorization = new List<ExploreToolAuthorizationLogData>();

	public override string event_id { get; set; } = "1011";
}
