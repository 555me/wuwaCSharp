using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ControlType
{
	[OriginalName("Unknown")]
	Unknown,
	[OriginalName("TemporaryTeleportCtrl")]
	TemporaryTeleportCtrl
}
