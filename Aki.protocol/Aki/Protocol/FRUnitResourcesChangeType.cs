using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FRUnitResourcesChangeType
{
	[OriginalName("UnitBaseSalary")]
	UnitBaseSalary,
	[OriginalName("UnitCoin")]
	UnitCoin,
	[OriginalName("UnitDiamond")]
	UnitDiamond
}
