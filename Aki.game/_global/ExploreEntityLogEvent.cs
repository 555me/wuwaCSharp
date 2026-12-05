public class ExploreEntityLogEvent : PlayerCommonLogData
{
	public int i_config_id;

	public int i_type;

	public int interaction;

	public int i_status;

	public int i_result;

	public float f_pos_x;

	public float f_pos_y;

	public float f_pos_z;

	public int i_area_id;

	public int i_father_area_id;

	public override string event_id { get; set; } = "1172";
}
