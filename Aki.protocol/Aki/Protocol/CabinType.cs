using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum CabinType
{
	[OriginalName("ShipCabin")]
	ShipCabin,
	[OriginalName("TempCabin")]
	TempCabin,
	[OriginalName("NetCabin")]
	NetCabin,
	[OriginalName("Cage")]
	Cage,
	[OriginalName("HandIn")]
	HandIn
}
