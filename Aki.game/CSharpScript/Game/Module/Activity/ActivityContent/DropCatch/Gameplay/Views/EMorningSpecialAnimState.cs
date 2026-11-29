using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

[EnumExtensions]
public enum EMorningSpecialAnimState
{
	[EnumStringMember("idle_nothing_R")]
	IdleNothingLeft,
	[EnumStringMember("idle_nothing_L")]
	IdleNothingRight,
	[EnumStringMember("walk_nothing_R")]
	WalkNothingLeft,
	[EnumStringMember("walk_nothing_L")]
	WalkNothingRight
}
