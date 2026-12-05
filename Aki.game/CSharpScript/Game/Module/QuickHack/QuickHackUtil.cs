namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackUtil
{
	public static string GetFailTextIdByCondition(EQuickHackSkillCondition? condition)
	{
		string result = "QuickHack_Prohibit_1";
		if (!condition.HasValue)
		{
			return result;
		}
		switch (condition)
		{
		case EQuickHackSkillCondition.CheckTargetTypeMatch:
			return "QuickHack_Prohibit_2";
		case EQuickHackSkillCondition.CheckRamEnough:
			return "QuickHack_Prohibit_3";
		case EQuickHackSkillCondition.CheckUsageCountEnough:
			return "QuickHack_Prohibit_4";
		case EQuickHackSkillCondition.CheckAnyMonsterTypeMatch:
			return "QuickHack_Prohibit_5";
		case EQuickHackSkillCondition.CheckAnySceneItemCanHack:
		case EQuickHackSkillCondition.CheckAnyTargetNotBeenUsedSkill:
			return "QuickHack_Prohibit_6";
		default:
			return result;
		}
	}

	public static QuickHackRamManager? CreateRamManager(EQuickHackRamManagerType type)
	{
		return type switch
		{
			EQuickHackRamManagerType.Fix => (QuickHackRamManager?)new QuickHackFixRamManager(), 
			EQuickHackRamManagerType.FormationAttribute => new QuickHackFormationAttributeRamManager(), 
			_ => null, 
		};
	}

	public static QuickHackTargetSelector? CreateTargetSelector(EQuickHackTargetSelectorType type)
	{
		return type switch
		{
			EQuickHackTargetSelectorType.EnemyMonsterOnScreen => (QuickHackTargetSelector?)new QuickHackMonsterOnScreenTargetSelector(), 
			EQuickHackTargetSelectorType.Aim => new QuickHackAimTargetSelector(), 
			EQuickHackTargetSelectorType.SceneItemOnScreen => new QuickHackSceneItemOnScreenTargetSelector(), 
			_ => null, 
		};
	}

	public static IQuickHackTimeScaleManager? CreateTimeScaleManager(EQuickHackTimeScaleMode type)
	{
		return type switch
		{
			EQuickHackTimeScaleMode.WorldTimeDilation => (IQuickHackTimeScaleManager?)new QuickHackWorldTimeDilationManager(), 
			EQuickHackTimeScaleMode.AbsoluteTimeStop => new QuickHackAbsoluteTimeStopManager(), 
			_ => null, 
		};
	}
}
