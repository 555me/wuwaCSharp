public class TriggerBuffDamageRecord : PlayerCommonLogData
{
	public string i_area_id = "";

	public string s_buff_id = "";

	public string f_time = "";

	public string f_player_pos_x = "";

	public string f_player_pos_y = "";

	public string f_player_pos_z = "";

	public string i_damage = "";

	public override string event_id { get; set; } = "6";
}
