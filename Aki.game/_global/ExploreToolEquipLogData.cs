using System.Collections.Generic;

public class ExploreToolEquipLogData : PlayerCommonLogData
{
	public int i_explore_tool_id;

	public List<List<int>> o_authorization = new List<List<int>>();

	public List<ExploreToolAuthorizationLogData> o_new_authorization = new List<ExploreToolAuthorizationLogData>();

	public int i_item_id;

	public int i_operation;

	public int i_roulette_id;

	public override string event_id { get; set; } = "1018";
}
