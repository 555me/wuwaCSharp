using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EPlayerTeleportState
{
	[OriginalName("Default")]
	Default,
	[OriginalName("Teleporting")]
	Teleporting,
	[OriginalName("TeleportTimeOut")]
	TeleportTimeOut
}
