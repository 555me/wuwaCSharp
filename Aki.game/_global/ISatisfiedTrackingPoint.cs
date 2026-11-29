public interface ISatisfiedTrackingPoint
{
	Vector Position { get; set; }

	bool IsOptional { get; set; }

	string Id { get; set; }
}
