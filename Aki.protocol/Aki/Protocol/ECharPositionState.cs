using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ECharPositionState
{
	[OriginalName("Ground")]
	Ground,
	[OriginalName("Climb")]
	Climb,
	[OriginalName("Air")]
	Air,
	[OriginalName("Water")]
	Water,
	[OriginalName("Ski")]
	Ski,
	[OriginalName("Ride")]
	Ride,
	[OriginalName("RailSlide")]
	RailSlide,
	[OriginalName("Floating")]
	Floating,
	[OriginalName("MechAllTerrain")]
	MechAllTerrain,
	[OriginalName("FlowerAllTerrain")]
	FlowerAllTerrain,
	[OriginalName("BudClimbing")]
	BudClimbing
}
