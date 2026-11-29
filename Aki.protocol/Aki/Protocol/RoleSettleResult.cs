using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RoleSettleResult
{
	[OriginalName("Bad")]
	Bad,
	[OriginalName("Normal")]
	Normal,
	[OriginalName("Good")]
	Good
}
