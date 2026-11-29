using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum LinkageCheckInType
{
	[OriginalName("NormalCheckIn")]
	NormalCheckIn,
	[OriginalName("KeepCheckIn")]
	KeepCheckIn
}
