using UnrealEngine;

public class CodeFunctionAnimalFoxTrySwitchWalkRun : CodeFunctionBase<SpecialSkillAnimalFox>
{
	public static readonly string FunctionName = "AnimalFox.TrySwitchWalkRun";

	public CodeFunctionAnimalFoxTrySwitchWalkRun(SpecialSkillAnimalFox specialSkill)
		: base(specialSkill)
	{
	}

	public override FKuroCodeFunctionResult Execute(FKuroCodeFunctionPayload payload)
	{
		CharacterUnifiedStateComponent component = SpecialSkill.GetOwnerEntity().GetComponent<CharacterUnifiedStateComponent>();
		if (component == null)
		{
			return GetDefaultFailureResult("CharacterUnifiedStateComponent not found");
		}
		component.WalkPress();
		return GetDefaultSuccessResult();
	}
}
