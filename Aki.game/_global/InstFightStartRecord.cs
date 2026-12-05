public class InstFightStartRecord : PlayerCommonLogData
{
	public int i_inst_id;

	public string s_fight_id = "";

	public string s_fight_roles = "";

	public double i_start_time;

	public int i_area_index;

	public override string event_id { get; set; } = "102800";

	public void Clear()
	{
		i_start_time = 0.0;
		i_area_index = 0;
	}
}
