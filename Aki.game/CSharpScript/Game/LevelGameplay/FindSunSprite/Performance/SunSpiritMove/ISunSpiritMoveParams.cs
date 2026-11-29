namespace CSharpScript.Game.LevelGamePlay.FindSunSprite.Performance.SunSpiritMove;

public interface ISunSpiritMoveParams
{
	EntityHandle MoveTarget { get; set; }

	ESunSpiritMovePerformType PerformType { get; set; }

	Vector TargetLocation { get; set; }

	Rotator TargetRotator { get; set; }

	bool? SuccessPerform { get; set; }
}
