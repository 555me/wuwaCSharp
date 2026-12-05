using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RoleTowerFloorType
{
	[OriginalName("RoleTowerFloorTypeNormal")]
	Normal,
	[OriginalName("RoleTowerFloorTypeVerify")]
	Verify
}
