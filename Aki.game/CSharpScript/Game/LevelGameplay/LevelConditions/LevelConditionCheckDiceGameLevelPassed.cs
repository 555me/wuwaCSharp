using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDiceGameLevelPassed : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Invalid comparison between Unknown and I4
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		if (!int.TryParse(inConditionInfo.GetLimitParams("LevelId"), out var result) || result <= 0)
		{
			return false;
		}
		Nullable dungeon = DiceGameConfig.Instance.GetDungeon(result);
		if (dungeon.HasValue)
		{
			DiceGameDungeon valueOrDefault = dungeon.GetValueOrDefault();
			Nullable dungeonGroup = DiceGameConfig.Instance.GetDungeonGroup(valueOrDefault.GroupId);
			if (dungeonGroup.HasValue)
			{
				DiceGameDungeonGroup valueOrDefault2 = dungeonGroup.GetValueOrDefault();
				DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(valueOrDefault2.ActivityId);
				if (viewData == null)
				{
					return false;
				}
				foreach (DiceGameNpcSnapshot npc in viewData.NpcList)
				{
					if (npc.NpcId != valueOrDefault2.NpcId)
					{
						continue;
					}
					foreach (DiceGameNpcDungeonSnapshot item in npc.DungeonInfo)
					{
						if ((int)item.ChallengeStatus == 1)
						{
							dungeon = DiceGameConfig.Instance.GetDungeon(item.Id);
							int? num;
							if (!dungeon.HasValue)
							{
								num = null;
							}
							else
							{
								DiceGameDungeon valueOrDefault3 = dungeon.GetValueOrDefault();
								num = valueOrDefault3.GroupId;
							}
							if (num == valueOrDefault2.Id)
							{
								return true;
							}
						}
					}
				}
				return false;
			}
		}
		return false;
	}
}
