using System;
using Aki.Config;

public class MonsterHandBookSort : CommonSort<MonsterHandBookSort.EAdventureGuideSortType>
{
	public enum EAdventureGuideSortType
	{
		Danger = 1
	}

	private int SortDanger(object? a, object? b, bool isAscending, object[]? parameters = null)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		int id = ((a is int num) ? num : 0);
		int id2 = ((b is int num2) ? num2 : 0);
		Nullable val = HandBookConfig.Instance?.GetMonsterHandBookConfigById(id);
		Nullable val2 = HandBookConfig.Instance?.GetMonsterHandBookConfigById(id2);
		int num3;
		MonsterHandBook valueOrDefault;
		if (!val.HasValue)
		{
			num3 = 0;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			num3 = valueOrDefault.Type;
		}
		int num4 = num3;
		int num5;
		if (!val2.HasValue)
		{
			num5 = 0;
		}
		else
		{
			valueOrDefault = val2.GetValueOrDefault();
			num5 = valueOrDefault.Type;
		}
		int num6 = num5;
		if (num4 != num6)
		{
			return (num4 - num6) * (isAscending ? 1 : (-1));
		}
		int num7;
		if (!val.HasValue)
		{
			num7 = 0;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			num7 = valueOrDefault.SortId;
		}
		int num8 = num7;
		int num9;
		if (!val2.HasValue)
		{
			num9 = 0;
		}
		else
		{
			valueOrDefault = val2.GetValueOrDefault();
			num9 = valueOrDefault.SortId;
		}
		int num10 = num9;
		if (num8 != num10)
		{
			return (num10 - num8) * (isAscending ? 1 : (-1));
		}
		return 0;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EAdventureGuideSortType.Danger, SortDanger);
	}
}
