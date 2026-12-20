using UnrealEngine;

public class CodeFunctionAnimalFoxSetJumpTarget : CodeFunctionBase
{
	public static readonly string FunctionName = "AnimalFox.SetJumpTarget";

	private const string JUMP_TARGET = "JumpTarget";

	private readonly IAnimalJumpSkill SpecialSkill;

	public CodeFunctionAnimalFoxSetJumpTarget(IAnimalJumpSkill specialSkill)
	{
		SpecialSkill = specialSkill;
	}

	public override FKuroCodeFunctionResult Execute(FKuroCodeFunctionPayload payload)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		FVector val = default;
		if (!payload.VectorValues.TryGetValue("JumpTarget", ref val))
		{
			CodeFunctionBase.DefaultFailureResult.ErrorMessage = "缺少JumpTarget参数";
			return CodeFunctionBase.DefaultFailureResult;
		}
		SpecialSkill.SetJumpTarget((IVector)(object)val);
		return CodeFunctionBase.DefaultSuccessResult;
	}
}
