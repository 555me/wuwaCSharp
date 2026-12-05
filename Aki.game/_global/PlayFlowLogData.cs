public class PlayFlowLogData : PlayerCommonLogData
{
	public int i_bubble_type;

	public string s_flow_file = "";

	public int i_flow_id;

	public int i_flow_status_id;

	public int i_config_id;

	public int i_area_id;

	public int i_father_area_id;

	public float f_pos_x;

	public float f_pos_y;

	public float f_pos_z;

	public override string event_id { get; set; } = "1010";
}
