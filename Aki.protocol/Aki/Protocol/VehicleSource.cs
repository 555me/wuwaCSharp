using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum VehicleSource
{
	[OriginalName("VehicleSourceNone")]
	None,
	[OriginalName("VehicleSourceFishingShip")]
	FishingShip,
	[OriginalName("VehicleSourceGongduolaSummon")]
	GongduolaSummon
}
