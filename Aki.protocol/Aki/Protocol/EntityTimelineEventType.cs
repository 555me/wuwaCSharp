using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EntityTimelineEventType
{
	[OriginalName("LeftIn")]
	LeftIn,
	[OriginalName("LeftOut")]
	LeftOut,
	[OriginalName("RightIn")]
	RightIn,
	[OriginalName("RightOut")]
	RightOut
}
