public class CapabilityDebugActiveSpan : ICapabilityDebugActiveSpan
{
	public required string CapabilityId { get; set; }

	public required string GameObjectId { get; set; }

	public required string ClassName { get; set; }

	public required double StartTime { get; set; }

	public required double EndTime { get; set; }
}
