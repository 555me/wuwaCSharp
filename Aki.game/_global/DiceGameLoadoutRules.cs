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
		loadout = new DiceGameLoadout
		{
			CoreBadgeId = preset.CoreBadgeId
		};
		if (!IsPlayerPreset(preset, snapshot.ActivityId) || !IsPresetUnlocked(snapshot, preset))
		{
			return false;
		}
		int unlockedBadgeSlots = DiceGameEntryController.GetUnlockedBadgeSlots(snapshot.ActivityId, snapshot.RankInfo?.RankLevel ?? 0);
		for (int i = 0; i < preset.BadgeIdsLength; i++)
		{
			if (loadout.BadgeIds.Count >= unlockedBadgeSlots)
			{
				break;
			}
			int num = preset.BadgeIds(i);
			if (OwnsBadge(snapshot, num))
			{
				loadout.BadgeIds.Add(num);
			}
		}
		Dictionary<int, int> counts = new Dictionary<int, int>();
		int[] array = new int[preset.DiceIdsLength];
		for (int j = 0; j < preset.DiceIdsLength; j++)
		{
			int num2 = preset.DiceIds(j);
			if (TryTakeOwnedDice(snapshot, counts, num2))
			{
				array[j] = num2;
			}
		}
		for (int k = 0; k < array.Length; k++)
		{
			if (array[k] == 0 && TryTakeOwnedDice(snapshot, counts, 80893001))
			{
				array[k] = 80893001;
			}
		}
		int[] array2 = array;
		foreach (int num3 in array2)
		{
			if (num3 != 0)
			{
				loadout.DiceConfIds.Add(num3);
			}
		}
		return true;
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
