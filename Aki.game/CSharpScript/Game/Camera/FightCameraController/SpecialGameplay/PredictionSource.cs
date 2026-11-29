namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class PredictionSource
{
	public EntityHandle Handle;

	public EPredictionSourceType Type;

	public bool Captured;

	public readonly Vector Position = Vector.Create();

	public readonly Vector FocusOffset = Vector.Create();

	public double BaseWeight;
}
