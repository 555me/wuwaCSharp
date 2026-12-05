using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum NodeBreakMoment
{
	[OriginalName("Null")]
	Null,
	[OriginalName("Before")]
	Before,
	[OriginalName("After")]
	After
}
