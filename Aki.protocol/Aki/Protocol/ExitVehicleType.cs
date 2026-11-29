using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ExitVehicleType
{
	[OriginalName("ExitVehicleTypeLaunch")]
	Launch,
	[OriginalName("ExitVehicleTypeNormal")]
	Normal,
	[OriginalName("ExitVehicleTypeDelayShow")]
	DelayShow,
	[OriginalName("ExitVehicleTypeSeatStandUp")]
	SeatStandUp,
	[OriginalName("ExitVehicleTypeAllRole")]
	AllRole
}
