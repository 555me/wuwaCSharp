using UnrealEngine;

public class CodeFunctionAnimalFoxGetJumpTarget(SpecialSkillAnimalFox specialSkill) : CodeFunctionBase<SpecialSkillAnimalFox>(specialSkill)
{
	public static readonly string FunctionName = "AnimalFox.GetJumpTarget";

	private const string JUMP_TARGET = "JumpTarget";

	private readonly Vector CachedVector = Vector.Create();

	public override FKuroCodeFunctionResult Execute(FKuroCodeFunctionPayload payload)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (!SpecialSkill.TryGetJumpTarget(CachedVector))
		{
			return GetDefaultFailureResult("无合法JumpTarget");
		}
		FKuroCodeFunctionResult cachedResult = GetCachedResult();
		cachedResult.Values.VectorValues.Add("JumpTarget", CachedVector.ToUeVectorOld());
		return cachedResult;
	}
}
