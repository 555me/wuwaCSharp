using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

[EnumExtensions]
public enum EDropCatchRobotAnimState
{
	[EnumStringMember("happy_R")]
	HappyLeft,
	[EnumStringMember("happy_L")]
	HappyRight,
	[EnumStringMember("idle_R")]
	IdleLeft,
	[EnumStringMember("idle_L")]
	IdleRight
}
