namespace CSharpScript.Game.NewWorld.SceneItem.RefCompController;

public readonly struct ClampStepResult(float? step, float nextAccumulated)
{
	public float? Step { get; } = step;

	public float NextAccumulated { get; } = nextAccumulated;
}
