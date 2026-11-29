namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackSkillConditionResult(bool isSuccess, EQuickHackSkillCondition? failConditionType)
{
	public readonly bool IsSuccess = isSuccess;

	public readonly EQuickHackSkillCondition? FailConditionType = failConditionType;
}
