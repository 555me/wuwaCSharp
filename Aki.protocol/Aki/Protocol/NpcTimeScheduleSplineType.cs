using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum NpcTimeScheduleSplineType
{
	[OriginalName("PathSpline")]
	PathSpline,
	[OriginalName("AiSpline")]
	AiSpline
}
