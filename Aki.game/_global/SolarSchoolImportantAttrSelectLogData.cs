using System.Collections.Generic;

public class SolarSchoolImportantAttrSelectLogData : SolarSchoolLogData
{
	public int i_activity_type;

	public List<int> o_option_ids = new List<int>();

	public override string event_id { get; set; } = "2103";
}
