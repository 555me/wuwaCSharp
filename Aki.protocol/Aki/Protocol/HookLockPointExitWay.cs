using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum HookLockPointExitWay
{
	[OriginalName("Midway")]
	Midway,
	[OriginalName("Endpoint")]
	Endpoint
}
