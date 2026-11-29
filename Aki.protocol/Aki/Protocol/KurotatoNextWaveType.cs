using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum KurotatoNextWaveType
{
	[OriginalName("KurotatoNextWaveTypeDefault")]
	Default,
	[OriginalName("KurotatoNextWaveTypeSpecial")]
	Special,
	[OriginalName("KurotatoNextWaveTypeInfinite")]
	Infinite
}
