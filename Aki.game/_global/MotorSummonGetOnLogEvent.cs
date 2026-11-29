public class MotorSummonGetOnLogEvent : PlayerCommonLogData
{
	public float pos_x;

	public float pos_y;

	public float pos_z;

	public int operation_type;

	public override string event_id { get; set; } = "2003";
}
