using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FRUnitOperate
{
	[OriginalName("UnitOpAdd")]
	UnitOpAdd,
	[OriginalName("UnitOpRemove")]
	UnitOpRemove,
	[OriginalName("UnitOpUpdate")]
	UnitOpUpdate,
	[OriginalName("UnitReplace")]
	UnitReplace
}
