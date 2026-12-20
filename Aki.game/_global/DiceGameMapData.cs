using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

internal static class DiceGameMapData
{
	internal static List<DiceGameMapNpcData> BuildNpcList(int activityId, DiceGameViewData? viewData)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, DiceGameNpcSnapshot> dictionary = new Dictionary<int, DiceGameNpcSnapshot>();
		if (viewData != null)
		{
			foreach (DiceGameNpcSnapshot npc in viewData.NpcList)
			{
				dictionary[npc.NpcId] = npc;
			}
		}
		List<DiceGameMapNpcData> list = new List<DiceGameMapNpcData>();
		foreach (DiceGameNpc npc2 in DiceGameConfig.Instance.GetNpcs(activityId))
		{
			DiceGameNpc current2 = npc2;
			dictionary.TryGetValue(current2.Id, out var value);
			list.Add(new DiceGameMapNpcData(activityId, current2, value));
		}
		list.Sort(CompareNpc);
		return list;
	}

	internal static DiceGameMapNpcData? FindDefault(IReadOnlyList<DiceGameMapNpcData> rows, int requestedNpcId)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (requestedNpcId > 0)
		{
			foreach (DiceGameMapNpcData row in rows)
			{
				if (row.NpcId == requestedNpcId)
				{
					return row;
				}
			}
		}
		DiceGameMapNpcData diceGameMapNpcData = null;
		foreach (DiceGameMapNpcData row2 in rows)
		{
			if (row2.IsListVisible && row2.IsRecommended && row2.State != EDiceGameMapNpcState.Locked && (diceGameMapNpcData == null || CompareByNumber(row2, diceGameMapNpcData) < 0))
			{
				diceGameMapNpcData = row2;
			}
		}
		if (diceGameMapNpcData != null)
		{
			return diceGameMapNpcData;
		}
		DiceGameChallengeType[] array = new DiceGameChallengeType[3]
		{
			default,
			(DiceGameChallengeType)1,
			(DiceGameChallengeType)2
		};
		foreach (DiceGameChallengeType type in array)
		{
			DiceGameMapNpcData diceGameMapNpcData2 = null;
			foreach (DiceGameMapNpcData row3 in rows)
			{
				if (row3.IsListVisible && HasPending(row3.Snapshot, type) && (diceGameMapNpcData2 == null || CompareByNumber(row3, diceGameMapNpcData2) < 0))
				{
					diceGameMapNpcData2 = row3;
				}
			}
			if (diceGameMapNpcData2 != null)
			{
				return diceGameMapNpcData2;
			}
		}
		DiceGameMapNpcData diceGameMapNpcData3 = null;
		foreach (DiceGameMapNpcData row4 in rows)
		{
			if (row4.IsListVisible && (diceGameMapNpcData3 == null || CompareByNumber(row4, diceGameMapNpcData3) > 0))
			{
				diceGameMapNpcData3 = row4;
			}
		}
		return diceGameMapNpcData3;
	}

	internal static DiceGameMapNpcData? FindByMarkId(int activityId, int markId)
	{
		foreach (DiceGameMapNpcData item in BuildNpcList(activityId, DiceGameModel.Instance.GetViewData(activityId)))
		{
			if (item.MarkId == markId)
			{
				return item;
			}
		}
		return null;
	}

	internal static int ResolveActivityIdByMarkId(int markId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (DiceGameNpc allNpc in DiceGameConfig.Instance.GetAllNpcs())
		{
			DiceGameNpc current = allNpc;
			if (current.MarkId == markId)
			{
				return current.ActivityId;
			}
		}
		return 0;
	}

	internal static bool IsNpcRowNew(int activityId, DiceGameNpc config, EDiceGameMapNpcState state)
	{
		if (config.ShowRedDot && config.Visible != 2 && state != EDiceGameMapNpcState.Locked)
		{
			return !DiceGameModel.Instance.IsNpcRead(activityId, config.Id);
		}
		return false;
	}

	internal static bool IsChallengeCompleted(DiceGameNpcDungeonSnapshot? challenge)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if (challenge == null || (int)challenge.ChallengeStatus == 2)
		{
			return false;
		}
		if ((int)challenge.ChallengeType != 2)
		{
			return (int)challenge.ChallengeStatus == 1;
		}
		return challenge.RewardPool <= 0;
	}

	internal static bool IsChallengePending(DiceGameNpcDungeonSnapshot? challenge)
	{
		if (CanGoToChallenge(challenge))
		{
			return !IsChallengeCompleted(challenge);
		}
		return false;
	}

	internal static DiceGameChallengeStatus GetDisplayStatus(DiceGameNpcDungeonSnapshot challenge)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)challenge.ChallengeStatus != 2)
		{
			if (IsChallengeCompleted(challenge))
			{
				return (DiceGameChallengeStatus)1;
			}
			return (DiceGameChallengeStatus)0;
		}
		return (DiceGameChallengeStatus)2;
	}

	internal static EDiceGameMapNpcState GetState(DiceGameNpcSnapshot? snapshot)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		if (snapshot == null || snapshot.DungeonInfo.Count == 0)
		{
			return EDiceGameMapNpcState.Locked;
		}
		bool flag = false;
		bool flag2 = true;
		foreach (DiceGameNpcDungeonSnapshot item in snapshot.DungeonInfo)
		{
			flag |= (int)item.ChallengeStatus != 2;
			flag2 &= IsChallengeCompleted(item);
		}
		if (flag2)
		{
			return EDiceGameMapNpcState.Completed;
		}
		if (!flag)
		{
			return EDiceGameMapNpcState.Locked;
		}
		return EDiceGameMapNpcState.Available;
	}

	internal static bool CanGoToChallenge(DiceGameNpcDungeonSnapshot? challenge)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		Nullable val = challenge?.ChallengeStatus;
		if (val.HasValue)
		{
			DiceGameChallengeStatus valueOrDefault = val.GetValueOrDefault();
			if ((int)valueOrDefault <= 1)
			{
				return true;
			}
		}
		return false;
	}

	internal static DiceGameNpcDungeonSnapshot? GetDefaultChallenge(DiceGameNpcSnapshot? snapshot, Nullable requestedType)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (snapshot == null)
		{
			return null;
		}
		if (requestedType.HasValue)
		{
			DiceGameNpcDungeonSnapshot diceGameNpcDungeonSnapshot = FindChallenge(snapshot, requestedType.Value);
			if (diceGameNpcDungeonSnapshot != null)
			{
				return diceGameNpcDungeonSnapshot;
			}
		}
		return ChooseDefaultChallenge(snapshot.DungeonInfo);
	}

	internal static DiceGameNpcDungeonSnapshot? ChooseDefaultChallenge(IReadOnlyList<DiceGameNpcDungeonSnapshot> challenges)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected I4, but got Unknown
		DiceGameNpcDungeonSnapshot diceGameNpcDungeonSnapshot = null;
		DiceGameNpcDungeonSnapshot diceGameNpcDungeonSnapshot2 = null;
		DiceGameNpcDungeonSnapshot diceGameNpcDungeonSnapshot3 = null;
		foreach (DiceGameNpcDungeonSnapshot challenge in challenges)
		{
			DiceGameChallengeType challengeType = challenge.ChallengeType;
			switch ((int)challengeType)
			{
			case 0:
				if (diceGameNpcDungeonSnapshot == null)
				{
					diceGameNpcDungeonSnapshot = challenge;
				}
				break;
			case 1:
				if (diceGameNpcDungeonSnapshot2 == null)
				{
					diceGameNpcDungeonSnapshot2 = challenge;
				}
				break;
			case 2:
				if (diceGameNpcDungeonSnapshot3 == null)
				{
					diceGameNpcDungeonSnapshot3 = challenge;
				}
				break;
			}
		}
		if (diceGameNpcDungeonSnapshot != null && !IsChallengeCompleted(diceGameNpcDungeonSnapshot))
		{
			return diceGameNpcDungeonSnapshot;
		}
		if (IsChallengePending(diceGameNpcDungeonSnapshot2))
		{
			return diceGameNpcDungeonSnapshot2;
		}
		if (IsChallengePending(diceGameNpcDungeonSnapshot3))
		{
			return diceGameNpcDungeonSnapshot3;
		}
		if (diceGameNpcDungeonSnapshot2 != null && !IsChallengeCompleted(diceGameNpcDungeonSnapshot2))
		{
			return diceGameNpcDungeonSnapshot2;
		}
		DiceGameNpcDungeonSnapshot diceGameNpcDungeonSnapshot4 = diceGameNpcDungeonSnapshot3;
		if (diceGameNpcDungeonSnapshot4 == null)
		{
			diceGameNpcDungeonSnapshot4 = diceGameNpcDungeonSnapshot;
			if (diceGameNpcDungeonSnapshot4 == null)
			{
				diceGameNpcDungeonSnapshot4 = diceGameNpcDungeonSnapshot2;
				if (diceGameNpcDungeonSnapshot4 == null)
				{
					if (challenges.Count <= 0)
					{
						return null;
					}
					diceGameNpcDungeonSnapshot4 = challenges[0];
				}
			}
		}
		return diceGameNpcDungeonSnapshot4;
	}

	internal static DiceGameNpcDungeonSnapshot? FindChallenge(DiceGameNpcSnapshot snapshot, DiceGameChallengeType type)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		foreach (DiceGameNpcDungeonSnapshot item in snapshot.DungeonInfo)
		{
			if (item.ChallengeType == type)
			{
				return item;
			}
		}
		return null;
	}

	internal static bool HasNoFirstClear(DiceGameNpcSnapshot? snapshot)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		if (snapshot == null || snapshot.DungeonInfo.Count == 0)
		{
			return true;
		}
		foreach (DiceGameNpcDungeonSnapshot item in snapshot.DungeonInfo)
		{
			if ((int)item.ChallengeStatus == 1)
			{
				return false;
			}
		}
		return true;
	}

	private static bool HasPending(DiceGameNpcSnapshot? snapshot, DiceGameChallengeType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (snapshot == null)
		{
			return false;
		}
		return IsChallengePending(FindChallenge(snapshot, type));
	}

	private static int CompareByNumber(DiceGameMapNpcData left, DiceGameMapNpcData right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		DiceGameNpc config = left.Config;
		int sortIndex = config.SortIndex;
		config = right.Config;
		int num = sortIndex.CompareTo(config.SortIndex);
		if (num == 0)
		{
			return left.NpcId.CompareTo(right.NpcId);
		}
		return num;
	}

	private static int CompareNpc(DiceGameMapNpcData left, DiceGameMapNpcData right)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int num = left.ListId.CompareTo(right.ListId);
		if (num != 0)
		{
			return num;
		}
		DiceGameNpc config = left.Config;
		int sortIndex = config.SortIndex;
		config = right.Config;
		int num2 = sortIndex.CompareTo(config.SortIndex);
		if (num2 == 0)
		{
			return left.NpcId.CompareTo(right.NpcId);
		}
		return num2;
	}
}
