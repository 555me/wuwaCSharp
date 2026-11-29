namespace CSharpScript.Game.Module.AdventureGuide;

public interface IDetectingObj
{
	int Id { get; set; }

	long RefreshTime { get; set; }

	int MapId { get; set; }

	float PositionX { get; set; }

	float PositionY { get; set; }

	float PositionZ { get; set; }
}
