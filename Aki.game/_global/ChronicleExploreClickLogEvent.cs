public class ChronicleExploreClickLogEvent : PlayerCommonLogData
{
	public int i_area_id;

	public int i_explore_type;

	public override string event_id { get; set; } = "2109";
}
