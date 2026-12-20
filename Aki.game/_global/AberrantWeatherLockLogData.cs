public class AberrantWeatherLockLogData : PlayerCommonLogData
{
	private const string EVENT_ID = "2121";

	public int i_season_id;

	public int i_type;

	public int i_area_id;

	public int i_father_area_id;

	public int i_change;

	public override string event_id { get; set; } = "2121";
}
