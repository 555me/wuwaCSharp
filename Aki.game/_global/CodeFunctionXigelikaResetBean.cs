using UnrealEngine;

public class CodeFunctionXigelikaResetBean : CodeFunctionBase<SpecialSkillXigelika>
{
	public static readonly string FunctionName = "Xigelika.ResetBean";

	public CodeFunctionXigelikaResetBean(SpecialSkillXigelika specialSkill)
		: base(specialSkill)
	{
	}

	public override FKuroCodeFunctionResult Execute(FKuroCodeFunctionPayload payload)
	{
		SpecialSkill.ResetBean();
		return CreateSuccessResult();
	}
}
