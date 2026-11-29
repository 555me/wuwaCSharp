using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDiceGameNpcSparringUnlocked : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Invalid comparison between Unknown and I4
		if (int.TryParse(inConditionInfo.GetLimitParams("NpcId"), out var result) && result > 0)
		{
			Nullable npc = DiceGameConfig.Instance.GetNpc(result);
			if (npc.HasValue)
			{
				DiceGameNpc valueOrDefault = npc.GetValueOrDefault();
				DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(valueOrDefault.ActivityId);
				if (viewData == null)
				{
					return false;
				}
				foreach (DiceGameNpcSnapshot npc2 in viewData.NpcList)
				{
					if (npc2.NpcId != result)
					{
						continue;
					}
					foreach (DiceGameNpcDungeonSnapshot item in npc2.DungeonInfo)
					{
						if ((int)item.ChallengeType == 2 && DiceGameMapData.CanGoToChallenge(item))
						{
							return true;
						}
					}
				}
				return false;
			}
		}
		return false;
	}
}
