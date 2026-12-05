using UnrealEngine;

namespace CSharpScript.Game.Module.VehicleStream;

public interface IDistanceAndRoadway
{
	float Distance { get; set; }

	UKuroRoadway? Roadway { get; set; }
}
