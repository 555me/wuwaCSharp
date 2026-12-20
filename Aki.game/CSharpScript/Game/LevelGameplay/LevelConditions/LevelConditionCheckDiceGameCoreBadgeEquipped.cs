using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDiceGameCoreBadgeEquipped : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (!int.TryParse(inConditionInfo.GetLimitParams("CoreBadgeId"), out var result) || result <= 0)
		{
			return false;
		}
		int id = CreatureModel.Instance?.GetInstanceId() ?? 0;
		DiceGameMatchModel instance = DiceGameMatchModel.Instance;
		if (DiceGameConfig.Instance.GetDungeon(id).HasValue && instance != null && instance.HasMatch)
		{
			DiceGamePlayerDataComponent selfPlayer = instance.SelfPlayer;
			if (selfPlayer != null)
			{
				DiceGameBadgeDataComponent? coreBadge = selfPlayer.CoreBadge;
				if (coreBadge == null)
				{
					return false;
				}
				return coreBadge.ConfId == result;
			}
		}
		return false;
	}
}
