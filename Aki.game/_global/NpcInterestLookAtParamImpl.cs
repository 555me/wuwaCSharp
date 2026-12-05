public class NpcInterestLookAtParamImpl : INpcInterestLookAtParam
{
	public int TargetPbDataId { get; set; }

	public Vector TargetPosition { get; set; }

	public float MaxAngle { get; set; }

	public float MaxDistance { get; set; }
}
