using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

internal static class DiceGameLoadoutRules
{
	internal const int PlayerPresetPurpose = 1;

	internal static string LoadoutDisplayName(string? name)
	{
		if (!string.IsNullOrWhiteSpace(name) && !string.Equals(name, "default", StringComparison.OrdinalIgnoreCase) && !(name == "默认方案"))
		{
			return name;
		}
		return ConfigMultiTextLang.GetLocalTextNew("FateDice_Build_DefaultName", (string)null) ?? string.Empty;
	}

	internal static int OwnedDiceCount(DiceGameViewData snapshot, int id)
	{
		foreach (DiceGameDiceSnapshot dice in snapshot.DiceList)
		{
			if (dice.Id == id)
			{
				return Math.Max(0, dice.Num);
			}
		}
		return 0;
	}

	internal static bool OwnsBadge(DiceGameViewData snapshot, int id)
	{
		foreach (DiceGameBadgeSnapshot badge in snapshot.BadgeList)
		{
			if (badge.Id == id)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool OwnsCoreBadge(DiceGameViewData snapshot, int id)
	{
		foreach (DiceGameCoreBadgeSnapshot coreBadge in snapshot.CoreBadges)
		{
			if (coreBadge.Id == id)
			{
				return true;
			}
		}
		return false;
	}

	internal static int CoreBadgeLevel(DiceGameViewData snapshot, int id)
	{
		foreach (DiceGameCoreBadgeSnapshot coreBadge in snapshot.CoreBadges)
		{
			if (coreBadge.Id == id)
			{
				return coreBadge.Level;
			}
		}
		return 0;
	}

	internal static int CoreBadgeLevelByRank(int coreBadgeId, int rankLevel, int activityId = 0)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (!DiceGameConfig.IsCoreBadgeId(coreBadgeId))
		{
			return 0;
		}
		int num;
		if (activityId <= 0)
		{
			Nullable coreBadge = DiceGameConfig.Instance.GetCoreBadge(coreBadgeId);
			if (!coreBadge.HasValue)
			{
				num = 0;
			}
			else
			{
				DiceGameCoreBadge valueOrDefault = coreBadge.GetValueOrDefault();
				num = valueOrDefault.ActivityId;
			}
		}
		else
		{
			num = activityId;
		}
		int num2 = num;
		int num3 = 0;
		int num4 = int.MaxValue;
		foreach (DiceGameCoreBadgeLevel coreBadgeLevel in DiceGameConfig.Instance.GetCoreBadgeLevels(coreBadgeId))
		{
			DiceGameCoreBadgeLevel current = coreBadgeLevel;
			if (num2 <= 0 || current.ActivityId == num2)
			{
				if (current.Level > 0 && current.Level < num4)
				{
					num4 = current.Level;
				}
				if (current.NeedRankLevel <= rankLevel && current.Level > num3)
				{
					num3 = current.Level;
				}
			}
		}
		if (num3 <= 0)
		{
			if (num4 != int.MaxValue)
			{
				return num4;
			}
			return 0;
		}
		return num3;
	}

	internal static int TotalItemCount(DiceGameLoadoutSnapshot loadout)
	{
		return loadout.DiceConfIds.Count + loadout.BadgeIds.Count + ((loadout.CoreBadgeId > 0) ? 1 : 0);
	}

	internal static int OwnedItemCount(DiceGameViewData snapshot, DiceGameLoadoutSnapshot loadout)
	{
		int num = ((loadout.CoreBadgeId > 0 && OwnsCoreBadge(snapshot, loadout.CoreBadgeId)) ? 1 : 0);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int diceConfId in loadout.DiceConfIds)
		{
			dictionary.TryGetValue(diceConfId, out var value);
			if (value < OwnedDiceCount(snapshot, diceConfId))
			{
				num++;
			}
			dictionary[diceConfId] = value + 1;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int badgeId in loadout.BadgeIds)
		{
			if (hashSet.Add(badgeId) && OwnsBadge(snapshot, badgeId))
			{
				num++;
			}
		}
		return num;
	}

