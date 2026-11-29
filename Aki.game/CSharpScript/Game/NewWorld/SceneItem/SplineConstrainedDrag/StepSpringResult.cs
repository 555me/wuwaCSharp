namespace CSharpScript.Game.NewWorld.SceneItem.SplineConstrainedDrag;

public class StepSpringResult : IStepSpringResult
{
	public required float NewPosition { get; set; }

	public required float NewVelocity { get; set; }

	public required bool Converged { get; set; }
}
