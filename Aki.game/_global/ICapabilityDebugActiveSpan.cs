public interface ICapabilityDebugActiveSpan
{
	string CapabilityId { get; set; }

	string GameObjectId { get; set; }

	string ClassName { get; set; }

	double StartTime { get; set; }

	double EndTime { get; set; }
}
