using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EnableFunctionType
{
	[OriginalName("Invalid")]
	Invalid,
	[OriginalName("TeleportDungeon")]
	TeleportDungeon,
	[OriginalName("MotorRadioUi")]
	MotorRadioUi,
	[OriginalName("IInteractiveItems")]
	IinteractiveItems
}
