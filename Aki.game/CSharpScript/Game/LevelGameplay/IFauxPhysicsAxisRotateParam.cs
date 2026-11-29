using System;

namespace CSharpScript.Game.LevelGamePlay;

public class IFauxPhysicsAxisRotateParam : IFauxPhysicsRotateParam
{
	public Nullable LocalRotationAxis { get; set; }

	public float? AngularForceRadians { get; set; }

	public float? AngularImpulseRadians { get; set; }

	public float? AngleMovementRadians { get; set; }

	public EFauxPhysicsRotateParam Type { get; set; }

	public Nullable Origin { get; set; }

	public Nullable RelativeOffset { get; set; }

	public Nullable Force { get; set; }

	public Nullable Impulse { get; set; }

	public Nullable Movement { get; set; }
}
