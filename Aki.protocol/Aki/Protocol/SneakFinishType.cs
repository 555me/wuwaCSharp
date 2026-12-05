using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SneakFinishType
{
	[OriginalName("SneakSuccess")]
	SneakSuccess,
	[OriginalName("SneakFail")]
	SneakFail
}
