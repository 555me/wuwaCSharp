using UnrealEngine;

public class CodeFunctionXigelikaGetBeanResultant : CodeFunctionBase<SpecialSkillXigelika>
{
	private const string RESULTANT_RESULT = "Resultant";

	public static readonly string FunctionName = "Xigelika.GetBeanResultant";

	public CodeFunctionXigelikaGetBeanResultant(SpecialSkillXigelika specialSkill)
		: base(specialSkill)
	{
	}

	public override FKuroCodeFunctionResult Execute(FKuroCodeFunctionPayload payload)
	{
		FKuroCodeFunctionResult val = CreateSuccessResult();
		val.Values.IntValues.Add("Resultant", SpecialSkill.GetBeanResultant());
		return val;
	}
}
