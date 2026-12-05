using System.Collections.Generic;

public class SolarSchoolStageSettleLogData : SolarSchoolLogData
{
	public int i_activity_type;

	public int i_type;

	public string s_tag = "";

	public string s_roles = "";

	public SolarSchoolAttrInfoLogData o_attr_info = new SolarSchoolAttrInfoLogData();

	public int i_count;

	public List<SolarSchoolExamResultLogData> o_exam_result = new List<SolarSchoolExamResultLogData>();

	public override string event_id { get; set; } = "2104";
}
