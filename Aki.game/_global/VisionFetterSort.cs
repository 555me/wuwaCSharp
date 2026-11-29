using System;
using Aki.Config;

public class VisionFetterSort : CommonSort<EVisionFetterSortWayType>
{
	private int SortEquipState(object a, object b, bool isAscending, object[]? param = null)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!(a is PhantomFetterGroup val))
		{
			return 0;
		}
		if (!(b is PhantomFetterGroup val2))
		{
			return 0;
		}
		int num = 0;
		if (param != null && param.Length != 0 && param[0] is int num2)
		{
			num = num2;
		}
		int num3 = num;
		if (num3 > 0)
		{
			foreach (int incrId in PhantomBattleModel.Instance.GetBattleDataById(num3).GetIncrIdList())
			{
				int value = PhantomBattleModel.Instance.GetPhantomBattleData(incrId)?.GetMonsterId() ?? 0;
				int num4 = ((Array.IndexOf(PhantomBattleModel.Instance.GetFetterGroupMonsterIdArray(val.Id), value) >= 0) ? 1 : (-1));
				int num5 = ((Array.IndexOf(PhantomBattleModel.Instance.GetFetterGroupMonsterIdArray(val2.Id), value) >= 0) ? 1 : (-1));
				if (num4 != num5)
				{
					return (num4 <= num5) ? ((!isAscending) ? 1 : (-1)) : (isAscending ? 1 : (-1));
				}
			}
		}
		return 0;
	}

	private int SortHaveState(object a, object b, bool isAscending, object[]? param = null)
	{
		return 0;
	}

	private int SortId(object a, object b, bool isAscending, object[]? param = null)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!(a is PhantomFetterGroup val))
		{
			return 0;
		}
		if (!(b is PhantomFetterGroup val2))
		{
			return 0;
		}
		if (val.SortId != val2.SortId)
		{
			return (val.SortId - val2.SortId) * (isAscending ? 1 : (-1));
		}
		return 0;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EVisionFetterSortWayType.EquipState, SortEquipState);
		SortMap.Add(EVisionFetterSortWayType.HaveState, SortHaveState);
		SortMap.Add(EVisionFetterSortWayType.Id, SortId);
	}
}
