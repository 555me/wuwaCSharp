namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

public class GearTrapMoveStep : IGearTrapMoveStep
{
	public required Vector Direction { get; init; }

	public required Vector TargetCoordinate { get; init; }
}
