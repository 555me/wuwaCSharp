using CSharpScript.Core.Common;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

[EnumExtensions]
public enum ESpineAnimation
{
	[EnumStringMember("die")]
	Die,
	[EnumStringMember("idle")]
	Idle,
	[EnumStringMember("sleep")]
	Sleep,
	[EnumStringMember("sleep2")]
	Sleep2,
	[EnumStringMember("trap")]
	Trap,
	[EnumStringMember("trap_open")]
	TrapOpen,
	[EnumStringMember("wake up")]
	WakeUp,
	[EnumStringMember("wake up2")]
	WakeUp2,
	[EnumStringMember("walk")]
	Walk,
	[EnumStringMember("walk_loop")]
	WalkLoop,
	[EnumStringMember("sleep_start")]
	SleepStart,
	[EnumStringMember("sleep_start2")]
	SleepStart2,
	[EnumStringMember("walk_away")]
	WalkAway
}
