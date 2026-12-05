using System.Collections.Generic;

public class OnClickActivityCategorytab : PlayerCommonLogData
{
	public int i_type;

	public List<ActivityLogReportInfo> o_content = new List<ActivityLogReportInfo>();

	public override string event_id { get; set; } = "1818";
}
