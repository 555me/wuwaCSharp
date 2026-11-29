using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.QuickHack;

[EnumExtensions]
public enum EQuickHackSkillCondition
{
	CheckTargetTypeMatch,
	CheckRamEnough,
	CheckUsageCountEnough,
	CheckAnyMonsterTypeMatch,
	CheckAnySceneItemCanHack,
	CheckAnyTargetNotBeenUsedSkill
}
