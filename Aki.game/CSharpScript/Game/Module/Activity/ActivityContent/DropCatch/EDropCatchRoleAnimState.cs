using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

[EnumExtensions]
public enum EDropCatchRoleAnimState
{
	[EnumStringMember("idle_bowl_R")]
	IdleBowlLeft,
	[EnumStringMember("idle_bowl_L")]
	IdleBowlRight,
	[EnumStringMember("walk_bowl_R")]
	WalkBowlLeft,
	[EnumStringMember("walk_bowl_L")]
	WalkBowlRight,
	[EnumStringMember("idle_R")]
	IdleLeft,
	[EnumStringMember("idle_L")]
	IdleRight,
	[EnumStringMember("walk_R")]
	WalkLeft,
	[EnumStringMember("walk_L")]
	WalkRight
}
