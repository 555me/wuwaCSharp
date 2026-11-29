public class MotorDriftLogEvent : PlayerCommonLogData
{
	public float i_drift_distance;

	public float i_drift_time;

	public override string event_id { get; set; } = "2002";
}
