using System.Collections.Generic;

public class ExploreToolUseLogData : PlayerCommonLogData
{
	public string i_tool_id = "";

	public List<IUnitLogData> o_report = new List<IUnitLogData>();

	public override string event_id { get; set; } = "1026";
}
