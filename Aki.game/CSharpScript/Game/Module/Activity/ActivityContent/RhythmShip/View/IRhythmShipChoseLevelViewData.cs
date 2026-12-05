namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public interface IRhythmShipChoseLevelViewData
{
	ERhythmShipPlanetType OpenShowType { get; set; }

	int? PlanetId { get; set; }

	int? LevelId { get; set; }

	int? SubLevelId { get; set; }
}
