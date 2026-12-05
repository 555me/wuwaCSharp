using UnrealEngine;

public class CodeFunctionXigelikaConsumeBean : CodeFunctionBase<SpecialSkillXigelika>
{
	public static readonly string FunctionName = "Xigelika.ConsumeBean";

	public CodeFunctionXigelikaConsumeBean(SpecialSkillXigelika specialSkill)
		: base(specialSkill)
	{
	}

	public override FKuroCodeFunctionResult Execute(FKuroCodeFunctionPayload payload)
	{
		SpecialSkill.ConsumeBean();
		return CreateSuccessResult();
	}
}
