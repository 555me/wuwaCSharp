public interface INpcInterestLookAtParam
{
	int TargetPbDataId { get; set; }

	Vector TargetPosition { get; set; }

	float MaxAngle { get; set; }

	float MaxDistance { get; set; }
}
