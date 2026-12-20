using CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public static class DartsSequencePolicy
{
	private const int INVALID_COMPETITOR_ID = 0;

	private const int INITIAL_ROUND = 1;

	public static bool ShouldUseOpponentHologram(EDartsPrepareLayoutMode layoutMode, int? championId, int competitorId)
	{
		if (layoutMode == EDartsPrepareLayoutMode.Machine && championId.HasValue)
		{
			int valueOrDefault = championId.GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				return competitorId != valueOrDefault;
			}
		}
		return false;
	}

	public static EDartsSequenceAsset ResolveSettlementAsset(EDartsSide winner)
	{
		if (winner != EDartsSide.Player)
		{
			return EDartsSequenceAsset.PlayerDefeat;
		}
		return EDartsSequenceAsset.PlayerVictory;
	}

	public static string ResolveCheckoutSequencePath(EPlayerGender playerGender, string femaleSequencePath, string maleSequencePath)
	{
		if (playerGender != EPlayerGender.Female)
		{
			return maleSequencePath;
		}
		return femaleSequencePath;
	}

	public static bool ShouldPlayPlayerExchangeTurn(int round)
	{
		return round > 1;
	}
}
