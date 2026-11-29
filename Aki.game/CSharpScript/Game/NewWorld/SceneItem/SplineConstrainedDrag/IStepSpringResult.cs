namespace CSharpScript.Game.NewWorld.SceneItem.SplineConstrainedDrag;

public interface IStepSpringResult
{
	float NewPosition { get; set; }

	float NewVelocity { get; set; }

	bool Converged { get; set; }
}
