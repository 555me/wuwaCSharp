public class ChronicleBranchQuestClickLogEvent : PlayerCommonLogData
{
	public int i_country_id;

	public int i_mission_type;

	public string s_mission_name = "";

	public int i_mission_id;

	public int i_mission_status;

	public override string event_id { get; set; } = "2112";
}
