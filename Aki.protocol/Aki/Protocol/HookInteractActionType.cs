using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum HookInteractActionType
{
	[OriginalName("Hooked")]
	Hooked,
	[OriginalName("ExitMidway")]
	ExitMidway,
	[OriginalName("ExitEndpoint")]
	ExitEndpoint
}
