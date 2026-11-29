using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.AI;

public static class DartsAiStageEvaluator
{
	public static EDartsAiStage Evaluate(DartsShadowMatchState state, DartsAiRuntimeConfig config, bool hasCheckoutRoute)
	{
		if ((state.ActingRemain <= config.CheckoutMaxRemain) & hasCheckoutRoute)
		{
			return EDartsAiStage.Checkout;
		}
		if (state.IsFinalRound)
		{
			return EDartsAiStage.FinalRound;
		}
		if (state.ActingRemain - state.OtherRemain > config.CatchUpScoreGap)
		{
			return EDartsAiStage.CatchUp;
		}
		return EDartsAiStage.Normal;
	}
}
