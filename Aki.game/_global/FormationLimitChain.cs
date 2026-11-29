using System;
using System.Collections.Generic;

public class FormationLimitChain : IStaticVariableResetter
{
	private readonly IReadOnlyList<ILimitStrategy> Strategies = new List<ILimitStrategy>();

	public static FormationLimitChain StandardLimitChain;

	static FormationLimitChain()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public FormationLimitChain(IReadOnlyList<ILimitStrategy> strategies)
	{
		Strategies = strategies;
	}

	public IValidationResult<ELimitReason> Check(ILimitContext ctx)
	{
		foreach (ILimitStrategy strategy in Strategies)
		{
			IValidationResult<ELimitReason> validationResult = strategy.CheckLimit(ctx);
			if (!validationResult.Pass)
			{
				return validationResult;
			}
		}
		return FormationLimitResult.Ok();
	}

	public static void CreateStaticDefaultValue()
	{
		StandardLimitChain = new FormationLimitChain(new ILimitStrategy[4]
		{
			new LimitRoleStrategy(),
			new LimitCountStrategy(),
			new LimitElementStrategy(),
			new LimitExtraStrategy()
		});
	}

	public static void ResetStaticDefaultValue()
	{
		StandardLimitChain = null;
	}
}
