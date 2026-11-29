public class DeathRecord : PlayerCommonLogData
{
	public int i_area_id;

	public int i_area_level;

	public float f_x;

	public float f_y;

	public float f_z;

	public int i_death_role_id;

	public int i_death_reason;

	public override string event_id { get; set; } = "102706";
}