	internal static bool IsValid(DiceGameViewData snapshot, int coreBadgeId, IReadOnlyList<int> badgeIds, IReadOnlyList<int> diceIds)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		Nullable activity = DiceGameConfig.Instance.GetActivity(snapshot.ActivityId);
		if (activity.HasValue && OwnsCoreBadge(snapshot, coreBadgeId))
		{
			Nullable coreBadge = DiceGameConfig.Instance.GetCoreBadge(coreBadgeId);
			int? num;
			if (!coreBadge.HasValue)
			{
				num = null;
			}
			else
			{
				DiceGameCoreBadge valueOrDefault = coreBadge.GetValueOrDefault();
				num = valueOrDefault.ActivityId;
			}
			if (num == snapshot.ActivityId)
			{
				int count = diceIds.Count;
				DiceGameActivity value = activity.Value;
				if (count == value.DiceEquipMaxCount && diceIds.Count != 0 && badgeIds.Count <= DiceGameEntryController.GetUnlockedBadgeSlots(snapshot.ActivityId, snapshot.RankInfo?.RankLevel ?? 0))
				{
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					int num2 = 0;
					foreach (int diceId in diceIds)
					{
						Nullable dice = DiceGameConfig.Instance.GetDice(diceId);
						if (diceId <= 0 || !dice.HasValue)
						{
							return false;
						}
						dictionary.TryGetValue(diceId, out var value2);
						value2 = (dictionary[diceId] = value2 + 1);
						if (value2 > OwnedDiceCount(snapshot, diceId))
						{
							return false;
						}
						DiceGameDice value3 = dice.Value;
						if (value3.IsRed)
						{
							int num4 = ++num2;
							value = activity.Value;
							if (num4 > Math.Min(1, value.RedDiceEquipMaxCount))
							{
								return false;
							}
						}
					}
					HashSet<int> hashSet = new HashSet<int>();
					foreach (int badgeId in badgeIds)
					{
						if (badgeId <= 0 || !hashSet.Add(badgeId) || !OwnsBadge(snapshot, badgeId) || !DiceGameConfig.Instance.GetBadge(badgeId).HasValue)
						{
							return false;
						}
					}
					return true;
				}
			}
		}
		return false;
	}

	internal static bool IsPlayerPreset(DiceGamePreset preset, int activityId)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		Nullable activity = DiceGameConfig.Instance.GetActivity(activityId);
		Nullable coreBadge = DiceGameConfig.Instance.GetCoreBadge(preset.CoreBadgeId);
		if (preset.Purpose == 1 && preset.ActivityId == activityId && activity.HasValue && coreBadge.HasValue)
		{
			DiceGameCoreBadge value = coreBadge.Value;
			if (value.ActivityId == activityId)
			{
				value = coreBadge.Value;
				if (value.Obtainable)
				{
					int diceIdsLength = preset.DiceIdsLength;
					DiceGameActivity value2 = activity.Value;
					if (diceIdsLength == value2.DiceEquipMaxCount && preset.DiceIdsLength != 0)
					{
						int badgeIdsLength = preset.BadgeIdsLength;
						value2 = activity.Value;
						if (badgeIdsLength <= value2.BadgeEquipMaxCount)
						{
							int num = 0;
							for (int i = 0; i < preset.DiceIdsLength; i++)
							{
								Nullable dice = DiceGameConfig.Instance.GetDice(preset.DiceIds(i));
								if (!dice.HasValue)
								{
									return false;
								}
								DiceGameDice value3 = dice.Value;
								if (value3.IsRed)
								{
									int num2 = ++num;
									value2 = activity.Value;
									if (num2 > Math.Min(1, value2.RedDiceEquipMaxCount))
									{
										return false;
									}
								}
							}
							HashSet<int> hashSet = new HashSet<int>();
							for (int j = 0; j < preset.BadgeIdsLength; j++)
							{
								int num3 = preset.BadgeIds(j);
								if (!hashSet.Add(num3) || !DiceGameConfig.Instance.GetBadge(num3).HasValue)
								{
									return false;
								}
							}
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	internal static bool TryGetPreset(int activityId, int presetId, out DiceGamePreset preset)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable preset2 = DiceGameConfig.Instance.GetPreset(presetId);
		if (preset2.HasValue)
		{
			DiceGamePreset valueOrDefault = preset2.GetValueOrDefault();
			if (IsPlayerPreset(valueOrDefault, activityId))
			{
				preset = valueOrDefault;
				return true;
			}
		}
		preset = default;
		return false;
	}

	internal static bool IsPresetUnlocked(DiceGameViewData snapshot, DiceGamePreset preset)
	{
		return OwnsCoreBadge(snapshot, preset.CoreBadgeId);
	}

	internal static DiceGameLoadoutSnapshot PresetSnapshot(DiceGamePreset preset, string name)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		DiceGameLoadout val = new DiceGameLoadout
		{
			Name = name,
			CoreBadgeId = preset.CoreBadgeId
		};
		for (int i = 0; i < preset.BadgeIdsLength; i++)
		{
			val.BadgeIds.Add(preset.BadgeIds(i));
		}
		for (int j = 0; j < preset.DiceIdsLength; j++)
		{
			val.DiceConfIds.Add(preset.DiceIds(j));
		}
		return new DiceGameLoadoutSnapshot(val);
	}

	internal static bool TryBuildOwnedPreset(DiceGameViewData snapshot, DiceGamePreset preset, out DiceGameLoadout loadout)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		loadout = new DiceGameLoadout
		{
			CoreBadgeId = preset.CoreBadgeId
		};
		if (!IsPlayerPreset(preset, snapshot.ActivityId) || !IsPresetUnlocked(snapshot, preset))
		{
			return false;
		}
		FillPresetBadges(snapshot, preset, (ICollection<int>)loadout.BadgeIds);
		FillPresetDice(snapshot, preset, (ICollection<int>)loadout.DiceConfIds);
		return true;
	}

	private static void FillPresetBadges(DiceGameViewData snapshot, DiceGamePreset preset, ICollection<int> result)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		int num = Math.Min(DiceGameEntryController.GetUnlockedBadgeSlots(snapshot.ActivityId, snapshot.RankInfo?.RankLevel ?? 0), preset.BadgeIdsLength);
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < preset.BadgeIdsLength; i++)
		{
			if (result.Count >= num)
			{
				break;
			}
			int num2 = preset.BadgeIds(i);
			if (OwnsBadge(snapshot, num2) && hashSet.Add(num2))
			{
				result.Add(num2);
			}
		}
		if (result.Count >= num)
		{
			return;
		}
		List<(int, bool)> list = new List<(int, bool)>();
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (DiceGameBadgeSnapshot badge2 in snapshot.BadgeList)
		{
			if (badge2.Id > 0 && !hashSet.Contains(badge2.Id) && hashSet2.Add(badge2.Id))
			{
				Nullable badge = DiceGameConfig.Instance.GetBadge(badge2.Id);
				if (badge.HasValue)
				{
					int id = badge2.Id;
					DiceGameBadge value = badge.Value;
					list.Add((id, value.Recommend == preset.CoreBadgeId));
				}
			}
		}
		list.Sort(((int Id, bool Recommended) left, (int Id, bool Recommended) right) =>
		{
			int num4 = right.Recommended.CompareTo(left.Recommended);
			return (num4 == 0) ? left.Id.CompareTo(right.Id) : num4;
		});
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			if (result.Count >= num)
			{
				break;
			}
			result.Add(list[num3].Item1);
		}
	}

	private static void FillPresetDice(DiceGameViewData snapshot, DiceGamePreset preset, ICollection<int> result)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		Nullable activity = DiceGameConfig.Instance.GetActivity(snapshot.ActivityId);
		int val;
		if (!activity.HasValue)
		{
			val = 0;
		}
		else
		{
			DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
			val = valueOrDefault.RedDiceEquipMaxCount;
		}
		int num = Math.Min(1, val);
		Dictionary<int, int> counts = new Dictionary<int, int>();
		int[] array = new int[preset.DiceIdsLength];
		int num2 = 0;
		int num3 = 0;
		DiceGameDice val2;
		for (int i = 0; i < preset.DiceIdsLength; i++)
		{
			int num4 = preset.DiceIds(i);
			Nullable dice = DiceGameConfig.Instance.GetDice(num4);
			int num5;
			if (!dice.HasValue)
			{
				num5 = 0;
			}
			else
			{
				val2 = dice.GetValueOrDefault();
				num5 = (val2.IsRed ? 1 : 0);
			}
			bool flag = (byte)num5 != 0;
			if ((!flag || num3 < num) && TryTakeOwnedDice(snapshot, counts, num4))
			{
				array[i] = num4;
				num2++;
				if (flag)
				{
					num3++;
				}
			}
		}
		if (num2 < array.Length)
		{
			List<(int, bool)> list = new List<(int, bool)>();
			HashSet<int> hashSet = new HashSet<int>();
			foreach (DiceGameDiceSnapshot dice3 in snapshot.DiceList)
			{
				if (dice3.Id <= 0 || dice3.Num <= 0 || !hashSet.Add(dice3.Id))
				{
					continue;
				}
				Nullable dice2 = DiceGameConfig.Instance.GetDice(dice3.Id);
				if (dice2.HasValue)
				{
					val2 = dice2.Value;
					if (val2.Recommend == preset.CoreBadgeId)
					{
						int id = dice3.Id;
						val2 = dice2.Value;
						list.Add((id, val2.IsRed));
					}
				}
			}
			list.Sort(((int Id, bool IsRed) left, (int Id, bool IsRed) right) => left.Id.CompareTo(right.Id));
			int num6 = 0;
			for (int num7 = 0; num7 < array.Length; num7++)
			{
				if (num6 >= list.Count)
				{
					break;
				}
				if (array[num7] != 0)
				{
					continue;
				}
				for (; num6 < list.Count; num6++)
				{
					(int, bool) tuple = list[num6];
					if ((!tuple.Item2 || num3 < num) && TryTakeOwnedDice(snapshot, counts, tuple.Item1))
					{
						array[num7] = tuple.Item1;
						num2++;
						if (tuple.Item2)
						{
							num3++;
						}
						break;
					}
				}
			}
		}
		if (num2 < array.Length)
		{
			for (int num8 = 0; num8 < array.Length; num8++)
			{
				if (array[num8] == 0 && TryTakeOwnedDice(snapshot, counts, 80893001))
				{
					array[num8] = 80893001;
				}
			}
		}
		int[] array2 = array;
		foreach (int num10 in array2)
		{
			if (num10 != 0)
			{
				result.Add(num10);
			}
		}
	}

	internal static bool OwnsAllPresetItems(DiceGameViewData snapshot, DiceGamePreset preset)
	{
		for (int i = 0; i < preset.BadgeIdsLength; i++)
		{
			if (!OwnsBadge(snapshot, preset.BadgeIds(i)))
			{
				return false;
			}
		}
		Dictionary<int, int> counts = new Dictionary<int, int>();
		for (int j = 0; j < preset.DiceIdsLength; j++)
		{
			if (!TryTakeOwnedDice(snapshot, counts, preset.DiceIds(j)))
			{
				return false;
			}
		}
		return true;
	}

	private static bool TryTakeOwnedDice(DiceGameViewData snapshot, Dictionary<int, int> counts, int id)
	{
		counts.TryGetValue(id, out var value);
		if (value >= OwnedDiceCount(snapshot, id))
		{
			return false;
		}
		counts[id] = value + 1;
		return true;
	}
}
