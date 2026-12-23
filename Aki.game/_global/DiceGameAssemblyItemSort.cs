using System;
using Aki.Config;

public class DiceGameAssemblyItemSort : CommonSort<EDiceGameAssemblySortWayType>
{
	private static bool IsEquipped(DiceGameAssemblyItemEntry item)
	{
		if (item.Type == EDiceGameAssemblyItemType.Badge)
		{
			return item.Draft.BadgeIds.Contains(item.Id);
		}
		int num = 0;
		foreach (int diceConfId in item.Draft.DiceConfIds)
		{
			if (diceConfId == item.Id)
			{
				num++;
			}
		}
		return num > item.CopyIndex;
	}

	private static bool IsRecommended(DiceGameAssemblyItemEntry item)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		int? num;
		if (item.Type != EDiceGameAssemblyItemType.Dice)
		{
			Nullable badge = DiceGameConfig.Instance.GetBadge(item.Id);
			if (!badge.HasValue)
			{
				num = null;
			}
			else
			{
				DiceGameBadge valueOrDefault = badge.GetValueOrDefault();
				num = valueOrDefault.Recommend;
			}
		}
		else
		{
			Nullable dice = DiceGameConfig.Instance.GetDice(item.Id);
			if (!dice.HasValue)
			{
				num = null;
			}
			else
			{
				DiceGameDice valueOrDefault2 = dice.GetValueOrDefault();
				num = valueOrDefault2.Recommend;
			}
		}
		return num == item.Draft.CoreBadgeId;
	}

	private static int GetRarity(DiceGameAssemblyItemEntry item)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (item.Type != EDiceGameAssemblyItemType.Dice)
		{
			Nullable badge = DiceGameConfig.Instance.GetBadge(item.Id);
			if (!badge.HasValue)
			{
				return 0;
			}
			DiceGameBadge valueOrDefault = badge.GetValueOrDefault();
			return valueOrDefault.Rarity;
		}
		Nullable dice = DiceGameConfig.Instance.GetDice(item.Id);
		if (!dice.HasValue)
		{
			return 0;
		}
		DiceGameDice valueOrDefault2 = dice.GetValueOrDefault();
		return valueOrDefault2.Rarity;
	}

	private static int GetSortIndex(DiceGameAssemblyItemEntry item)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (item.Type != EDiceGameAssemblyItemType.Dice)
		{
			Nullable badge = DiceGameConfig.Instance.GetBadge(item.Id);
			if (!badge.HasValue)
			{
				return 0;
			}
			DiceGameBadge valueOrDefault = badge.GetValueOrDefault();
			return valueOrDefault.SortIndex;
		}
		Nullable dice = DiceGameConfig.Instance.GetDice(item.Id);
		if (!dice.HasValue)
		{
			return 0;
		}
		DiceGameDice valueOrDefault2 = dice.GetValueOrDefault();
		return valueOrDefault2.SortIndex;
	}

	private int SortEquipped(object a, object b, bool isAscending, params object[] parameters)
	{
		return IsEquipped((DiceGameAssemblyItemEntry)b).CompareTo(IsEquipped((DiceGameAssemblyItemEntry)a));
	}

	private int SortRecommended(object a, object b, bool isAscending, params object[] parameters)
	{
		return IsRecommended((DiceGameAssemblyItemEntry)b).CompareTo(IsRecommended((DiceGameAssemblyItemEntry)a));
	}

	private int SortDefault(object a, object b, bool isAscending, params object[] parameters)
	{
		DiceGameAssemblyItemEntry item = (DiceGameAssemblyItemEntry)a;
		DiceGameAssemblyItemEntry item2 = (DiceGameAssemblyItemEntry)b;
		int num = GetSortIndex(item).CompareTo(GetSortIndex(item2));
		if (num == 0)
		{
			num = item.Id.CompareTo(item2.Id);
		}
		if (num == 0)
		{
			num = item.CopyIndex.CompareTo(item2.CopyIndex);
		}
		return num;
	}

	private int SortRarity(object a, object b, bool isAscending, params object[] parameters)
	{
		int num = GetRarity((DiceGameAssemblyItemEntry)a).CompareTo(GetRarity((DiceGameAssemblyItemEntry)b));
		if (!isAscending)
		{
			return -num;
		}
		return num;
	}

	protected override void OnInitSortMap()
	{
		SortMap[EDiceGameAssemblySortWayType.Equipped] = SortEquipped;
		SortMap[EDiceGameAssemblySortWayType.Recommended] = SortRecommended;
		SortMap[EDiceGameAssemblySortWayType.Default] = SortDefault;
		SortMap[EDiceGameAssemblySortWayType.Rarity] = SortRarity;
	}
}
