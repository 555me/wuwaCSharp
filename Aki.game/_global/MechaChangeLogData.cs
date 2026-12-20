public class MechaChangeLogData : PlayerCommonLogData
{
	public int i_model_id;

	public float f_pos_x;

	public float f_pos_y;

	public float f_pos_z;

	public int i_operation_type;

	public override string event_id { get; set; } = "1870";
}
