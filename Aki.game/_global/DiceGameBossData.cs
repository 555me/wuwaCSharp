using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;

internal static class DiceGameBossData
{
	internal static bool IsListedBoss(DiceGameNpc config)
	{
		if (config.IsBoss)
		{
			return config.Visible != 1;
		}
		return false;
	}

	internal static bool ShouldShowGoButton(DiceGameNpcDungeonSnapshot? challenge)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if (challenge == null)
		{
			return false;
		}
		return (int)challenge.ChallengeStatus == 0;
	}

	internal static DiceGameNpcDungeonSnapshot? FindEasy(DiceGameNpcSnapshot npc)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		foreach (DiceGameNpcDungeonSnapshot item in npc.DungeonInfo)
		{
			if ((int)item.ChallengeType == 0)
			{
				return item;
			}
		}
		return null;
	}

	internal static Nullable GetEasyGroup(int npcId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		foreach (DiceGameDungeonGroup dungeonGroup in DiceGameConfig.Instance.GetDungeonGroups())
		{
			DiceGameDungeonGroup current = dungeonGroup;
			if (current.NpcId == npcId && current.ChallengeType == 0)
			{
				return current;
			}
		}
		return null;
	}

	internal static List<DiceGameBossRowData> BuildRows(int activityId, DiceGameViewData? snapshot)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		List<DiceGameBossRowData> list = new List<DiceGameBossRowData>();
		foreach (DiceGameNpc npc in DiceGameConfig.Instance.GetNpcs(activityId))
		{
			DiceGameNpc current = npc;
			if (!IsListedBoss(current))
			{
				continue;
			}
			DiceGameNpcDungeonSnapshot easy = null;
			if (snapshot != null)
			{
				foreach (DiceGameNpcSnapshot npc2 in snapshot.NpcList)
				{
					if (npc2.NpcId == current.Id)
					{
						easy = FindEasy(npc2);
						break;
					}
				}
			}
			Nullable easyGroup = GetEasyGroup(current.Id);
			int? minimumChallengeRank = GetMinimumChallengeRank(easyGroup);
			bool rankLocked = IsRankLocked(easy, snapshot?.RankInfo?.RankLevel, minimumChallengeRank);
			list.Add(new DiceGameBossRowData(activityId, current, easy, easyGroup, rankLocked));
		}
		list.Sort((DiceGameBossRowData left, DiceGameBossRowData right) =>
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = GetSortOrder(left.Easy).CompareTo(GetSortOrder(right.Easy));
			if (num != 0)
			{
				return num;
			}
			DiceGameNpc config = left.Config;
			int rankLevel = config.RankLevel;
			config = right.Config;
			int num2 = rankLevel.CompareTo(config.RankLevel);
			if (num2 != 0)
			{
				return num2;
			}
			config = left.Config;
			rankLevel = config.SortIndex;
			config = right.Config;
			int num3 = rankLevel.CompareTo(config.SortIndex);
			if (num3 == 0)
			{
				config = left.Config;
				rankLevel = config.Id;
				config = right.Config;
				return rankLevel.CompareTo(config.Id);
			}
			return num3;
		});
		return list;
	}

	internal static bool IsRankLocked(DiceGameNpcDungeonSnapshot? easy, int? playerRank, int? minimumRank)
	{
		if (easy == null && playerRank.HasValue && minimumRank.HasValue)
		{
			return playerRank.Value < minimumRank.Value;
		}
		return false;
	}

	private static int? GetMinimumChallengeRank(Nullable group)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (!group.HasValue)
		{
			return null;
		}
		int? result = null;
		int num = 0;
		while (true)
		{
			int num2 = num;
			DiceGameDungeonGroup value = group.Value;
			if (num2 >= value.InsListLength)
			{
				break;
			}
			DiceGameConfig instance = DiceGameConfig.Instance;
			value = group.Value;
			Nullable dungeon = instance.GetDungeon(value.InsList(num));
			if (dungeon.HasValue)
			{
				DiceGameDungeon value2;
				if (result.HasValue)
				{
					value2 = dungeon.Value;
					if (value2.Rank >= result.Value)
					{
						goto IL_007d;
					}
				}
				value2 = dungeon.Value;
				result = value2.Rank;
			}
			goto IL_007d;
			IL_007d:
			num++;
		}
		return result;
	}

	private static int GetSortOrder(DiceGameNpcDungeonSnapshot? easy)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected I4, but got Unknown
		return easy?.ChallengeStatus switch
		{
			(DiceGameChallengeStatus)0L => 0, 
			(DiceGameChallengeStatus)2L => 1, 
			(DiceGameChallengeStatus)1L => 2, 
			_ => 3, 
		};
	}

	internal static void OpenNpcOnMap(int activityId, int npcId)
	{
		UiManager.Instance.CloseView(EUiViewName.DiceGameBossListView);
		DiceGameEntryController.OpenNpcMap(activityId, npcId, EDiceGameMapOpenSource.BossList);
	}
}
