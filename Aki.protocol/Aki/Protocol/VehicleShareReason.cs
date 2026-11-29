using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum VehicleShareReason
{
	[OriginalName("VehicleShareReason_ClientRequest")]
	ClientRequest,
	[OriginalName("VehicleShareReason_ChangeFormation")]
	ChangeFormation,
	[OriginalName("VehicleShareReason_GetOff")]
	GetOff,
	[OriginalName("VehicleShareReason_RebackScene")]
	RebackScene,
	[OriginalName("VehicleShareReason_CharacterDie")]
	CharacterDie,
	[OriginalName("VehicleShareReason_Command")]
	Command
}
