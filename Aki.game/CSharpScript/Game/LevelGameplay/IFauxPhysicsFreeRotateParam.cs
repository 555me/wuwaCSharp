using System;

namespace CSharpScript.Game.LevelGamePlay;

public class IFauxPhysicsFreeRotateParam : IFauxPhysicsRotateParam
{
	public EFauxPhysicsRotateParam Type { get; set; }

	public Nullable Origin { get; set; }

	public Nullable RelativeOffset { get; set; }

	public Nullable Force { get; set; }

	public Nullable Impulse { get; set; }

	public Nullable Movement { get; set; }
}
