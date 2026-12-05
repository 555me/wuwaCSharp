public class FollowShooterUseLogData : UnitLogData
{
	public int i_father_area_id;

	public int i_area_id;

	public double f_pos_x;

	public double f_pos_y;

	public double f_pos_z;

	public int i_has_target;

	public override string event_id { get; set; } = "1025";
}
