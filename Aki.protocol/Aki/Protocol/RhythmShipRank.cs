using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RhythmShipRank
{
	[OriginalName("Undefined")]
	Undefined,
	[OriginalName("SSS")]
	Sss,
	[OriginalName("SS")]
	Ss,
	[OriginalName("S")]
	S,
	[OriginalName("A")]
	A,
	[OriginalName("B")]
	B
}
