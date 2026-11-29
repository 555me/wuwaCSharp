namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public interface IRoverlikeRogueLevelLineData
{
	ERoverlikeRoadLayerType LayerType { get; set; }

	bool IsCurrent { get; set; }

	bool IsPassed { get; set; }

	bool ShowCurrent { get; set; }
}
