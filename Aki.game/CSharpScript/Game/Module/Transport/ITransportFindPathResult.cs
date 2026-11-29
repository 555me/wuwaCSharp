using UnrealEngine;

namespace CSharpScript.Game.Module.Transport;

public interface ITransportFindPathResult
{
	FVectorDouble RoadStartPoint { get; set; }

	FVectorDouble RoadEndPoint { get; set; }

	TArray<UKuroRoadway> Roadways { get; set; }

	UAutopilotRoute? AutopilotRoute { get; set; }

	double? RouteLength { get; set; }
}
