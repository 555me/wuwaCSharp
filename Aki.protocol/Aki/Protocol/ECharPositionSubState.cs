using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ECharPositionSubState
{
	[OriginalName("None")]
	None,
	[OriginalName("WaterSurface")]
	WaterSurface,
	[OriginalName("WalkOnAir")]
	WalkOnAir,
	[OriginalName("FloatingOnAir")]
	FloatingOnAir,
	[OriginalName("FloatingOnGround")]
	FloatingOnGround
}
