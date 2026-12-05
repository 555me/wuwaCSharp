using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

[EnumExtensions]
public enum EDropCatchRoleSkillState
{
	[EnumStringMember("Disable")]
	Disable,
	[EnumStringMember("Enable")]
	Enable,
	[EnumStringMember("InSkill")]
	InSkill
}
