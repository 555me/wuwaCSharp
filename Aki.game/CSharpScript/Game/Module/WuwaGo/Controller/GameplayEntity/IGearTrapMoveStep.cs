namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

public interface IGearTrapMoveStep
{
	Vector Direction { get; }

	Vector TargetCoordinate { get; }
}
