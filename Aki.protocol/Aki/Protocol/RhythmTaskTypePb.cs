using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RhythmTaskTypePb
{
	[OriginalName("Resident")]
	Resident,
	[OriginalName("Limit")]
	Limit
}
