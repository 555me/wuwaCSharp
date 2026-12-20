using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.AI;

public sealed class DartsTargetSelector
{
	private const int ProbabilityMaximum = 100;

	public bool TrySelect(EDartsAiStage stage, DartsStrategyRuntimeConfig strategy, DartsCheckoutRoute? checkoutRoute, IDartsRandomSource random, out DartsTargetSelection selection)
	{
		DartsTargetZone[] array;
		switch (stage)
		{
		case EDartsAiStage.Checkout:
		{
			if (checkoutRoute == null || checkoutRoute.Count == 0)
			{
				selection = default;
				return false;
			}
			DartsTargetZone baseTarget = checkoutRoute.Targets[0];
			selection = new DartsTargetSelection(in baseTarget, in baseTarget, strategyErrorApplied: false);
			return true;
		}
		case EDartsAiStage.FinalRound:
			array = strategy.FinalRoundTargets;
			break;
		case EDartsAiStage.CatchUp:
			array = strategy.CatchUpTargets;
			break;
		default:
			array = strategy.NormalTargets;
			break;
		}
		DartsTargetZone[] array2 = array;
		if (array2.Length == 0)
		{
			selection = default;
			return false;
		}
		DartsTargetZone baseTarget2 = array2[random.NextInt(array2.Length)];
		if (strategy.ErrorProbabilityPercent <= 0 || !(random.NextUnitFloat() * 100f < (float)strategy.ErrorProbabilityPercent))
		{
			selection = new DartsTargetSelection(in baseTarget2, in baseTarget2, strategyErrorApplied: false);
			return true;
		}
		if (strategy.ErrorTargets.Length == 0)
		{
			selection = default;
			return false;
		}
		DartsTargetZone finalTarget = strategy.ErrorTargets[random.NextInt(strategy.ErrorTargets.Length)];
		selection = new DartsTargetSelection(in baseTarget2, in finalTarget, strategyErrorApplied: true);
		return true;
	}
}
