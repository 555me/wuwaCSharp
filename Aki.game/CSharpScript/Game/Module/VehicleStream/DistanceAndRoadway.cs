using UnrealEngine;

namespace CSharpScript.Game.Module.VehicleStream;

public class DistanceAndRoadway : IDistanceAndRoadway
{
	public required float Distance { get; set; }

	public required UKuroRoadway? Roadway { get; set; }
}
