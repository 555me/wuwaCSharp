namespace CSharpScript.Game.LevelGamePlay.FindSunSprite.Performance.SunSpiritMove;

public class SunSpiritMoveParams : ISunSpiritMoveParams
{
	public EntityHandle MoveTarget { get; set; }

	public ESunSpiritMovePerformType PerformType { get; set; }

	public Vector TargetLocation { get; set; }

	public Rotator TargetRotator { get; set; }

	public bool? SuccessPerform { get; set; }
}
