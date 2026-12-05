using UnrealEngine;

public class CodeFunctionAnimalFoxSetJumpTarget : CodeFunctionBase<SpecialSkillAnimalFox>
{
	public static readonly string FunctionName = "AnimalFox.SetJumpTarget";

	private const string JUMP_TARGET = "JumpTarget";

	public CodeFunctionAnimalFoxSetJumpTarget(SpecialSkillAnimalFox specialSkill)
		: base(specialSkill)
	{
	}

	public override FKuroCodeFunctionResult Execute(FKuroCodeFunctionPayload payload)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		FVector val = default;
		if (!payload.VectorValues.TryGetValue("JumpTarget", ref val))
		{
			return GetDefaultFailureResult("缺少JumpTarget参数");
		}
		SpecialSkill.SetJumpTarget((IVector)(object)val);
		return GetDefaultSuccessResult();
	}
}
