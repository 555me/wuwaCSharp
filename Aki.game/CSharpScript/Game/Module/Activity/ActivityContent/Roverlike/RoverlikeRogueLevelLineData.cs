namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRogueLevelLineData : IRoverlikeRogueLevelLineData
{
	public ERoverlikeRoadLayerType LayerType { get; set; } = ERoverlikeRoadLayerType.Normal;

	public bool IsCurrent { get; set; }

	public bool IsPassed { get; set; }

	public bool ShowCurrent { get; set; }
}
