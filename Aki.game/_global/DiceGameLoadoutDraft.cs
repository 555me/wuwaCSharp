using System;
using System.Collections.Generic;

internal sealed class DiceGameLoadoutDraft
{
	internal string Name;

	internal int CoreBadgeId;

	internal readonly List<int> BadgeIds;

	internal readonly List<int> DiceConfIds;

	internal DiceGameLoadoutDraft(DiceGameLoadoutSnapshot snapshot)
	{
		Name = DiceGameLoadoutRules.LoadoutDisplayName(snapshot.Name);
		CoreBadgeId = snapshot.CoreBadgeId;
		BadgeIds = new List<int>(snapshot.BadgeIds);
		DiceConfIds = new List<int>(snapshot.DiceConfIds);
	}

	private DiceGameLoadoutDraft(string name, int coreBadgeId)
	{
		Name = name;
		CoreBadgeId = coreBadgeId;
		BadgeIds = new List<int>();
		DiceConfIds = new List<int>();
	}

	internal static DiceGameLoadoutDraft CreateNew()
	{
		return new DiceGameLoadoutDraft(DiceGameLoadoutRules.LoadoutDisplayName(null), 80894001);
	}

	internal bool Matches(DiceGameLoadoutSnapshot snapshot)
	{
		if (!string.Equals(Name, DiceGameLoadoutRules.LoadoutDisplayName(snapshot.Name), StringComparison.Ordinal) || CoreBadgeId != snapshot.CoreBadgeId || BadgeIds.Count != snapshot.BadgeIds.Count || DiceConfIds.Count != snapshot.DiceConfIds.Count)
		{
			return false;
		}
		for (int i = 0; i < BadgeIds.Count; i++)
		{
			if (BadgeIds[i] != snapshot.BadgeIds[i])
			{
				return false;
			}
		}
		for (int j = 0; j < DiceConfIds.Count; j++)
		{
			if (DiceConfIds[j] != snapshot.DiceConfIds[j])
			{
				return false;
			}
		}
		return true;
	}
}
