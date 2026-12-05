using System;
using System.Collections.Generic;

public class FormationRuleChain
{
	private readonly IReadOnlyList<Func<TRuleResult>> Rules = new List<Func<TRuleResult>>();

	public FormationRuleChain(IReadOnlyList<Func<TRuleResult>> rules)
	{
		Rules = rules;
	}

	public EOpenViewBlockReason Run()
	{
		foreach (Func<TRuleResult> rule in Rules)
		{
			TRuleResult tRuleResult = rule();
			if (!tRuleResult.Pass)
			{
				return tRuleResult.Reason;
			}
		}
		return EOpenViewBlockReason.None;
	}
}
