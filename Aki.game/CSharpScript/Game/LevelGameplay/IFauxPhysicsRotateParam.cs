using System;

namespace CSharpScript.Game.LevelGamePlay;

public interface IFauxPhysicsRotateParam
{
	EFauxPhysicsRotateParam Type { get; set; }

	Nullable Origin { get; set; }

	Nullable RelativeOffset { get; set; }

	Nullable Force { get; set; }

	Nullable Impulse { get; set; }

	Nullable Movement { get; set; }
}
