public class RawTimeScheduleConfigData
{
	public int Id { get; set; }

	public string TimeScheduleTag { get; set; } = "";

	public string StartTime { get; set; } = "";

	public float[] Position { get; set; }

	public float[] Rotation { get; set; }

	public int BehaviorTree { get; set; }

	public string SplineEntityUid { get; set; } = "";

	public string CommonBtOverride { get; set; } = "";
}
