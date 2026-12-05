using UnrealEngine;

public class CodeFunctionXigelikaAddBean : CodeFunctionBase<SpecialSkillXigelika>
{
	private const string BEAN_PARAM = "Bean";

	private const string ADDED_COUNT_RESULT = "AddedCount";

	public static readonly string FunctionName = "Xigelika.AddBean";

	public CodeFunctionXigelikaAddBean(SpecialSkillXigelika specialSkill)
		: base(specialSkill)
	{
	}

	public override FKuroCodeFunctionResult Execute(FKuroCodeFunctionPayload payload)
	{
		string bean = default;
		if (!payload.StringValues.TryGetValue("Bean", ref bean))
		{
			return CreateFailureResult("缺少String参数：Bean");
		}
		FKuroCodeFunctionResult val = CreateSuccessResult();
		val.Values.IntValues.Add("AddedCount", SpecialSkill.AddBean(bean));
		return val;
	}
}
