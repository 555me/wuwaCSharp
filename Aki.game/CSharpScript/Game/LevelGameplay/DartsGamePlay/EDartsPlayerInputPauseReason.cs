using System;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

[Flags]
public enum EDartsPlayerInputPauseReason
{
	None = 0,
	InputControllerChange = 1,
	SkillView = 2,
	ConfigReload = 4,
	ExitConfirm = 8
}
