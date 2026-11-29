public class AiAreaMemberData
{
	public int AreaIndex = -1;

	public bool InZone;

	public float AngleCenter;

	public float MaxAngleOffset;

	public float DistanceCenter;

	public float MaxDistanceOffset;

	public float NextUpdateCenterTime;

	public Vector CachedTargetLocation = Vector.Create();

	public float CachedControllerYaw;

	public bool IsAttacker;

	public bool HasAttack;

	public double NextScheduleTimeNoAttack;

	public double NextScheduleTimeAttack;

	public double NextScheduleTimeOut;

	public double? NextScheduleTimeBeAttack;

	public AiScheduleGroup Group { get; }

	public AiAreaMemberData(AiScheduleGroup group)
	{
		Group = group;
	}
}
