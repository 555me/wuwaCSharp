namespace CSharpScript.Game.NewWorld.Character.Common.Controller;

public interface IRailControlData
{
	float Rad { get; set; }

	float AngularVelocity { get; set; }

	float Damping { get; set; }

	float MaxAngularVelocity { get; set; }

	float MaxLinearVelocity { get; set; }

	bool IgnoreMaxAngle { get; set; }

	float RegressionSpeed { get; set; }

	float InputCoefficient { get; set; }

	float MaxAngle { get; set; }

	float Radius { get; set; }

	bool InnerArc { get; set; }

	float HalfHeight { get; set; }

	Vector ToCenterVector { get; }

	Vector SplineForwardVector { get; }

	Vector CenterLocation { get; }

	Vector DefaultLocation { get; }

	float GetLimitLinearVelocity();
}
