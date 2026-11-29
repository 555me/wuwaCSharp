using System;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritState;

[Flags]
public enum ESunSpiritStateStatus
{
	None = 0,
	Entering = 1,
	Entered = 2,
	Exiting = 4,
	Exited = 8
}
