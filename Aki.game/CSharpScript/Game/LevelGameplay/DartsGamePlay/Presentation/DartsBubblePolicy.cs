using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public static class DartsBubblePolicy
{
	private const int LAST_THROW_INDEX = 2;

	public static bool ShouldReplaceSkillBubble(int candidatePriority, int candidateStableIndex, int currentPriority, int currentStableIndex)
	{
		if (candidatePriority >= currentPriority)
		{
			if (candidatePriority == currentPriority)
			{
				return candidateStableIndex < currentStableIndex;
			}
			return false;
		}
		return true;
	}

	public static bool ShouldSuppressTurnScoreBubble(EDartsAbilityCommandType abilityType, int throwIndex)
	{
		bool flag = ((abilityType == EDartsAbilityCommandType.ForceRemainScore || abilityType == EDartsAbilityCommandType.TripleThrowAction) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			bool flag3 = throwIndex == 2;
			if (flag3)
			{
				bool flag4 = ((abilityType == EDartsAbilityCommandType.ForceTarget || abilityType == EDartsAbilityCommandType.MirrorPlayerLastTarget) ? true : false);
				flag3 = flag4;
			}
			flag2 = flag3;
		}
		return flag2;
	}

	public static EDartsTurnBubbleTrigger ResolveTurnScoreTrigger(EDartsSide side, EDartsSpecialTurnScore specialScore, bool suppressed)
	{
		if (suppressed)
		{
			return EDartsTurnBubbleTrigger.None;
		}
		switch (side)
		{
		case EDartsSide.Player:
			if (specialScore != EDartsSpecialTurnScore.HatTrick)
			{
				break;
			}
			return EDartsTurnBubbleTrigger.PlayerHatTrick;
		case EDartsSide.Opponent:
			switch (specialScore)
			{
			case EDartsSpecialTurnScore.HatTrick:
				return EDartsTurnBubbleTrigger.OpponentHatTrick;
			case EDartsSpecialTurnScore.LowTon:
				return EDartsTurnBubbleTrigger.OpponentLowTon;
			}
			break;
		}
		return EDartsTurnBubbleTrigger.None;
	}

	public static bool ShouldShowOpponentZeroScoreBubble(EDartsSide owner, EDartsThrowResult result, EDartsRegion region, bool checkoutLocked)
	{
		if (!checkoutLocked && owner == EDartsSide.Opponent)
		{
			if (result != EDartsThrowResult.Bust)
			{
				return region == EDartsRegion.Miss;
			}
			return true;
		}
		return false;
	}
}
