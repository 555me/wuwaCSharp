public class NewTowerMedalShareEvent : PlayerCommonLogData
{
	public int i_season_id;

	public string s_item_id = "";

	public override string event_id { get; set; } = "1072";
}
