using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.VehicleStream;

[EnumExtensions]
public enum EObstructionCheckResult
{
	None,
	TraceBlock,
	CheckPlayerBlock,
	SameRoadwayVehicleBlock,
	NextRoadwayVehicleBlock
}
