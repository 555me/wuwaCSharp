using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.VehicleStream;

[EnumExtensions]
public enum EMoveCheckResult
{
	None,
	TraceBlock,
	CheckPlayerBlock,
	SameRoadwayVehicleBlock,
	NextRoadwayVehicleBlock,
	Intersection,
	CrossPlayer,
	CrossSameRoadwayVehicle,
	CrossNextRoadwayVehicle,
	HeadOverRoadOnWaitIntersection
}
